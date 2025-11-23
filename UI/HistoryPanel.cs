using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Google.Protobuf.WellKnownTypes;
using WindowsFormsApp.BL;
using WindowsFormsApp.DL;

namespace WindowsFormsApp.UI
{
    public partial class HistoryPanel : Panel
    {
        private UserAction _actionData;
        private User _currentUser;

        private readonly Color CARD_BG = Color.FromArgb(45, 45, 48); // Dark Gray background
        private readonly Color TEXT_WHITE = Color.WhiteSmoke;
        private readonly Color ACCENT_RED = Color.FromArgb(200, 30, 30);
        public HistoryPanel(UserAction action, User currentUser)
        {
            _actionData = action;
            _currentUser = currentUser;

            // --- BASE STYLING ---
            this.BackColor = CARD_BG;
            this.Size = new Size(550, 60); // Fixed size for clean stacking
            this.Margin = new Padding(5);

            BuildLayout();
        }

        private void BuildLayout()
        {
            
            string postTitle = _actionData.action_on.get_title();

            Label lblActionType = new Label();
            lblActionType.Text = GetActionDisplay(_actionData.action_type);
            lblActionType.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblActionType.Location = new Point(10, 8);
            lblActionType.ForeColor = TEXT_WHITE;
            lblActionType.AutoSize = true;

            Label lblPostTitle = new Label();
            lblPostTitle.Text = postTitle;
            lblPostTitle.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            lblPostTitle.Location = new Point(160, 10);
            lblPostTitle.ForeColor = Color.LightGray; 
            lblPostTitle.AutoSize = true;


            Button btnUndo = new Button();
            btnUndo.Text = "↩️ Undo";
            btnUndo.Location = new Point(430, 15);
            btnUndo.Size = new Size(100, 30);
            btnUndo.FlatStyle = FlatStyle.Flat;
            btnUndo.FlatAppearance.BorderSize = 0;
            btnUndo.BackColor = ACCENT_RED; 
            btnUndo.ForeColor = TEXT_WHITE;

            btnUndo.Click += (s, e) => {
                if (_currentUser.recent_action.Count != 0)
                {
                    UserAction userAction = _currentUser.recent_action.Peek();
                    if (userAction.action_type == "LIKE")
                    {
                        string message = $"Are you sure you want to Unlike \"{userAction.action_on.get_title()}\" post?";
                        string title = "Confirm Unlike";
                        MessageBoxButtons buttons = MessageBoxButtons.YesNo;

                        MessageBoxIcon icon = MessageBoxIcon.Question;

                        DialogResult result = MessageBox.Show(message, title, buttons, icon);


                        if (result == DialogResult.Yes)
                        {
                            userAction.action_on.remove_like(_currentUser.get_user_id());
                            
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
                            userAction.action_on.like_post(_currentUser.get_user_id());
                            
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
                                
                            }
                        }
                    }

                }
                else
                {
                    MessageBox.Show("No Action to Undo!!!");
                }

            };

            this.Controls.Add(lblActionType);
            this.Controls.Add(lblPostTitle);
            this.Controls.Add(btnUndo);
        }
        private string GetActionDisplay(string type)
        {
            switch (type)
            {
                case "DELETE": return "🗑️ POST DELETED";
                case "LIKE": return "❤️ POST LIKED";
                case "UNLIKE": return "💔 LIKE REMOVED";
                default: return "ACTION RECORDED";
            }
        }
    }
}
