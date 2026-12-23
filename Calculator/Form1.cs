using System.Runtime.InteropServices;

namespace Calculator
{
    public partial class Form1 : Form
    {
        [DllImport("CalculatorCpp.dll")]
        static extern double Calculate(double a, double b, byte op);
        public Form1()
        {
            InitializeComponent();

            button1.Click += (s, e) => Calculate("+");
            button2.Click += (s, e) => Calculate("-");
            button3.Click += (s, e) => Calculate("*");
            button4.Click += (s, e) => Calculate("/");
        }

        void Calculate(string op)
        {
            if (!double.TryParse(textBox2.Text, out double a) ||
                !double.TryParse(textBox1.Text, out double b))
            {
                label1.Text = "Введите числа!";
                return;
            }

            if (op == "/" && b == 0)
            {
                label1.Text = "На ноль делить нельзя!";
                return;
            }

            double result = Calculate(a, b, (byte)op[0]);

            label1.Text = "Результат: " + result;
        }
    }
}