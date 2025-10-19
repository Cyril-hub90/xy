using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace samplewinforms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
       private CheckBox chk;
        double total = 0.00;
       
        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.Text = "Ryan Fermo";
            txtName.Text = "C#";

            comboBox1.Items.Add("Educ");
            comboBox1.Items.Add("Archi");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            MessageBox.Show(textBox1.Text);
        }

        private void textBox2_Click(object sender, EventArgs e)
        {
            textBox2.Text = textBox1.Text;
            textBox2.BackColor = Color.Red;
        }


        private void btnLoad_Click(object sender, EventArgs e)
        {
            Form2 frm2 = new Form2();
            frm2.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked==true)
            {
                MessageBox.Show(radioButton1.Text);
            }
            if (radioButton2.Checked == true)
            {
                MessageBox.Show(radioButton2.Text);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            CheckBox[] chk = { checkBox1, checkBox2, checkBox3 };
            foreach (CheckBox color in chk)
            {
                if (color.Checked == true)
                {
                    MessageBox.Show(color.Text);
                }

            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            MessageBox.Show(comboBox1.SelectedIndex.ToString());
            MessageBox.Show(comboBox1.SelectedItem.ToString());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    listBox2.Items.Add(listBox1.SelectedItem);
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("You must select an item" + ex.Message);
            //}
            try
            {
                for (int x = 0; x < listBox1.SelectedItems.Count; x++)
                {
                    listBox2.Items.Add(listBox1.SelectedItems[x]);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("You must select an item" + ex.Message);
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            for (int x = listBox2.SelectedIndices.Count - 1; x >= 0; x--)
            {
                int index = listBox2.SelectedIndices[x];
                listBox2.Items.RemoveAt(index);
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            MessageBox.Show(dateTimePicker1.Value.ToString("yyyy-MM-dd"));
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            MessageBox.Show(monthCalendar1.SelectionRange.Start.ToString("yyyy-MMd-dd"));

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_Click(object sender, EventArgs e)
        {
            total = double.Parse(textBox4.Text)* double.Parse(textBox5.Text);
            textBox6.Text = total.ToString();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
