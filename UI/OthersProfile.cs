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
using Google.Protobuf.WellKnownTypes;
using WindowsFormsApp.BL;
using WindowsFormsApp.DL;

namespace WindowsFormsApp.UI
{
    public partial class OthersProfile : Form
    {
        User user;
        User current_user;
        Friends fr;
        Explore xp;
        public OthersProfile(User user,User current_user, Friends fr, Explore xp)
        {
            this.user = user;
            this.current_user = current_user;
            InitializeComponent();
            LoadUsersData();
            this.fr = fr;
            this.xp = xp;
        }

        void LoadUsersData()
        {
            bool isFreind = UserDL.areFriends(user.get_user_id(), current_user.get_user_id());
            if (isFreind)
            {
                button3.Visible = true;
                button1.Visible = false;
            }
            else
            {
                
                button3.Visible = false;
                button1.Visible = true;
               
            }
                label9.Text = user.get_fullname();
            label8.Text = user.get_username();


            List<(int,int)> list = UserDL.LoadAllFriends();
            int freind_id = 0;

            foreach (var friend in list)
            {
                if (user.get_user_id() == friend.Item1)
                {
                    freind_id = friend.Item2;
                }
                else if (user.get_user_id() == friend.Item2)
                {
                    freind_id = friend.Item1;
                }
                if (freind_id > 0)
                    user.friends.Add(freind_id);
            }
        }

        private void OthersProfile_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        

        // remove freind
        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show($"Are you sure you want to remove {user.get_fullname()}?", "Confirm Removal", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                if (UserDL.RemoveFriendship(current_user.get_user_id(), user.get_user_id()))
                {
                    current_user.friends.Remove(user.get_user_id());
                    if (fr != null)  fr.LoadUsersAndFriends();
                }
            }
        }

        // add friend
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show($"Do you really want to add {user.get_fullname()} as a friend?", "Confirm Removal", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes && UserDL.MakeFriends(current_user.get_user_id(), user.get_user_id()))
                {
                    current_user.add_new_freind(user.get_user_id());
                    if (xp != null)  xp.LoadUsersAndFriends();
                    MessageBox.Show($"New Friend Added @{user.get_fullname()}!", "SUCCESS");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error : {ex}", "Error");
                return;
            }
        }
    }
}
