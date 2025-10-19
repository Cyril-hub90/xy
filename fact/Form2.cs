using System;
using System.Linq;
using System.Windows.Forms;

namespace fact
{
    public partial class Form2 : Form
    {
        private string username, password, name, gender, birth;

        public Form2(string username, string password, string name, string gender, string birth)
        {
            InitializeComponent();
            this.username = username;
            this.password = password;
            this.name = name;
            this.gender = gender;
            this.birth = birth;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            
            lblWelcome.Text = $"Welcome, {username}!";
            
        
            txtName.Text = name;
           
          

            
            dgvUsers.Rows.Add(username, password );
            if (gender == "Male")
                chkMale2.Checked = true;
            else
                chkFemale2.Checked = true;
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            listBox2.Items.Clear();
            txtResult.Clear();

            if (!int.TryParse(txtArraySize.Text, out int n) || n <= 0 || n > 10)
            {
                MessageBox.Show("Must be 1–10 only.");
                return;
            }

            for (int i = n; i >= 1; i--)
                listBox1.Items.Add(i);

            for (int i = n; i >= 1; i--)
            {
                string part = string.Join("x", Enumerable.Range(1, i).Reverse());
                long total = Factorial(i);
                listBox2.Items.Add($"{i}! = {part} = {total}");
            }

            txtResult.Text = Factorial(n).ToString();
        }

        private long Factorial(int num)
        {
            long fact = 1;
            for (int i = 1; i <= num; i++)
                fact *= i;
            return fact;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            listBox2.Items.Clear();
            txtArraySize.Clear();
            txtResult.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Form1().Show();
        }
    }
}
