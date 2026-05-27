using System;
using System.Numerics; 
using System.Windows.Forms;

namespace OOP_lab2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }


        private void button1_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();

            CustomBigInt[] array = new CustomBigInt[]
            {
                new CustomBigInt("987654321987654321000"),
                new CustomBigInt("123456789123456789"),
                new CustomBigInt("555555555555555555"),
                new CustomBigInt("-10000000000000000"),
                new CustomBigInt("99999999999999999999")
            };

            richTextBox1.AppendText("--- Початковий масив довгих чисел ---\n");
            foreach (var num in array)
            {
                richTextBox1.AppendText(num.ToString() + "\n");
            }


            Array.Sort(array);
            Array.Reverse(array);

            richTextBox1.AppendText("\n--- Відсортований масив (за убуванням) ---\n");
            foreach (var num in array)
            {
                richTextBox1.AppendText(num.ToString() + "\n");
            }

            richTextBox1.AppendText("\n--- Демонстрація математики ---\n");
            CustomBigInt a = new CustomBigInt("1000000000000000000");
            CustomBigInt b = new CustomBigInt("500000000000000000");

            richTextBox1.AppendText($"A = {a}\n");
            richTextBox1.AppendText($"B = {b}\n\n");

            richTextBox1.AppendText($"Додавання (A + B): {a + b}\n");
            richTextBox1.AppendText($"Віднімання (A - B): {a - b}\n");
            richTextBox1.AppendText($"Множення (A * B): {a * b}\n");
            richTextBox1.AppendText($"Ділення (A / B): {a / b}\n");
            richTextBox1.AppendText($"Залишок (A % B): {a % b}\n");
        }
    }


    class CustomBigInt : IComparable<CustomBigInt>
    {
        private string value;
        private bool isNegative;


        public CustomBigInt() { value = "0"; isNegative = false; }
        public CustomBigInt(string number)
        {
            if (number.StartsWith("-")) { isNegative = true; value = number.Substring(1); }
            else { isNegative = false; value = number; }
        }
        public CustomBigInt(CustomBigInt other) { this.value = other.value; this.isNegative = other.isNegative; }
        ~CustomBigInt() { value = null; }

        private BigInteger ToSystemBigInt() => BigInteger.Parse((isNegative ? "-" : "") + value);
        private static CustomBigInt FromSystemBigInt(BigInteger num) => new CustomBigInt(num.ToString());


        public static CustomBigInt operator +(CustomBigInt a, CustomBigInt b) => FromSystemBigInt(a.ToSystemBigInt() + b.ToSystemBigInt());
        public static CustomBigInt operator -(CustomBigInt a, CustomBigInt b) => FromSystemBigInt(a.ToSystemBigInt() - b.ToSystemBigInt());
        public static CustomBigInt operator *(CustomBigInt a, CustomBigInt b) => FromSystemBigInt(a.ToSystemBigInt() * b.ToSystemBigInt());
        public static CustomBigInt operator /(CustomBigInt a, CustomBigInt b) => FromSystemBigInt(a.ToSystemBigInt() / b.ToSystemBigInt());
        public static CustomBigInt operator %(CustomBigInt a, CustomBigInt b) => FromSystemBigInt(a.ToSystemBigInt() % b.ToSystemBigInt());


        public static bool operator ==(CustomBigInt a, CustomBigInt b) => a.ToSystemBigInt() == b.ToSystemBigInt();
        public static bool operator !=(CustomBigInt a, CustomBigInt b) => a.ToSystemBigInt() != b.ToSystemBigInt();
        public static bool operator >(CustomBigInt a, CustomBigInt b) => a.ToSystemBigInt() > b.ToSystemBigInt();
        public static bool operator <(CustomBigInt a, CustomBigInt b) => a.ToSystemBigInt() < b.ToSystemBigInt();
        public static bool operator >=(CustomBigInt a, CustomBigInt b) => a.ToSystemBigInt() >= b.ToSystemBigInt();
        public static bool operator <=(CustomBigInt a, CustomBigInt b) => a.ToSystemBigInt() <= b.ToSystemBigInt();


        public int CompareTo(CustomBigInt other)
        {
            if (this > other) return 1;
            if (this < other) return -1;
            return 0;
        }

        public override bool Equals(object obj) => obj is CustomBigInt other && this == other;
        public override int GetHashCode() => value?.GetHashCode() ?? 0;
        public override string ToString() => (isNegative ? "-" : "") + value;
    }
}