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

namespace WindowsFormsApp.UI
{
    public partial class CommentCard : Panel
    {
        private string AuthorUsername;
        private string comment;

        private readonly Color CardBackgroundColor = Color.FromArgb(40, 40, 40);
        private readonly Color TextColor = Color.WhiteSmoke;
        public CommentCard(string AuthorUsername,string comment)
        {
            this.AuthorUsername = AuthorUsername;
            this.comment = comment;

            this.BackColor = CardBackgroundColor;
            this.Padding = new Padding(8);
            this.BorderStyle = BorderStyle.FixedSingle;
            this.Width = 380; 
            this.AutoSize = true; 

            BuildCommentLayout();
        }
        private void BuildCommentLayout()
        {

            Label lblUsername = new Label();
            lblUsername.Text = AuthorUsername;
            lblUsername.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblUsername.Location = new Point(5, 5);
            lblUsername.ForeColor = Color.DodgerBlue; 
            lblUsername.AutoSize = true;

            Label lblCommentContent = new Label();
            lblCommentContent.Text = comment;
            lblCommentContent.Location = new Point(5, 25); 
            lblCommentContent.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblCommentContent.ForeColor = TextColor;

            //lblCommentContent.MaximumSize = new Size(this.Width - 15, 0);

            lblCommentContent.MaximumSize = new Size(400, 0);
            lblCommentContent.AutoSize = true;

            this.Controls.Add(lblUsername);
            this.Controls.Add(lblCommentContent);

            int totalHeight = lblCommentContent.Location.Y + lblCommentContent.Height + 5;
            this.Height = Math.Max(totalHeight, 40); 
        }
    }
}
