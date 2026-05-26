using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace _123A123B
{
    public partial class Form1 : Form
    {
        private string answer = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random rand = new Random();
            List<int> numbers = new List<int>();

            while (numbers.Count < 4)
            {
                int num = rand.Next(0, 10);
                if (!numbers.Contains(num))
                {
                    numbers.Add(num);
                }
            }

            answer = string.Join("", numbers);

            listBox1.Items.Clear();
            textBox1.Clear();

            button1.Enabled = false; 
            button2.Enabled = true;  
            button3.Enabled = true;  
            button4.Enabled = true;  

            MessageBox.Show("已選好 4 個不重複的數字，開始猜測。");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(answer))
            {
                MessageBox.Show($"答案是：{answer}看答案");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string input = textBox1.Text.Trim();

            if (input.Length != 4)
            {
                MessageBox.Show("輸入 4 位數字！");
                return;
            }

            if (!int.TryParse(input, out _))
            {
                MessageBox.Show("請輸入不重複的數字！");
                return;
            }
            int A = 0;
            int B = 0;

            for (int i = 0; i < 4; i++)
            {
                if (input[i] == answer[i])
                {
                    A++;
                }
                else if (answer.Contains(input[i]))
                {
                    B++;
                }
            }

            listBox1.Items.Add($"{input} : {A}A{B}B");

            if (A == 4)
            {
                MessageBox.Show("你猜對了！結束");
                ResetGameToInit();
            }
            else
            {
                textBox1.Clear();
                textBox1.Focus(); 
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"放棄！正確答案是：{answer}");
            ResetGameToInit();
        }
        private void ResetGameToInit()
        {
            button1.Enabled = true;   
            button2.Enabled = false;  
            button3.Enabled = false;  
            button4.Enabled = false;  
        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}