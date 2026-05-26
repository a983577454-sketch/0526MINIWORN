using System;
using System.Windows.Forms;

namespace COFO
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            radioButton1.Checked = true;
            label1.Text = "結果：";
        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (!textBox1.Text.Contains("."))
            {
                if (string.IsNullOrEmpty(textBox1.Text))
                    textBox1.Text = "0.";
                else
                    textBox1.Text += ".";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox1.Text, out double inputTemp))
            {
                double resultTemp = 0;

                if (radioButton1.Checked)
                {
                    resultTemp = inputTemp * (9.0 / 5.0) + 32;
                    label1.Text = $"結果：{inputTemp}°C = {Math.Round(resultTemp, 2)}°F";
                }
                else if (radioButton2.Checked)
                {
                    resultTemp = (inputTemp - 32) * (5.0 / 9.0);
                    label1.Text = $"結果：{inputTemp}°F = {Math.Round(resultTemp, 2)}°C";
                }
            }
            else
            {
                MessageBox.Show("需輸入正確的溫度數字！");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            label1.Text = "結果：";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text += "1";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text += "2";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text += "3";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Text += "4";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Text += "5";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Text += "6";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBox1.Text += "7";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            textBox1.Text += "8";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            textBox1.Text += "9";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            textBox1.Text += "0";
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}