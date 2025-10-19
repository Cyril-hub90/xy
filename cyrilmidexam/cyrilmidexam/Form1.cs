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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            listBox1.Items.Add(" apple - 10");
            listBox1.Items.Add(" saging - 30");
            listBox1.Items.Add(" buko - 100");
            listBox1.Items.Add(" grapes - 40");
            listBox1.Items.Add(" orange - 15");
        }

        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            if(listBox1.SelectedItem != null)
            {
                var selectedItem = listBox1.SelectedItem.ToString();
                var parts = selectedItem.Split(new[] { " - " }, StringSplitOptions.None);

                if(parts.Length == 2)
                {
                    string item = parts[0];
                    string price = parts[1];

                    listBox2.Items.Add(selectedItem);
                    dataGridView1.Rows.Add(item, price);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox2.Items.Clear();
            dataGridView1.Rows.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(listBox2.SelectedItem != null)
            {
                var selectedItem = listBox2.SelectedItem.ToString();

                listBox2.Items.Remove(selectedItem);

                foreach(DataGridViewRow row in dataGridView1.Rows)
                {
                    if(row.Cells[0].Value !=null && row.Cells[1].Value != null)
                    {
                        var item = $"{row.Cells[0].Value} - {row.Cells[1].Value}";

                        if(item == selectedItem)
                        {
                            dataGridView1.Rows.Remove(row);
                        }
                    }
                }

                if(dataGridView1.SelectedRows.Count > 0)
                {
                    var selectedRow = dataGridView1.SelectedRows[0];
                    dataGridView1.Rows.Remove(selectedRow);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            decimal totalPrice = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if(row.Cells[1].Value != null)
                {
                    decimal price = Convert.ToDecimal(row.Cells[1].Value);
                    totalPrice += price;
                }
            }
            textBox1.Text = totalPrice.ToString("N2");

            Form2 frm = new Form2(totalPrice);
            frm.Show();
        }

        

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter && !string.IsNullOrWhiteSpace(textBox2.Text) && !string.IsNullOrWhiteSpace(textBox3.Text))
            {
                dataGridView1.Rows.Add(textBox2.Text, textBox3.Text);
                listBox2.Items.Add($"{textBox2.Text} - {textBox3.Text}");
                textBox3.Clear();
                textBox2.Clear();
            }

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
