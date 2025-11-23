using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using WindowsFormsApp.BL;
using WindowsFormsApp.DL;

namespace WindowsFormsApp.UI
{
    public partial class HomePage : Navbar
    {
        App app;

        public HomePage(App app) : base(app)
        {
            this.app = app;
            InitializeComponent();
            LoadData();
        }

        public void LoadData()
        {
            radioButton1.Checked = true;
            radioButton1.ForeColor = Color.YellowGreen;
            radioButton2.ForeColor = Color.White;
            radioButton2.Checked = false;
            flowLayoutPanel.Controls.Clear();

            app.all_posts.Clear();
            app.all_posts = PostDL.LoadAllPosts();


            foreach (Post p in app.all_posts)
            {
                if (!p.is_deleted)
                {
                    p.liked_by = PostDL.GetUserIDsWithAction(p.get_post_id(), "LIKE");
                    p.all_comments = PostDL.LoadAllComments(p);
                    app.main_feed.Enqueue(p);
                }
            }

            while (app.main_feed.Count != 0)
            {
                PostCardPanelcs card = new PostCardPanelcs(app.main_feed.First(), app.getCurrentUser(),this,null);
                app.main_feed.Dequeue();

                card.Width = flowLayoutPanel.ClientSize.Width - 10;
                flowLayoutPanel.Controls.Add(card);
            }

        }


        private void HomePage_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Create create = new Create(app);
            this.Hide();
            create.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {

            try
            {
                string keyword = textBox1.Text.Trim();
                if (keyword != "")
                {
                    flowLayoutPanel.Controls.Clear();
                    List<Post> searchedData = app.SearchPosts(keyword);
                    foreach (Post post in searchedData) {
                        if (!post.is_deleted)
                        {
                            PostCardPanelcs card = new PostCardPanelcs(post, app.getCurrentUser(), this,null);

                            card.Width = flowLayoutPanel.ClientSize.Width - 10;
                            flowLayoutPanel.Controls.Add(card);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error : {ex}");
                return;
            }
        }

        // last viewed
        private void button6_Click(object sender, EventArgs e)
        {
            if (app.current_user.recently_viewed.Count != 0)
            {
                Form form = app.current_user.recently_viewed.Peek();
                app.current_user.recently_viewed.Pop();

                this.Close();
                form.ShowDialog();
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                radioButton2.ForeColor = Color.GreenYellow;
                radioButton1.ForeColor = Color.White;
                try
                {
                    flowLayoutPanel.Controls.Clear();
                    List<Post> sorted = app.SortPostsByLikes();
                    foreach (Post post in sorted)
                    {
                        if (!post.is_deleted)
                        {
                            PostCardPanelcs card = new PostCardPanelcs(post, app.getCurrentUser(), this, null);

                            card.Width = flowLayoutPanel.ClientSize.Width - 10;
                            flowLayoutPanel.Controls.Add(card);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error : {ex}");
                    return;
                }
            }
            else
            {
                LoadData();
            }
        }


        // undo
        private void button4_Click(object sender, EventArgs e)
        {
            if (app.current_user.recent_action.Count != 0)
            {
                UserAction userAction = app.current_user.recent_action.Peek();
                if (userAction.action_type == "LIKE")
                {
                    string message = $"Are you sure you want to Unlike \"{userAction.action_on.get_title()}\" post?";
                    string title = "Confirm Unlike";
                    MessageBoxButtons buttons = MessageBoxButtons.YesNo;

                    MessageBoxIcon icon = MessageBoxIcon.Question;

                    DialogResult result = MessageBox.Show(message, title, buttons, icon);


                    if (result == DialogResult.Yes)
                    {
                        userAction.action_on.remove_like(app.current_user.get_user_id());
                        this.LoadData();
                    }
  
                }
                else if (userAction.action_type == "UNLIKE")
                {
                    string message = $"Are you sure you want to Like \"{userAction.action_on.get_title()}\" post?";
                    string title = "Confirm Like";
                    MessageBoxButtons buttons = MessageBoxButtons.YesNo;

                    MessageBoxIcon icon = MessageBoxIcon.Question;

                    DialogResult result = MessageBox.Show(message, title, buttons, icon);

                    if (result == DialogResult.Yes)
                    {
                        userAction.action_on.like_post(app.current_user.get_user_id());
                        this.LoadData();
                    }     

                }
                else if (userAction.action_type == "DELETE")
                {
                    string message = $"Are you sure you want to Recover \"{userAction.action_on.get_title()}\" post?";
                    string title = "Confirm Delete";
                    MessageBoxButtons buttons = MessageBoxButtons.YesNo;

                    MessageBoxIcon icon = MessageBoxIcon.Question;

                    DialogResult result = MessageBox.Show(message, title, buttons, icon);

                    if (result == DialogResult.Yes)
                    {
                        if (PostDL.RecoverPost(userAction.action_on.get_post_id()))
                        {
                            userAction.action_on.is_deleted = false;
                            this.LoadData();
                        }
                        
                    }

                }

            }
            else
            {
                MessageBox.Show("No Action to Undo!!!");
            }
        }
    }
}
