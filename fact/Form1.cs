using System;
using System.Windows.Forms;

namespace fact
{
    public partial class Form1 : Form
    {
        private string birth;
     

        public Form1()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string name = txtName.Text.Trim();
            string retypePassword = txtRetypePassword.Text.Trim();



            string gender = chkMale.Checked ? "Male" : "Female";


            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(name) || string.IsNullOrEmpty(gender)|| string.IsNullOrEmpty(retypePassword))
            {
                MessageBox.Show("Please fill out all required fields.");
                return;
            }
            
            if (password != retypePassword)
            {
                MessageBox.Show("Passwords do not match. Please retype your password.");
                txtPassword.Clear();
                txtRetypePassword.Clear();
                txtPassword.Focus();
                return;
            }

            /*if (username == "excalibur.com" && password == "test123")
            {
                
                Form2 f2 = new Form2(username, password, name, gender.Trim(), birth);
                f2.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password.");
            }*/
            Form2 f2 = new Form2(username, password, name, gender.Trim(), birth);
            f2.Show();
            this.Hide();
        }

    

    private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtName.Clear();
           
            chkMale.Checked = false;
            chkFemale.Checked = false;
        }
    }
}
