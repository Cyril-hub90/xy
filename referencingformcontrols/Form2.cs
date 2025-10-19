using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace referencingformcontrols
{
    public partial class Form2 : Form
    {
        private TextBox t1;
        private ComboBox c1;
        public Form2(TextBox p1, ComboBox p2)
        {
            InitializeComponent();
            t1 = p1;
            c1 = p2;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            textBox1.Text = t1.Text;
            textBox2.Text = c1.Text;
            Form1 frm1 = new Form1();
            frm1.Close();

        }
    }
}
