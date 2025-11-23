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
    public partial class Profile : Navbar
    {
        App app;
        public Profile() : base() { }
        public Profile(App app) : base(app)
        {
            this.app = app;
            InitializeComponent();
            LoadData();
            LoadFriends();
            LoadProfile();
        }

        void LoadFriends()
        {
            app.current_user.friends.Clear();
            List<(int, int)> list = UserDL.LoadAllFriends();

            foreach (var friend in list)
            {
                int freind_id = 0;
                if (app.current_user.get_user_id() == friend.Item1)
                {
                    freind_id = friend.Item2;
                }
                else if (app.current_user.get_user_id() == friend.Item2)
                {
                    freind_id = friend.Item1;
                }
                if (freind_id > 0)
                    app.current_user.friends.Add(freind_id);
            }
        }

        public void LoadProfile()
        {
            label9.Text = app.current_user.get_fullname();
            label8.Text = app.current_user.get_username();



            label12.Text = app.current_user.friends.Count.ToString();

            int likeCount = 0;
            foreach (var post in app.current_user.my_posts)
            {
                likeCount += post.liked_by.Count;
            }
            label13.Text = likeCount.ToString();
        }

        public void LoadData()
        {

            mypostPanel.Controls.Clear();

            app.all_posts.Clear();
            app.all_posts = PostDL.LoadAllPosts();

            app.current_user.my_posts = PostDL.LoadMyPosts(app.current_user.get_user_id());


            foreach (Post p in app.current_user.my_posts)
            {
                if (!p.is_deleted)
                {
                    p.liked_by = PostDL.GetUserIDsWithAction(p.get_post_id(), "LIKE");
                    p.all_comments = PostDL.LoadAllComments(p);
                    PostCardPanelcs card = new PostCardPanelcs(p, app.getCurrentUser(), null,this);

                    card.Width = mypostPanel.ClientSize.Width - 10;
                    mypostPanel.Controls.Add(card);
                }
            }
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }


        // edit profile
        private void button1_Click(object sender, EventArgs e)
        {
            EditProfile editProfile = new EditProfile(app,this);
            editProfile.ShowDialog();
        }

        private void Profile_Load(object sender, EventArgs e)
        {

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
