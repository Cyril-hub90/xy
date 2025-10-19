using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace labprac
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        float celsius, fahrenheit, output;

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
            if (float.TryParse(textBox1.Text, out float inputValue))
            {
                
                if (radioButton1.Checked)
                {
                    
                    output = (inputValue - 32) * 5 / 9;
                    textBox2.Text = output.ToString("0.00");
                }
                else if (radioButton2.Checked)
                {
                    
                    output = (inputValue * 9 / 5) + 32;
                    textBox2.Text = output.ToString("0.00");
                }
                else
                {
                    textBox2.Clear();
                }
            }
            else
            {
                
                textBox2.Clear();
            }
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            txtBinary.Clear();
            if (int.TryParse(txtNumber.Text, out int number))
            {
                int quotient = number;
                List<int> remainders = new List<int>();

                
                while (quotient > 0)
                {
                    int remainder = quotient % 2;
                    remainders.Add(remainder);

                    listBox1.Items.Add($"Quotient: {quotient} | Remainder: {remainder}");
                    quotient /= 2;
                }

                
                remainders.Reverse();

                
                string binary = string.Join("", remainders);
                txtBinary.Text = binary;
            }
            else
            {
                MessageBox.Show("Please enter a valid whole number.");
            }
        }
    

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            textBox1_TextChanged(sender, e); 
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            textBox1_TextChanged(sender, e); 
        }
    }
}
