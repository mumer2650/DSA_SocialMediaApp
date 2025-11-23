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
    public partial class History : Navbar
    {
        private App app;

        public History () : base() { }
        public History(App app) : base(app)
        {
            InitializeComponent();
            this.app = app;
            History_Load();
        }

        private void History_Load()
        {
            HistPanel.Controls.Clear();

            if (app.current_user.recent_action == null || app.current_user.recent_action.Count == 0)
            {

                label1.Visible = true;
                return;
            }

            foreach (UserAction action in app.current_user.recent_action)
            {
                label1.Visible = false;
                HistoryPanel card = new HistoryPanel(action, app.current_user);

                card.Width = HistPanel.ClientSize.Width - 10;

                HistPanel.Controls.Add(card);
            }
        }

        private void History_Load(object sender, EventArgs e)
        {

        }
    }
}
