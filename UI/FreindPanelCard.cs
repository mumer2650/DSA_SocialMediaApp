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
    public partial class FreindPanelCard : Panel
    {
        private int _friendData;
        Friends friend;
        Explore explore;
        App app;
        
        public FreindPanelCard(int friendData,Friends friends,App app,Explore explore)
        {
            _friendData = friendData;
            this.app = app;
            this.friend = friends;
            this.explore = explore;
            // --- BASE CARD STYLING ---
            this.BackColor = Color.FromArgb(45, 45, 48); // Dark Gray card background
            this.Size = new Size(400, 70); // Fixed size for cleanliness
            this.Margin = new Padding(0, 0, 0, 1); 

            BuildFriendLayout();
        }

        private void BuildFriendLayout()
        {
            Color accentColor = Color.FromArgb(0, 120, 215); 
            Color secondaryButtonColor = Color.FromArgb(50, 50, 55);
            Color deleteColor = Color.FromArgb(200, 40, 40); 
            Color foregroundColor = Color.WhiteSmoke;
            Color hoverColor = Color.FromArgb(40, 40, 45); 

            Panel pnlFriendEntry = new Panel();
            pnlFriendEntry.Dock = DockStyle.Top; // Or use an appropriate layout
            pnlFriendEntry.Height = 70; // Set a standard height for consistency
            pnlFriendEntry.Padding = new Padding(10);
            pnlFriendEntry.BackColor = Color.FromArgb(32, 32, 32); // Darker background

            // Optional: Add hover effect to the panel for a professional touch
            pnlFriendEntry.MouseEnter += (s, e) => { pnlFriendEntry.BackColor = hoverColor; };
            pnlFriendEntry.MouseLeave += (s, e) => { pnlFriendEntry.BackColor = Color.FromArgb(32, 32, 32); };

            string defaultImagePath = "D:\\Study\\ThirdSemester\\DSA\\Lab\\LabProject\\WindowsFormsApp\\user_img.png";
            
            // --- 2. Picture Box (Avatar) ---
            PictureBox picIcon = new PictureBox
            {
                Size = new Size(50, 50),
                Location = new Point(10, 10), 
                BackColor = secondaryButtonColor, // Consistent placeholder color
                SizeMode = PictureBoxSizeMode.Zoom,
     
            };

            picIcon.Image = Image.FromFile(defaultImagePath);
            pnlFriendEntry.Controls.Add(picIcon);

            // --- 3. Full Name Label ---
            Label lblFullName = new Label
            {
                Text = UserDL.getFullnameById(_friendData),
                Location = new Point(70, 10), 
                Font = new Font("Segoe UI", 12, FontStyle.Bold), 
                ForeColor = foregroundColor,
                AutoSize = true,
            };
            pnlFriendEntry.Controls.Add(lblFullName);

            Label lblUsername = new Label
            {
                Text = $"@{UserDL.getUsernameById(_friendData)} (ID: {_friendData})",
                Location = new Point(70, 35), 
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = Color.FromArgb(170, 170, 170), 
                AutoSize = true,
            };
            pnlFriendEntry.Controls.Add(lblUsername);


            int panelWidth = 600;
            int buttonWidth = 100;
            int rightPadding = 15;

            Button btnView = new Button
            {
                Text = "View Profile",
                Location = new Point(panelWidth - rightPadding - buttonWidth, 20),
                Size = new Size(buttonWidth, 30), 
                FlatStyle = FlatStyle.Flat,
                //FlatAppearance.BorderSize = 0,
                BackColor = accentColor, 
                ForeColor = Color.White,
                Cursor = Cursors.Hand 
            };
            pnlFriendEntry.Controls.Add(btnView);

            btnView.Click += (s, e) =>
            {
                User user = UserDL.getUserById(_friendData);
                OthersProfile othersProfile = new OthersProfile(user,app.current_user,friend,explore);
                othersProfile.Show();
            };

           
            Button btnRemove = new Button
            {
                Text = "Remove",
                Location = new Point(panelWidth - rightPadding - (buttonWidth * 2) - 10, 20), // 10px spacing
                Size = new Size(buttonWidth, 30),
                FlatStyle = FlatStyle.Flat,
                //Flat.BorderSize = 0,
                BackColor = secondaryButtonColor, // Start with the secondary color
                ForeColor = foregroundColor,
                Cursor = Cursors.Hand
            };

            // Add hover effect for the Remove button to highlight danger
            btnRemove.MouseEnter += (s, e) => { btnRemove.BackColor = deleteColor; };
            btnRemove.MouseLeave += (s, e) => { btnRemove.BackColor = secondaryButtonColor; };

            btnRemove.Click += (s, e) => {
                // Use the confirmation box suggested earlier
                DialogResult result = MessageBox.Show($"Are you sure you want to remove {UserDL.getFullnameById(_friendData)}?", "Confirm Removal", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    if (UserDL.RemoveFriendship(app.current_user.get_user_id(), _friendData))
                    {
                        app.current_user.friends.Remove(_friendData);
                    }
                    this.Controls.Remove(pnlFriendEntry); 
                }
            };
            pnlFriendEntry.Controls.Add(btnRemove);

            this.Controls.Add(pnlFriendEntry);
        }
    }
}