using System;
using System.Reflection.Emit;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Lab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            comboBox1.Items.Add("Еліпс");
            comboBox1.Items.Add("Гіпербола");
        }

        // Захист від введення літер
        private void txt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= '0') && (e.KeyChar <= '9')) return;
            if (e.KeyChar == '.') e.KeyChar = ',';
            if (e.KeyChar == ',')
            {
                System.Windows.Forms.TextBox txt = sender as System.Windows.Forms.TextBox;
                if (txt != null && txt.Text.IndexOf(',') != -1) e.Handled = true;
                return;
            }
            if (Char.IsControl(e.KeyChar)) return;
            e.Handled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Function mathFunction = null;

                if (comboBox1.SelectedItem == null)
                {
                    MessageBox.Show("Оберіть функцію (Еліпс або Гіпербола)!");
                    return;
                }

                string selectedType = comboBox1.SelectedItem.ToString();

                double a = Convert.ToDouble(textBox1.Text);
                double b = Convert.ToDouble(textBox2.Text);
                double x = Convert.ToDouble(textBox3.Text);

                if (selectedType == "Еліпс")
                {
                    mathFunction = new Ellipse(a, b);
                }
                else if (selectedType == "Гіпербола")
                {
                    mathFunction = new Hyperbola(a, b);
                }

                // Результат
                if (mathFunction != null)
                {
                    double y = mathFunction.Calculate(x);

                    if (double.IsNaN(y))
                    {
                        label1.Text = $"Результат:\nПри x = {x}\nЗначення y обчислити неможливо";
                    }
                    else
                    {
                        label1.Text = $"Результат:\nПри x = {x}\ny = {y:F4}";
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Будь ласка, заповніть всі поля числами!", "Помилка вводу");
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}