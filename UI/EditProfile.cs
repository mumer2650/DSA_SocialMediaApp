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
    public partial class EditProfile : Form
    {
        App app;
        Profile p;

        public EditProfile(App app,Profile p)
        {
            this.p = p;
            this.app = app;
            InitializeComponent();
            LoadEdit();
        }

        void LoadEdit()
        {
            textBox1.Text = app.current_user.get_fullname();
            textBox2.Text = app.current_user.get_username();
            radioButton2.Checked = true;
        }


        // save edit
        private void button1_Click(object sender, EventArgs e)
        {
            bool isUsernameChanged = textBox2.Text != app.current_user.get_username();
            string fullname = textBox1.Text.Trim();
            string username = textBox2.Text.Trim();

            if (isUsernameChanged && UserDL.isDuplicateUsername(username))
            {
                MessageBox.Show("Username Already Taken!!!");
                return;
            }

            if (radioButton1.Checked)
            {
                string current_password = textBox3.Text.Trim();
                string new_password = textBox4.Text.Trim();

                if (current_password == "" || new_password == "") 
                {
                    MessageBox.Show("Password Field is Empty !!!");
                    return;
                }
                else if (app.current_user.isValidPassword(current_password))
                {
                    if (UserDL.EditUser(app.current_user.get_user_id(), fullname, username, new_password))
                    {
                        app.current_user.EditUser(username, fullname, new_password);
                        MessageBox.Show("Changes Saved Successfully ");
                    }
                    else
                    {
                        MessageBox.Show("Error Updating User Password");
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Invalid Current Password!!!");
                     return;
                }
            }
            else
            {
                if (UserDL.EditUser(app.current_user.get_user_id(), fullname, username))
                {
                    app.current_user.EditUser(username, fullname);
                    MessageBox.Show("Changes Saved Successfully ");
                }
                
            }
            p.LoadProfile();
            this.Hide();

        }

        // cancel
        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide(); 
        }
    }
}
