using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp.BL;
using WindowsFormsApp.DL;

namespace WindowsFormsApp.UI
{
    public partial class Login : Form
    {
        User current_user;
        App app;
        public Login(App app)
        {
            InitializeComponent();
            LoadApp(app);

        }

        public void LoadApp(App app)
        {
            this.app = app;
            app.all_users = UserDL.LoadAllUsers();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            try
            {
                string username = this.textBox1.Text;
                string password = this.textBox2.Text;

                if (username == "" || password == "")
                {
                    MessageBox.Show("Please fill both fields!!!");
                    return;
                }
                else
                {
                    if (app.userLogin(username, password))
                    {
                        MessageBox.Show("Login succesfull ");

                        current_user = app.getCurrentUser(username, password);
                        app.setCurrentUser(current_user);

                        HomePage homePage = new HomePage(app);
                        this.Hide();
                        homePage.ShowDialog();
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Invalid Username or password !!!");
                        return;
                    }
                }
            }
            catch (Exception ex) {
                MessageBox.Show($"Error : {ex} !!!");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SignUp signUp = new SignUp(app);
            this.Hide();
            signUp.ShowDialog();
        }
    }
}
