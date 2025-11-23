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
    public partial class EditPost : Form
    {
        Post _post;
        Profile pro;
        HomePage homePage;
        public EditPost(Post post,Profile pro,HomePage hm)
        {
            this.pro = pro;
            this.homePage = hm;
            _post = post;
            InitializeComponent();
            LoadPost();
        }

        void LoadPost()
        {
            textBox1.Text = _post.get_title();
            textBox2.Text = _post.get_content();
        }


        // Edit Button
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string title = textBox1.Text;
                string content = textBox2.Text;

                int post_id = _post.get_post_id();

                if (PostDL.EditPost(post_id, title, content))
                {
                    _post.set_title(title);
                    _post.set_content(content);

                    MessageBox.Show("Post Updated Successfully!","Success");
                    if (homePage!=null) homePage.LoadData();
                    else pro.LoadData();
                }
                else
                {
                    MessageBox.Show($"Error Updating Post!", "Error");
                }
            }
            catch (Exception ex){
                MessageBox.Show($"Error Updating Post : {ex}!", "Error");
            }
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
