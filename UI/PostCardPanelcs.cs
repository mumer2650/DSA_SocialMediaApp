using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using WindowsFormsApp.BL;
using WindowsFormsApp.DL;
using WindowsFormsApp.UI;

namespace WindowsFormsApp
{
    internal partial class PostCardPanelcs : Panel
    {
        private Post _postData;
        User user;
        HomePage hm;
        Profile pro;

        public PostCardPanelcs(Post post, User current_user,HomePage hm,Profile pro)
        {
            _postData = post;
            user = current_user;
            this.pro = pro;
            this.hm = hm;
            this.BackColor = Color.White;
            this.Width = 550;
            this.Height = 200;
            this.Margin = new Padding(0, 5, 0, 5);

            BuildPostLayout(current_user);
        }

        private void BuildPostLayout(User current_user)
        {
            Color CardBackgroundColor = Color.Black;          
            Color TextColor = Color.White;                   

            Color LikeColor = Color.DodgerBlue;         
            Color DislikeColor = Color.FromArgb(200, 30, 30);
            Color CommentColor = Color.FromArgb(80, 80, 80); 

            this.BackColor = CardBackgroundColor;
            this.ForeColor = TextColor;
            this.BorderStyle = BorderStyle.FixedSingle;
            this.Padding = new Padding(3); 


            Label lblPostTitle = new Label();
            lblPostTitle.Text = _postData.get_title();
            lblPostTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold | FontStyle.Underline);
            lblPostTitle.Location = new Point(10, 10);
            lblPostTitle.AutoSize = true;
            lblPostTitle.ForeColor = TextColor;

            Label lblAuthorName = new Label();
            bool isPostOfCurrentUser = _postData.get_author_id() == current_user.get_user_id();

            if (isPostOfCurrentUser) 
                lblAuthorName.Text = $"Posted by: {UserDL.getFullnameById(_postData.get_author_id())}  (You)" ;
            else
                lblAuthorName.Text = $"Posted by: {UserDL.getFullnameById(_postData.get_author_id())}";
            lblAuthorName.Font = new Font("Segoe UI", 12, FontStyle.Italic); 
            lblAuthorName.Location = new Point(220, 12);
            lblAuthorName.AutoSize = true;
            lblAuthorName.ForeColor = TextColor;

            Label lblContent = new Label();
            lblContent.Text = _postData.get_content();
            lblContent.Location = new Point(10, 45); 
            lblContent.MaximumSize = new Size(530, 0);
            lblContent.AutoSize = true;
            lblContent.ForeColor = TextColor;
            lblContent.Font = new Font("Segoe UI", 12); 

            Button btnLike = new Button();
            if (!PostDL.isActionAlreadyDone(_postData.get_post_id(), current_user.get_user_id(), "LIKE"))
            {
                btnLike.Text = $"❤️ Like ({_postData.get_liked_count()})";
            }
            else
            {
                btnLike.Text = $"❤️ Liked ({_postData.get_liked_count()})";
            }
            btnLike.Font = new Font("Segoe UI", 10);
            btnLike.Location = new Point(10, 150);
            btnLike.Size = new Size(110, 35);
            btnLike.FlatStyle = FlatStyle.Flat;
            btnLike.FlatAppearance.BorderSize = 0;
            btnLike.BackColor = LikeColor; 
            btnLike.ForeColor = Color.White;
            btnLike.Click += (s, e) => {
            if (!PostDL.isActionAlreadyDone(_postData.get_post_id(), current_user.get_user_id(), "LIKE"))
            {
                    _postData.like_post(current_user.get_user_id());
                    Button senderButton = (Button)s;
                    senderButton.Text = $"❤️ Liked ({_postData.get_liked_count()})";
                    user.recent_action.Push(new UserAction(_postData, "LIKE"));

            }
            else
            {
                _postData.remove_like(current_user.get_user_id());
                Button senderButton = (Button)s;
                senderButton.Text = $"❤️ Like ({_postData.get_liked_count()})";
                user.recent_action.Push(new UserAction(_postData, "UNLIKE"));

            }
                if (pro != null) pro.LoadData();
            };

            Button btnCommentCount = new Button();
            btnCommentCount.Text = $"💬 Comments ({_postData.get_comment_count()})";
            btnCommentCount.Location = new Point(125, 150);
            btnCommentCount.Size = new Size(130, 35);
            btnCommentCount.FlatStyle = FlatStyle.Flat;
            btnCommentCount.FlatAppearance.BorderSize = 0;
            btnCommentCount.BackColor = Color.DarkGreen; 
            btnCommentCount.ForeColor = TextColor;
            btnCommentCount.Font = new Font("Segoe UI", 10);
            btnCommentCount.Click += (s, e) =>
            {
                _postData.all_comments = PostDL.LoadAllComments(_postData);
                AllComments com = new AllComments(_postData,user,hm,pro);
                com.Show();
            };

            Button btnDelete = new Button();
            btnDelete.Text = $"Delete";
            btnDelete.Location = new Point(365, 150);
            btnDelete.Size = new Size(100, 35);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.BackColor = Color.DarkRed;
            btnDelete.ForeColor = TextColor;
            btnDelete.Font = new Font("Segoe UI", 10);
            btnDelete.Click += (s, e) =>
            {
                string message = "Are you sure you want to permanently delete this post?";
                string title = "Confirm Deletion";
                MessageBoxButtons buttons = MessageBoxButtons.YesNo;

                MessageBoxIcon icon = MessageBoxIcon.Question;

                DialogResult result = MessageBox.Show(message, title, buttons, icon);

                if (result == DialogResult.Yes)
                {
                    if (PostDL.DeletePost(_postData.get_post_id()))
                    {
                        _postData.delete_post();
                        if (hm == null) pro.LoadData();
                        else hm.LoadData();
                        MessageBox.Show("Post successfully deleted!", "Success");

                        user.recent_action.Push(new UserAction(_postData, "DELETE"));

                    }
                    else
                    {
                        MessageBox.Show("Error Deleting Post!", "Error");
                    }
                }
                else
                {
                    MessageBox.Show("Deletion cancelled.", "Action Cancelled");
                }
                _postData.delete_post();
            };


            Button btnEdit = new Button();
            btnEdit.Text = $"Edit";
            btnEdit.Location = new Point(260, 150);
            btnEdit.Size = new Size(100, 35);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.BackColor = Color.DarkGray;
            btnEdit.ForeColor = Color.Black;
            btnEdit.Font = new Font("Segoe UI", 10);
            btnEdit.Click += (s, e) =>
            {
                EditPost editPost = new EditPost(_postData,pro,hm);
                editPost.Show();
            };

            Label lblTime = new Label();
            lblTime.Text = $"Posted At:  {_postData.get_DateTime()}";
            lblTime.Location = new Point(440, 14);
            lblTime.MaximumSize = new Size(530, 0);
            lblTime.AutoSize = true;
            lblTime.ForeColor = TextColor;
            lblTime.Font = new Font("Segoe UI", 9);

            this.Controls.Add(lblPostTitle);
            this.Controls.Add(lblAuthorName);
            this.Controls.Add(lblContent);
            this.Controls.Add(btnLike);
            this.Controls.Add(lblTime);
            this.Controls.Add(btnCommentCount);

            if (isPostOfCurrentUser)
            {
                this.Controls.Add(btnEdit);
                this.Controls.Add(btnDelete);
            }

        }
    }
}
