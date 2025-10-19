using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cyrilmidexam
{
    public partial class Form2 : Form
    {
        decimal totalAmount;
        public Form2(decimal total)
        {
            InitializeComponent();
            totalAmount = total;
            label1.Text = "P" + totalAmount.ToString("N2");
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            decimal amount = decimal.Parse(textBox1.Text);

            decimal change = amount - totalAmount;

            label2.Text = "The Change is P" + change.ToString("N2");
        }
    }
}
