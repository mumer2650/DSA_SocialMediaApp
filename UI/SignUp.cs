using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp.DL;
using WindowsFormsApp.BL;

namespace WindowsFormsApp.UI
{
    public partial class SignUp : Form
    {
        App app;
        public SignUp(App app)
        {
            InitializeComponent();
            this.app = app;
        }

        private void SignUp_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Login login = new Login(app);
            this.Hide();
            login.ShowDialog();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            try
            {
                string username = textBox1.Text;
                string password = textBox2.Text;
                string fullname = textBox3.Text;

                if (username == "" || password == "" || fullname == "")
                {
                    MessageBox.Show("Please fill all fields!!!");
                    return;
                }
                else if (UserDL.isDuplicateUsername(username)) 
                {
                    MessageBox.Show("Username Already Exisits !!!");
                    return;
                }
                else
                {
                    User user = new User(fullname, username, password);
                    app.add_new_user(user);
                    if (UserDL.AddUserInDB(user))
                    {
                        MessageBox.Show("Account created ");
                    }
                    else
                    {
                        MessageBox.Show("Error creating account !!!");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error : {ex} !!!");
                return;
            }
        }
    }
}
