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
    public partial class Friends : Navbar
    {
        App app;

        public Friends() : base() { }
        public Friends(App app_context) : base(app_context)
        {
            this.app = app_context;
            InitializeComponent();
            
            LoadUsersAndFriends();
            
        }

        public void LoadFriends()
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
                if (freind_id >0)
                    app.current_user.friends.Add(freind_id);
            }
        }

        public void LoadUsersAndFriends()
        {
            freindPanel.Controls.Clear();
            LoadFriends();

            foreach (int friend in app.current_user.friends)
            {
                FreindPanelCard card = new FreindPanelCard(friend,this,app,null);

                card.Width = freindPanel.ClientSize.Width - 10;

                freindPanel.Controls.Add(card);
            }
        }
    }
}
