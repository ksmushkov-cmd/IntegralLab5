namespace IntegralLab5
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripMenuItem menuLoadExcel;
        private System.Windows.Forms.ToolStripMenuItem menuLoadGoogle;
        private System.Windows.Forms.ToolStripMenuItem menuRandom;
        private System.Windows.Forms.ToolStripMenuItem menuExit;

        private System.Windows.Forms.ToolStripMenuItem menuBuildGraph;
        private System.Windows.Forms.ToolStripMenuItem menuCalc;
        private System.Windows.Forms.ToolStripMenuItem menuClear;
        private System.Windows.Forms.ToolStripMenuItem menuHistory;

        private System.Windows.Forms.Label lblFunc;
        private System.Windows.Forms.TextBox txtFunction;
        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.Label lblEps;
        private System.Windows.Forms.TextBox txtEps;

        private System.Windows.Forms.GroupBox grpMethods;
        private System.Windows.Forms.CheckBox chkLeft;
        private System.Windows.Forms.CheckBox chkRight;
        private System.Windows.Forms.CheckBox chkCenter;
        private System.Windows.Forms.CheckBox chkTrapezoid;
        private System.Windows.Forms.CheckBox chkSimpson;

        private System.Windows.Forms.RichTextBox rtbLog;
        private System.Windows.Forms.PictureBox pictureBox1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLoadExcel = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLoadGoogle = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRandom = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();

            this.menuBuildGraph = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCalc = new System.Windows.Forms.ToolStripMenuItem();
            this.menuClear = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHistory = new System.Windows.Forms.ToolStripMenuItem();

            this.lblFunc = new System.Windows.Forms.Label();
            this.txtFunction = new System.Windows.Forms.TextBox();
            this.lblA = new System.Windows.Forms.Label();
            this.txtA = new System.Windows.Forms.TextBox();
            this.lblB = new System.Windows.Forms.Label();
            this.txtB = new System.Windows.Forms.TextBox();
            this.lblEps = new System.Windows.Forms.Label();
            this.txtEps = new System.Windows.Forms.TextBox();

            this.grpMethods = new System.Windows.Forms.GroupBox();
            this.chkLeft = new System.Windows.Forms.CheckBox();
            this.chkRight = new System.Windows.Forms.CheckBox();
            this.chkCenter = new System.Windows.Forms.CheckBox();
            this.chkTrapezoid = new System.Windows.Forms.CheckBox();
            this.chkSimpson = new System.Windows.Forms.CheckBox();

            this.rtbLog = new System.Windows.Forms.RichTextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();

            // === menuStrip1 ===
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuFile, this.menuBuildGraph, this.menuCalc, this.menuClear, this.menuHistory });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Size = new System.Drawing.Size(1100, 24);

            // === Меню "Файл" ===
            this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuLoadExcel, this.menuLoadGoogle, this.menuRandom, this.menuExit });
            this.menuFile.Text = "Файл";

            this.menuLoadExcel.Text = "Загрузить из Excel";
            this.menuLoadExcel.Click += new System.EventHandler(this.menuLoadExcel_Click);

            this.menuLoadGoogle.Text = "Загрузить из Google Table (CSV)";
            this.menuLoadGoogle.Click += new System.EventHandler(this.menuLoadGoogle_Click);

            this.menuRandom.Text = "Сгенерировать данные";
            this.menuRandom.Click += new System.EventHandler(this.menuRandom_Click);

            this.menuExit.Text = "Выход";
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);

            // === Остальные меню ===
            this.menuBuildGraph.Text = "Построить график";
            this.menuBuildGraph.Click += new System.EventHandler(this.menuBuildGraph_Click);

            this.menuCalc.Text = "Рассчитать интеграл";
            this.menuCalc.Click += new System.EventHandler(this.menuCalc_Click);

            this.menuClear.Text = "Очистить";
            this.menuClear.Click += new System.EventHandler(this.menuClear_Click);

            this.menuHistory.Text = "История разбиений";
            this.menuHistory.Click += new System.EventHandler(this.menuShowHistory_Click);

            // === Поля ввода ===
            this.lblFunc.AutoSize = true;
            this.lblFunc.Location = new System.Drawing.Point(12, 40);
            this.lblFunc.Text = "f(x) =";

            this.txtFunction.Location = new System.Drawing.Point(70, 37);
            this.txtFunction.Size = new System.Drawing.Size(360, 22);

            this.lblA.AutoSize = true;
            this.lblA.Location = new System.Drawing.Point(12, 72);
            this.lblA.Text = "a =";

            this.txtA.Location = new System.Drawing.Point(70, 69);
            this.txtA.Size = new System.Drawing.Size(100, 22);

            this.lblB.AutoSize = true;
            this.lblB.Location = new System.Drawing.Point(190, 72);
            this.lblB.Text = "b =";

            this.txtB.Location = new System.Drawing.Point(230, 69);
            this.txtB.Size = new System.Drawing.Size(100, 22);

            this.lblEps.AutoSize = true;
            this.lblEps.Location = new System.Drawing.Point(350, 72);
            this.lblEps.Text = "ε =";

            this.txtEps.Location = new System.Drawing.Point(390, 69);
            this.txtEps.Size = new System.Drawing.Size(100, 22);

            // === Группа методов ===
            this.grpMethods.Location = new System.Drawing.Point(12, 105);
            this.grpMethods.Size = new System.Drawing.Size(478, 100);
            this.grpMethods.Text = "Методы";
            this.grpMethods.Controls.Add(this.chkLeft);
            this.grpMethods.Controls.Add(this.chkRight);
            this.grpMethods.Controls.Add(this.chkCenter);
            this.grpMethods.Controls.Add(this.chkTrapezoid);
            this.grpMethods.Controls.Add(this.chkSimpson);

            this.chkLeft.AutoSize = true;
            this.chkLeft.Location = new System.Drawing.Point(12, 22);
            this.chkLeft.Text = "Прямоугольники: левые";
            this.chkLeft.Checked = true;

            this.chkRight.AutoSize = true;
            this.chkRight.Location = new System.Drawing.Point(12, 46);
            this.chkRight.Text = "Прямоугольники: правые";

            this.chkCenter.AutoSize = true;
            this.chkCenter.Location = new System.Drawing.Point(12, 70);
            this.chkCenter.Text = "Прямоугольники: центральные";
            this.chkCenter.Checked = true;

            this.chkTrapezoid.AutoSize = true;
            this.chkTrapezoid.Location = new System.Drawing.Point(260, 22);
            this.chkTrapezoid.Text = "Трапеции";
            this.chkTrapezoid.Checked = true;

            this.chkSimpson.AutoSize = true;
            this.chkSimpson.Location = new System.Drawing.Point(260, 46);
            this.chkSimpson.Text = "Симпсон";
            this.chkSimpson.Checked = true;

            // === Вывод ===
            this.rtbLog.Location = new System.Drawing.Point(12, 215);
            this.rtbLog.Size = new System.Drawing.Size(478, 420);
            this.rtbLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbLog.ReadOnly = true;
            this.rtbLog.WordWrap = false;

            this.pictureBox1.Location = new System.Drawing.Point(505, 40);
            this.pictureBox1.Size = new System.Drawing.Size(575, 595);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.BackColor = System.Drawing.Color.White;

            // === Form1 ===
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.lblFunc);
            this.Controls.Add(this.txtFunction);
            this.Controls.Add(this.lblA);
            this.Controls.Add(this.txtA);
            this.Controls.Add(this.lblB);
            this.Controls.Add(this.txtB);
            this.Controls.Add(this.lblEps);
            this.Controls.Add(this.txtEps);
            this.Controls.Add(this.grpMethods);
            this.Controls.Add(this.rtbLog);
            this.Controls.Add(this.pictureBox1);
            this.MainMenuStrip = this.menuStrip1;
            this.Text = "Лабораторная работа №5 — Вычисление определённого интеграла";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        }
    }
}