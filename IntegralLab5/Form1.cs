using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;
using ExcelDataReader;

namespace IntegralLab5
{
    public partial class Form1 : Form
    {
        private Func<double, double> _f;
        private readonly List<(int n, string method, double value)> _history =
            new List<(int, string, double)>();

        private double _currA, _currB;

        public Form1()
        {
            InitializeComponent();
            txtFunction.Text = "Math.Sin(x)";
            txtA.Text = "0";
            txtB.Text = "3,14159";
            txtEps.Text = "0,0001";

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        // ==================== ПОСТРОЕНИЕ ГРАФИКА ====================

        private void menuBuildGraph_Click(object sender, EventArgs e)
        {
            if (!TryParseFunction(txtFunction.Text, out _f, out string fErr))
            { MessageBox.Show("Ошибка в функции: " + fErr, "Ошибка"); return; }

            if (!TryParseDouble(txtA.Text, out _currA)) { ShowErr("Граница a некорректна."); return; }
            if (!TryParseDouble(txtB.Text, out _currB)) { ShowErr("Граница b некорректна."); return; }
            if (Math.Abs(_currB - _currA) < 1e-12) { ShowErr("Интервал вырожден (a = b)."); return; }
            if (_currA > _currB) { double t = _currA; _currA = _currB; _currB = t; }

            if (!FunctionDefinedOnInterval(_f, _currA, _currB, out string defErr))
            { ShowErr("Функция не определена на интервале: " + defErr); return; }

            // Сначала просто строим график, без расчетов
            DrawPlot(_currA, _currB, 0, "График функции");
            rtbLog.Clear();
            rtbLog.AppendText("График построен. Теперь вы можете нажать «Рассчитать интеграл».\r\n");
        }


        private void menuCalc_Click(object sender, EventArgs e)
        {
            rtbLog.Clear();
            _history.Clear();

            // Повторная валидация на случай, если график не строили
            if (!TryParseFunction(txtFunction.Text, out _f, out string fErr))
            { MessageBox.Show("Ошибка в функции: " + fErr, "Ошибка"); return; }
            if (!TryParseDouble(txtA.Text, out double a)) { ShowErr("Граница a некорректна."); return; }
            if (!TryParseDouble(txtB.Text, out double b)) { ShowErr("Граница b некорректна."); return; }
            if (Math.Abs(b - a) < 1e-12) { ShowErr("Интервал вырожден."); return; }
            if (a > b) { double t = a; a = b; b = t; }
            if (!TryParseDouble(txtEps.Text, out double eps) || eps <= 0 || eps >= 1)
            { ShowErr("Точность должна быть в (0,1)."); return; }
            if (!FunctionDefinedOnInterval(_f, a, b, out string defErr))
            { ShowErr("Функция не определена на интервале: " + defErr); return; }

            bool useLeft = chkLeft.Checked, useRight = chkRight.Checked, useCenter = chkCenter.Checked;
            bool useTrap = chkTrapezoid.Checked, useSimp = chkSimpson.Checked;
            if (!useLeft && !useRight && !useCenter && !useTrap && !useSimp)
            { ShowErr("Выберите хотя бы один метод."); return; }

            var results = new List<string>
            {
                "f(x) = " + txtFunction.Text,
                $"Интервал: [{a:G6}; {b:G6}], ε = {eps:G4}",
                new string('-', 70)
            };

            if (useLeft)
            {
                var (n, val, ok) = AdaptiveRectangle(_f, a, b, eps, RectType.Left);
                results.Add($"[Прямоугольники • левые]       n = {n,6},  I = {val:F10},  {(ok ? "OK" : "точность не достигнута")}");
                _history.Add((n, "Левые", val));
            }
            if (useRight)
            {
                var (n, val, ok) = AdaptiveRectangle(_f, a, b, eps, RectType.Right);
                results.Add($"[Прямоугольники • правые]      n = {n,6},  I = {val:F10},  {(ok ? "OK" : "точность не достигнута")}");
                _history.Add((n, "Правые", val));
            }
            if (useCenter)
            {
                var (n, val, ok) = AdaptiveRectangle(_f, a, b, eps, RectType.Center);
                results.Add($"[Прямоугольники • центральные] n = {n,6},  I = {val:F10},  {(ok ? "OK" : "точность не достигнута")}");
                _history.Add((n, "Центр", val));
            }
            if (useTrap)
            {
                var (n, val, ok) = AdaptiveTrapezoid(_f, a, b, eps);
                results.Add($"[Трапеции]                     n = {n,6},  I = {val:F10},  {(ok ? "OK" : "точность не достигнута")}");
                _history.Add((n, "Трапеции", val));
            }
            if (useSimp)
            {
                var (n, val, ok) = AdaptiveSimpson(_f, a, b, eps);
                results.Add($"[Симпсон]                      n = {n,6},  I = {val:F10},  {(ok ? "OK" : "точность не достигнута")}");
                _history.Add((n, "Симпсон", val));
            }

            rtbLog.Lines = results.ToArray();

            // После расчетов перерисовываем график с разбиениями
            var best = _history.OrderBy(h => h.n).First();
            DrawPlot(a, b, best.n, best.method);
        }


        private void menuLoadExcel_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Excel Files|*.xls;*.xlsx;*.xlsm";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        LoadFromExcel(ofd.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка чтения Excel: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void LoadFromExcel(string filePath)
        {
            using (var stream = File.Open(filePath, FileMode.Open, FileAccess.Read))
            {
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    var result = reader.AsDataSet(new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = (_) => new ExcelDataTableConfiguration() { UseHeaderRow = false }
                    });
                    var table = result.Tables[0];

                    // Ожидаем, что в первой строке: Функция, a, b, eps
                    int startRow = 0;
                    if (table.Rows.Count > 0 && table.Rows[0][0].ToString().ToLower().Contains("func"))
                        startRow = 1;

                    if (table.Rows.Count <= startRow) throw new Exception("Файл пуст.");

                    txtFunction.Text = table.Rows[startRow][0]?.ToString() ?? "";
                    txtA.Text = table.Rows[startRow][1]?.ToString() ?? "";
                    txtB.Text = table.Rows[startRow][2]?.ToString() ?? "";
                    txtEps.Text = table.Rows[startRow][3]?.ToString() ?? "";
                }
            }
            MessageBox.Show("Данные успешно загружены из Excel.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void menuLoadGoogle_Click(object sender, EventArgs e)
        {
            using (Form prompt = new Form())
            {
                prompt.Width = 500; prompt.Height = 150;
                prompt.Text = "Загрузка из Google Table";
                Label lbl = new Label() { Left = 10, Top = 20, Text = "Вставьте ссылку на CSV-экспорт Google Таблицы:", Width = 460 };
                TextBox txtUrl = new TextBox() { Left = 10, Top = 45, Width = 460 };
                Button btnOk = new Button() { Text = "Загрузить", Left = 350, Width = 120, Top = 75, DialogResult = DialogResult.OK };

                prompt.Controls.Add(lbl); prompt.Controls.Add(txtUrl); prompt.Controls.Add(btnOk);
                prompt.AcceptButton = btnOk;

                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    string url = txtUrl.Text.Trim();
                    if (string.IsNullOrEmpty(url)) return;

                    if (url.Contains("/edit")) url = url.Replace("/edit", "/export?format=csv");

                    try
                    {
                        using (HttpClient client = new HttpClient())
                        {
                            string csvData = await client.GetStringAsync(url);
                            LoadFromCsv(csvData);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка загрузки: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void LoadFromCsv(string csvContent)
        {
            string[] lines = csvContent.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length == 0) throw new Exception("Пустой файл.");

            string[] parts = lines[0].Split(new[] { ',', ';' });
            if (parts.Length >= 4)
            {
                txtFunction.Text = parts[0].Trim();
                txtA.Text = parts[1].Trim();
                txtB.Text = parts[2].Trim();
                txtEps.Text = parts[3].Trim();
            }
            else
            {
                throw new Exception("В файле меньше 4 колонок. Ожидается: f(x), a, b, eps.");
            }
            MessageBox.Show("Данные успешно загружены из Google Table.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void menuRandom_Click(object sender, EventArgs e)
        {
            var rnd = new Random();
            string[] funcs = { "Math.Sin(x)", "Math.Cos(x)", "x*x", "Math.Exp(x/2)", "1/(1+x*x)" };
            txtFunction.Text = funcs[rnd.Next(funcs.Length)];
            double a = Math.Round(rnd.NextDouble() * 4 - 2, 2);
            double b = Math.Round(a + rnd.NextDouble() * 4 + 0.5, 2);
            txtA.Text = a.ToString(CultureInfo.InvariantCulture);
            txtB.Text = b.ToString(CultureInfo.InvariantCulture);
            txtEps.Text = "0,0001";
        }

        private void menuClear_Click(object sender, EventArgs e)
        {
            rtbLog.Clear();
            _history.Clear();
            pictureBox1.Image = null;
            txtFunction.Text = ""; txtA.Text = ""; txtB.Text = ""; txtEps.Text = "";
            chkLeft.Checked = chkRight.Checked = chkCenter.Checked = false;
            chkTrapezoid.Checked = chkSimpson.Checked = false;
        }

        private void menuShowHistory_Click(object sender, EventArgs e)
        {
            if (_history.Count == 0) { MessageBox.Show("Сначала выполните расчёт."); return; }
            if (!TryParseDouble(txtA.Text, out double a) || !TryParseDouble(txtB.Text, out double b)) return;
            DrawHistory(a, b);
        }

        private void menuExit_Click(object sender, EventArgs e) => Close();


        private static void ShowErr(string msg) => MessageBox.Show(msg, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private static bool TryParseDouble(string s, out double v)
        {
            s = (s ?? "").Trim().Replace(',', '.');
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v);
        }

        private static bool TryParseFunction(string src, out Func<double, double> f, out string error)
        {
            f = null; error = null;
            if (string.IsNullOrWhiteSpace(src)) { error = "пустая строка"; return false; }
            try { f = ExpressionParser.Compile(src); return true; }
            catch (Exception ex) { error = ex.Message; return false; }
        }

        private static bool FunctionDefinedOnInterval(Func<double, double> f, double a, double b, out string err)
        {
            err = null;
            for (int i = 0; i <= 50; i++)
            {
                double x = a + (b - a) * i / 50.0;
                try
                {
                    double y = f(x);
                    if (double.IsNaN(y) || double.IsInfinity(y)) { err = $"f({x:G5}) = {y}"; return false; }
                }
                catch (Exception ex) { err = ex.Message; return false; }
            }
            return true;
        }

        private enum RectType { Left, Right, Center }

        private static double RectangleValue(Func<double, double> f, double a, double b, int n, RectType t)
        {
            double h = (b - a) / n, s = 0;
            for (int i = 0; i < n; i++)
            {
                double x = t == RectType.Left ? a + i * h : t == RectType.Right ? a + (i + 1) * h : a + (i + 0.5) * h;
                s += f(x);
            }
            return s * h;
        }

        private static double TrapezoidValue(Func<double, double> f, double a, double b, int n)
        {
            double h = (b - a) / n, s = 0.5 * (f(a) + f(b));
            for (int i = 1; i < n; i++) s += f(a + i * h);
            return s * h;
        }

        private static double SimpsonValue(Func<double, double> f, double a, double b, int n)
        {
            if (n % 2 != 0) n++;
            double h = (b - a) / n, s = f(a) + f(b);
            for (int i = 1; i < n; i++) s += (i % 2 == 0 ? 2 : 4) * f(a + i * h);
            return s * h / 3.0;
        }

        private static (int n, double val, bool ok) AdaptiveRectangle(Func<double, double> f, double a, double b, double eps, RectType t)
        {
            int n = 4; double prev = RectangleValue(f, a, b, n, t);
            for (int it = 0; it < 30; it++)
            {
                n *= 2; double cur = RectangleValue(f, a, b, n, t);
                if (Math.Abs(cur - prev) / 3.0 <= eps) return (n, cur, true);
                prev = cur; if (n > 1 << 22) break;
            }
            return (n, prev, false);
        }

        private static (int n, double val, bool ok) AdaptiveTrapezoid(Func<double, double> f, double a, double b, double eps)
        {
            int n = 4; double prev = TrapezoidValue(f, a, b, n);
            for (int it = 0; it < 30; it++)
            {
                n *= 2; double cur = TrapezoidValue(f, a, b, n);
                if (Math.Abs(cur - prev) / 3.0 <= eps) return (n, cur, true);
                prev = cur; if (n > 1 << 22) break;
            }
            return (n, prev, false);
        }

        private static (int n, double val, bool ok) AdaptiveSimpson(Func<double, double> f, double a, double b, double eps)
        {
            int n = 4; double prev = SimpsonValue(f, a, b, n);
            for (int it = 0; it < 30; it++)
            {
                n *= 2; double cur = SimpsonValue(f, a, b, n);
                if (Math.Abs(cur - prev) / 15.0 <= eps) return (n, cur, true);
                prev = cur; if (n > 1 << 22) break;
            }
            return (n, prev, false);
        }


        private void DrawPlot(double a, double b, int n, string method)
        {
            int w = pictureBox1.Width > 0 ? pictureBox1.Width : 800;
            int h = pictureBox1.Height > 0 ? pictureBox1.Height : 500;
            var bmp = new Bitmap(w, h);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                const int pad = 50;
                int plotW = w - 2 * pad, plotH = h - 2 * pad;

                double xmin = a, xmax = b, fmin = double.MaxValue, fmax = double.MinValue;
                const int M = 500;
                for (int i = 0; i <= M; i++)
                {
                    double x = xmin + (xmax - xmin) * i / M;
                    double y = _f(x);
                    if (double.IsNaN(y) || double.IsInfinity(y)) continue;
                    if (y < fmin) fmin = y;
                    if (y > fmax) fmax = y;
                }
                if (fmin == fmax) { fmin -= 1; fmax += 1; }
                double yPad = (fmax - fmin) * 0.1;
                fmin -= yPad; fmax += yPad;

                Func<double, float> X = x => (float)(pad + (x - xmin) / (xmax - xmin) * plotW);
                Func<double, float> Y = y => (float)(h - pad - (y - fmin) / (fmax - fmin) * plotH);

                // 1. Отрисовка сетки и осей с числами
                DrawGridAndAxes(g, X, Y, xmin, xmax, fmin, fmax, pad, w, h);

                // 2. Столбики разбиения (если есть n)
                if (n > 0)
                {
                    double hstep = (b - a) / n;
                    using (var barPen = new Pen(Color.FromArgb(120, Color.SteelBlue)))
                    using (var barBrush = new SolidBrush(Color.FromArgb(40, Color.SteelBlue)))
                    {
                        int stride = Math.Max(1, n / 200);
                        for (int i = 0; i < n; i += stride)
                        {
                            double xl = a + i * hstep, xr = xl + hstep * stride;
                            if (xr > b) xr = b;
                            double y = _f((xl + xr) / 2);
                            if (double.IsNaN(y) || double.IsInfinity(y)) continue;
                            float px1 = X(xl), px2 = X(xr), py1 = Y(0), py2 = Y(y);
                            g.FillRectangle(barBrush, Math.Min(px1, px2), Math.Min(py1, py2), Math.Abs(px2 - px1), Math.Abs(py2 - py1));
                            g.DrawRectangle(barPen, Math.Min(px1, px2), Math.Min(py1, py2), Math.Abs(px2 - px1), Math.Abs(py2 - py1));
                        }
                    }
                }

                // 3. График функции
                using (var curve = new Pen(Color.DarkRed, 2))
                {
                    PointF? prev = null;
                    for (int i = 0; i <= M; i++)
                    {
                        double x = xmin + (xmax - xmin) * i / M;
                        double y = _f(x);
                        if (double.IsNaN(y) || double.IsInfinity(y)) { prev = null; continue; }
                        var p = new PointF(X(x), Y(y));
                        if (prev.HasValue) g.DrawLine(curve, prev.Value, p);
                        prev = p;
                    }
                }

                using (var font = new Font("Segoe UI", 9))
                {
                    g.DrawString(n > 0 ? $"n = {n}, метод: {method}" : method, font, Brushes.Black, pad, 8);
                    g.DrawString($"x ∈ [{a:G5}; {b:G5}]", font, Brushes.Black, pad, 26);
                }
            }
            pictureBox1.Image = bmp;
        }

        private void DrawHistory(double a, double b)
        {
            int w = pictureBox1.Width > 0 ? pictureBox1.Width : 800;
            int h = pictureBox1.Height > 0 ? pictureBox1.Height : 500;
            var bmp = new Bitmap(w, h);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                const int pad = 50;
                int plotW = w - 2 * pad, plotH = h - 2 * pad;

                double fmin = double.MaxValue, fmax = double.MinValue;
                const int M = 500;
                for (int i = 0; i <= M; i++)
                {
                    double x = a + (b - a) * i / M;
                    double y = _f(x);
                    if (double.IsNaN(y) || double.IsInfinity(y)) continue;
                    if (y < fmin) fmin = y;
                    if (y > fmax) fmax = y;
                }
                if (fmin == fmax) { fmin -= 1; fmax += 1; }
                double yPad = (fmax - fmin) * 0.1;
                fmin -= yPad; fmax += yPad;

                Func<double, float> X = x => (float)(pad + (x - a) / (b - a) * plotW);
                Func<double, float> Y = y => (float)(h - pad - (y - fmin) / (fmax - fmin) * plotH);

                // 1. Отрисовка сетки и осей с числами
                DrawGridAndAxes(g, X, Y, a, b, fmin, fmax, pad, w, h);

                // 2. График функции
                using (var curve = new Pen(Color.DarkRed, 2))
                {
                    PointF? prev = null;
                    for (int i = 0; i <= M; i++)
                    {
                        double x = a + (b - a) * i / M;
                        double y = _f(x);
                        if (double.IsNaN(y) || double.IsInfinity(y)) { prev = null; continue; }
                        var p = new PointF(X(x), Y(y));
                        if (prev.HasValue) g.DrawLine(curve, prev.Value, p);
                        prev = p;
                    }
                }

                // 3. История: для каждого метода рисуем n, n/2, n/4
                int yText = 8;
                using (var font = new Font("Segoe UI", 8))
                {
                    foreach (var item in _history)
                    {
                        var ns = new List<int>();
                        int nn = item.n;
                        while (nn >= 4 && ns.Count < 3) { ns.Add(nn); nn /= 2; }

                        for (int level = 0; level < ns.Count; level++)
                        {
                            int curN = ns[level];
                            Color c = level == 0 ? Color.SteelBlue : Color.LightGray;
                            double hs = (b - a) / curN;
                            int stride = Math.Max(1, curN / 100);
                            using (var pen = new Pen(Color.FromArgb(140, c)))
                            {
                                for (int i = 0; i < curN; i += stride)
                                {
                                    double x = a + i * hs + hs * stride / 2;
                                    double y = _f(x);
                                    if (double.IsNaN(y) || double.IsInfinity(y)) continue;
                                    g.DrawLine(pen, X(x), Y(0), X(x), Y(y));
                                }
                            }
                        }
                        g.DrawString($"{item.method}: n={item.n}, I={item.value:F6}", font, Brushes.Black, pad, yText);
                        yText += 14;
                    }
                }
            }
            pictureBox1.Image = bmp;
        }

        // Вспомогательный метод для сетки и подписей осей
        private void DrawGridAndAxes(Graphics g, Func<double, float> X, Func<double, float> Y,
            double minX, double maxX, double minY, double maxY, int pad, int w, int h)
        {
            using (var gridPen = new Pen(Color.FromArgb(230, 230, 230), 1))
            using (var axisPen = new Pen(Color.Gray, 2))
            using (var font = new Font("Segoe UI", 8))
            using (var textBrush = new SolidBrush(Color.Black))
            {
                double stepX = FindNiceStep(maxX - minX, 10);
                double stepY = FindNiceStep(maxY - minY, 10);

                // Линии сетки и подписи по X
                for (double x = Math.Ceiling(minX / stepX) * stepX; x <= maxX; x += stepX)
                {
                    float px = X(x);
                    g.DrawLine(gridPen, px, pad, px, h - pad);
                    string label = x.ToString("0.##");
                    SizeF size = g.MeasureString(label, font);
                    g.DrawString(label, font, textBrush, px - size.Width / 2, h - pad + 5);
                }

                // Линии сетки и подписи по Y
                for (double y = Math.Ceiling(minY / stepY) * stepY; y <= maxY; y += stepY)
                {
                    float py = Y(y);
                    g.DrawLine(gridPen, pad, py, w - pad, py);
                    string label = y.ToString("0.##");
                    SizeF size = g.MeasureString(label, font);
                    g.DrawString(label, font, textBrush, pad - size.Width - 5, py - size.Height / 2);
                }

                // Главные оси (X=0 и Y=0)
                float y0 = Y(0);
                if (y0 >= pad && y0 <= h - pad) g.DrawLine(axisPen, pad, y0, w - pad, y0);
                float x0 = X(0);
                if (x0 >= pad && x0 <= w - pad) g.DrawLine(axisPen, x0, pad, x0, h - pad);
            }
        }

        // Метод подбора "красивого" шага (1, 2, 5, 10...)
        private double FindNiceStep(double range, int targetSteps)
        {
            double rawStep = range / targetSteps;
            double mag = Math.Pow(10, Math.Floor(Math.Log10(rawStep)));
            double norm = rawStep / mag;
            double niceNorm = 1;
            if (norm > 5) niceNorm = 10;
            else if (norm > 2) niceNorm = 5;
            else if (norm > 1) niceNorm = 2;

            return niceNorm * mag;
        }
    }
}