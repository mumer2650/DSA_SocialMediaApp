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
    public partial class ExplorePanelCard : Panel
    {
        private User _Data;
        private App app;
        Explore explore;
        public ExplorePanelCard(App app,User Data,Explore explore)
        {
            _Data = Data;
            this.app = app;
            this.explore = explore;
            this.BackColor = Color.FromArgb(45, 45, 48); 
            this.Size = new Size(400, 70); 
            this.Margin = new Padding(0, 0, 0, 1); 

            BuildFriendLayout();
        }

        private void BuildFriendLayout()
        {
            // --- STYLING CONSTANTS ---
            Color accentColor = Color.FromArgb(0, 150, 255);       
            Color secondaryButtonColor = Color.FromArgb(50, 50, 55); 
            Color containerBackground = Color.FromArgb(32, 32, 32);  
            Color foregroundColor = Color.WhiteSmoke;
            Color subTextColor = Color.FromArgb(170, 170, 170);      

            int cardHeight = 70;
            int buttonWidth = 100; // Wider than original 80
            int buttonHeight = 28; // Taller than original 25
            int rightPadding = 15;
            int buttonSpacing = 5;
            int panelWidth = 600;

            // --- 1. Container Panel ---
            Panel pnlUserEntry = new Panel
            {
                Dock = DockStyle.Top,
                Height = cardHeight,
                Padding = new Padding(10),
                BackColor = containerBackground,
                Cursor = Cursors.Default
            };

            pnlUserEntry.MouseEnter += (s, e) => { pnlUserEntry.BackColor = Color.FromArgb(40, 40, 45); };
            pnlUserEntry.MouseLeave += (s, e) => { pnlUserEntry.BackColor = containerBackground; };


            string defaultImagePath = "D:\\Study\\ThirdSemester\\DSA\\Lab\\LabProject\\WindowsFormsApp\\user_img.png";
            PictureBox picIcon = new PictureBox
            {
                Size = new Size(50, 50),
                Location = new Point(10, 10),
                BackColor = secondaryButtonColor,
                SizeMode = PictureBoxSizeMode.Zoom,
            };

            picIcon.Image = Image.FromFile(defaultImagePath);
            pnlUserEntry.Controls.Add(picIcon);

            Label lblFullName = new Label
            {
                Text = _Data.get_fullname(),
                Location = new Point(70, 10),
                Font = new Font("Segoe UI", 12, FontStyle.Bold), 
                ForeColor = foregroundColor,
                AutoSize = true,
            };
            pnlUserEntry.Controls.Add(lblFullName);

            Label lblUsername = new Label
            {
                Text = $"@{_Data.get_username()} (ID: {_Data.get_user_id()})",
                Location = new Point(70, 35),
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = subTextColor,
                AutoSize = true,
            };
            pnlUserEntry.Controls.Add(lblUsername);

            int btnViewX = panelWidth - rightPadding - buttonWidth;
            int btnAddX = btnViewX - buttonWidth - buttonSpacing;
            int buttonY = (cardHeight - buttonHeight) / 2;

            Button btnView = new Button
            {
                Text = "View Profile",
                Location = new Point(btnViewX, buttonY),
                Size = new Size(buttonWidth, buttonHeight),
                FlatStyle = FlatStyle.Flat,
                //FlatAppearance.BorderSize = 0,
                BackColor = secondaryButtonColor,
                ForeColor = foregroundColor,
                Cursor = Cursors.Hand
            };
            btnView.Click += (s, e) =>
            {
                User user = UserDL.getUserById(_Data.get_user_id());
                OthersProfile othersProfile = new OthersProfile(user, app.current_user, null, explore);
                othersProfile.Show();
            };

            pnlUserEntry.Controls.Add(btnView);

            Button btnAddFriend = new Button
            {
                Text = "ADD Friend",
                Location = new Point(btnAddX, buttonY),
                Size = new Size(buttonWidth, buttonHeight),
                FlatStyle = FlatStyle.Flat,
                //FlatAppearance.BorderSize = 0,
                BackColor = accentColor, // Clear primary color
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };

            btnAddFriend.MouseEnter += (s, e) => { btnAddFriend.BackColor = Color.FromArgb(50, 170, 255); };
            btnAddFriend.MouseLeave += (s, e) => { btnAddFriend.BackColor = accentColor; };

            btnAddFriend.Click += (s, e) => {
                try
                {
                    DialogResult result = MessageBox.Show($"Do you really want to add {_Data.get_fullname()} as a friend?", "Confirm Removal", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes && UserDL.MakeFriends(app.current_user.get_user_id(), _Data.get_user_id()))
                    {
                        app.current_user.add_new_freind(_Data.get_user_id());
                        explore.LoadUsersAndFriends();
                        MessageBox.Show($"New Friend Added @{_Data.get_fullname()}!", "SUCCESS");
                        return;
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show($"Error : {ex}", "Error");
                    return;
                }
            };
            pnlUserEntry.Controls.Add(btnAddFriend);

            this.Controls.Add(pnlUserEntry);
        }
    }
}
