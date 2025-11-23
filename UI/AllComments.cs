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
    public partial class AllComments : Form
    {
        Post p;
        User user;
        HomePage hm;
        Profile pro;
        public AllComments(Post post,User currentUser, HomePage hm,Profile pro)
        {
            p = post;
            this.pro = pro;
            user = currentUser;
            InitializeComponent();
            LoadComments();
            this.hm = hm;
        }

        void LoadComments()
        {
            if (p.all_comments.Count == 0)
                label3.Text = "No Comments";
            else
                label3.Text = "All Comments";
            ComPanel.Controls.Clear();
            List<string> dummyComments = new List<string>();

            foreach (var (authorId, commentText) in p.all_comments)
            {

                CommentCard card = new CommentCard(UserDL.getUsernameById(authorId), commentText);

                card.Width = ComPanel.ClientSize.Width - 5;

                ComPanel.Controls.Add(card);
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                string content = textBox1.Text.Trim();
                if (content != "")
                {
                    PostDL.AddCommentToPost(p.get_post_id(), user.get_user_id(), content);
                    p.all_comments.Add((user.get_user_id(), content));
                    textBox1.Text = "";
                    LoadComments();
                    if (hm != null) hm.LoadData();
                    else pro.LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error {ex}");
            }
        }
    }
}
