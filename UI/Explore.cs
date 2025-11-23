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
    public partial class Explore : Navbar
    {
        App app;

        public Explore() : base() { }
        public Explore(App app)  : base(app)
        {
            this.app = app;
            InitializeComponent();
            LoadUsersAndFriends();
        }

        public void LoadUsersAndFriends()
        {
            explorePanel.Controls.Clear();
            foreach (User u in app.all_users)
            {
                if (!UserDL.areFriends(app.current_user.get_user_id(),u.get_user_id()) && app.current_user != u)
                {
                    ExplorePanelCard card = new ExplorePanelCard(app,u,this);

                    card.Width = explorePanel.ClientSize.Width - 10;

                    explorePanel.Controls.Add(card);
                }
            }
        }
    }
}
