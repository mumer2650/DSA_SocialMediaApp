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
    public partial class Create : Navbar 
    {
        App app;

        public Create(App app) : base(app)
        {
            InitializeComponent();
            this.app = app;
        }

        private void Create_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                string title = textBox2.Text.Trim();
                string content = textBox3.Text.Trim();

                if (title != "" && content != "")
                {
                    int current_user_id = app.getCurrentUserId();
                    if (current_user_id != -1)
                    {
                        Post post = new Post(current_user_id, title, content);

                        app.all_posts.Add(post);

                        if (PostDL.addPostInDB(post))
                        {
                            MessageBox.Show("Post Created Succesfully");
                            textBox2.Text = "";
                            textBox3.Text = "";
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Error Adding a Post !!!");
                            return;
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please fill both fields !!!");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error : {ex}");
                return;
            }

        }
    }
}
