using System;
using System.Globalization;

namespace IntegralLab5
{
    /// <summary>
    /// Рекурсивный парсер математических выражений.
    /// Поддерживает: + - * / ^ ( ), переменную x, числа,
    /// функции: Sin, Cos, Tan, Cot, Exp, Log, Log10, Sqrt, Abs.
    /// </summary>
    public class ExpressionParser
    {
        private readonly string _s;
        private int _pos;
        private double _x;

        private ExpressionParser(string s)
        {
            _s = (s ?? "").Replace(" ", "").Replace("Math.", "");
            _pos = 0;
        }

        public static Func<double, double> Compile(string src)
        {
            // Пробный прогон для валидации
            var test = new ExpressionParser(src);
            test._x = 1.0;
            test.ParseExpression();
            if (test._pos != test._s.Length)
                throw new FormatException(
                    $"Неожиданный символ в позиции {test._pos}: '{test._s[test._pos]}'");

            return x =>
            {
                var p = new ExpressionParser(src);
                p._x = x;
                return p.ParseExpression();
            };
        }

        private double ParseExpression()
        {
            double v = ParseTerm();
            while (_pos < _s.Length && (_s[_pos] == '+' || _s[_pos] == '-'))
            {
                char op = _s[_pos++];
                double rhs = ParseTerm();
                v = op == '+' ? v + rhs : v - rhs;
            }
            return v;
        }

        private double ParseTerm()
        {
            double v = ParseFactor();
            while (_pos < _s.Length && (_s[_pos] == '*' || _s[_pos] == '/'))
            {
                char op = _s[_pos++];
                double rhs = ParseFactor();
                v = op == '*' ? v * rhs : v / rhs;
            }
            return v;
        }

        private double ParseFactor()
        {
            double v = ParseUnary();
            if (_pos < _s.Length && _s[_pos] == '^')
            {
                _pos++;
                double rhs = ParseFactor();
                v = Math.Pow(v, rhs);
            }
            return v;
        }

        private double ParseUnary()
        {
            if (_pos < _s.Length && _s[_pos] == '+') { _pos++; return ParseUnary(); }
            if (_pos < _s.Length && _s[_pos] == '-') { _pos++; return -ParseUnary(); }
            return ParsePrimary();
        }

        private double ParsePrimary()
        {
            if (_pos >= _s.Length)
                throw new FormatException("Неожиданный конец выражения");

            char c = _s[_pos];

            if (c == '(')
            {
                _pos++;
                double v = ParseExpression();
                if (_pos >= _s.Length || _s[_pos] != ')')
                    throw new FormatException("Ожидалась ')'");
                _pos++;
                return v;
            }

            if (c == 'x' || c == 'X')
            {
                _pos++;
                return _x;
            }

            if (char.IsDigit(c) || c == '.')
                return ParseNumber();

            if (char.IsLetter(c))
                return ParseFunction();

            throw new FormatException($"Неожиданный символ '{c}' в позиции {_pos}");
        }

        private double ParseNumber()
        {
            int start = _pos;
            while (_pos < _s.Length && (char.IsDigit(_s[_pos]) || _s[_pos] == '.'))
                _pos++;
            string num = _s.Substring(start, _pos - start);
            if (!double.TryParse(num, NumberStyles.Float, CultureInfo.InvariantCulture, out double v))
                throw new FormatException($"Некорректное число: '{num}'");
            return v;
        }

        private double ParseFunction()
        {
            int start = _pos;
            while (_pos < _s.Length && char.IsLetter(_s[_pos]))
                _pos++;
            string name = _s.Substring(start, _pos - start).ToLowerInvariant();

            if (_pos >= _s.Length || _s[_pos] != '(')
                throw new FormatException($"После функции '{name}' ожидалась '('");
            _pos++;
            double arg = ParseExpression();
            if (_pos >= _s.Length || _s[_pos] != ')')
                throw new FormatException("Ожидалась ')'");
            _pos++;

            switch (name)
            {
                case "sin": return Math.Sin(arg);
                case "cos": return Math.Cos(arg);
                case "tan": return Math.Tan(arg);
                case "cot": return 1.0 / Math.Tan(arg);
                case "exp": return Math.Exp(arg);
                case "log":
                case "ln": return Math.Log(arg);
                case "log10":
                case "lg": return Math.Log10(arg);
                case "sqrt": return Math.Sqrt(arg);
                case "abs": return Math.Abs(arg);
                default:
                    throw new FormatException($"Неизвестная функция '{name}'");
            }
        }
    }
}
