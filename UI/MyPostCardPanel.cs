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

namespace WindowsFormsApp.UI
{
    public partial class MyPostCardPanel : Panel
    {
        public MyPostCardPanel()
        {
            InitializeComponent();
        }
        private Post _postData;

        public MyPostCardPanel(Post post, int currentUserID)
        {
            _postData = post;
            this.BackColor = Color.White;
            this.Width = 550;
            this.Height = 200;
            this.Margin = new Padding(0, 5, 0, 5);

            BuildPostLayout(currentUserID);
        }

        private void BuildPostLayout(int currentUserID)
        {

            Color CardBackgroundColor = Color.FromArgb(45, 45, 48);
            Color TextColor = Color.WhiteSmoke;
            Color ButtonBackColor = Color.FromArgb(60, 60, 65);
            Color AccentColor = Color.DodgerBlue;


            this.BackColor = CardBackgroundColor;
            this.ForeColor = TextColor;

            Label lblPostTitle = new Label();
            lblPostTitle.Text = _postData.get_title();
            lblPostTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold | FontStyle.Underline);
            lblPostTitle.Location = new Point(10, 10);
            lblPostTitle.AutoSize = true;
            lblPostTitle.ForeColor = TextColor;



            Label lblContent = new Label();
            lblContent.Text = _postData.get_content();
            lblContent.Location = new Point(10, 40);
            lblContent.MaximumSize = new Size(530, 0);
            lblContent.AutoSize = true;
            lblContent.ForeColor = TextColor;

            Button btnLike = new Button();
            btnLike.Text = $"❤️ Like ({_postData.get_liked_count()})";
            btnLike.Location = new Point(10, 160);
            btnLike.Size = new Size(110, 35);
            btnLike.FlatStyle = FlatStyle.Flat;
            btnLike.FlatAppearance.BorderSize = 0;
            btnLike.BackColor = ButtonBackColor;
            btnLike.ForeColor = TextColor;

            Button btnDislike = new Button();
            btnDislike.Text = $"Edit Post";
            btnDislike.Location = new Point(130, 160);
            btnDislike.Size = new Size(110, 35);
            btnDislike.FlatStyle = FlatStyle.Flat;
            btnDislike.FlatAppearance.BorderSize = 0;
            btnDislike.BackColor = ButtonBackColor;
            btnDislike.ForeColor = TextColor;

            Button btnDlike = new Button();
            btnDlike.Text = $"Delete Post";
            btnDlike.Location = new Point(250, 160);
            btnDlike.Size = new Size(110, 35);
            btnDlike.FlatStyle = FlatStyle.Flat;
            btnDlike.FlatAppearance.BorderSize = 0;
            btnDlike.BackColor = ButtonBackColor;
            btnDlike.ForeColor = TextColor;

            Button btnCommentCount = new Button();
            btnCommentCount.Text = $"💬 Comments ({_postData.get_comment_count()})";
            btnCommentCount.Location = new Point(375, 160);
            btnCommentCount.Size = new Size(110, 35);
            btnCommentCount.FlatStyle = FlatStyle.Flat;
            btnCommentCount.FlatAppearance.BorderSize = 0;
            btnCommentCount.BackColor = ButtonBackColor;
            btnCommentCount.ForeColor = TextColor;

            this.Controls.Add(lblPostTitle);
            this.Controls.Add(lblContent);
            this.Controls.Add(btnLike);
            this.Controls.Add(btnDislike);
            this.Controls.Add(btnDlike);
            this.Controls.Add(btnCommentCount);
        }
    }
}
