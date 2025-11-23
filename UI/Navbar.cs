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
    public partial class Navbar : Form
    {
        App app;

        public Navbar() { }
        public Navbar(App app) : this()
        {
            InitializeComponent();
            this.app = app;
        }

        private void button1_Click(object sender, EventArgs e)
        { 
            HomePage homePage = new HomePage(app);
            this.Hide();
            homePage.Show();
            app.current_user.recently_viewed.Push(this);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Create create = new Create(app);
            this.Hide();
            create.Show();
            app.current_user.recently_viewed.Push(this);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Profile profile = new Profile(app);
            this.Close();
            profile.Show();
            app.current_user.recently_viewed.Push(this);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Friends friends = new Friends(app);
            this.Hide();
            friends.Show();
            app.current_user.recently_viewed.Push(this);

        }

        private void button7_Click(object sender, EventArgs e)
        {
            Explore friends = new Explore(app);
            this.Hide();
            friends.Show();
            app.current_user.recently_viewed.Push(this);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            app.current_user = null;
            this.Hide();

            Login login = new Login(app);
            login.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            History history = new History(app);
            history.Show();
            this.Hide();
            app.current_user.recently_viewed.Push(this);
        }
    }
}
