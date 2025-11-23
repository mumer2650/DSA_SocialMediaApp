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

namespace WindowsFormsApp
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
            LoadTestData();

        }

        void LoadTestData()
        {
            User user = new User("Ali","ali123","h");
            App app = new App(user);
            flowLayoutPanel.Controls.Clear();

            Post dummyPost1 = new Post(10000,"Test1","Hellow world1");
            Post dummyPost2 = new Post(10000, "Test2", "Hellow world2");
            Post dummyPost3 = new Post(10000, "Test3", "Hellow world3");
            Post dummyPost4 = new Post(10000, "Test4", "Hellow world4");
            Post dummyPost5 = new Post(10000, "Test5", "Hellow worl5");

            app.all_posts.Add(dummyPost1);
            app.all_posts.Add(dummyPost2);
            app.all_posts.Add(dummyPost3);
            app.all_posts.Add(dummyPost4);
            app.all_posts.Add(dummyPost5);

            foreach (Post p in app.all_posts)
            {
                // 1. Create your custom Panel instance
                PostCardPanel card = new PostCardPanel(p, user.get_user_id());

                // 2. Adjust width to fit the flow panel
                card.Width = flowLayoutPanel.ClientSize.Width - 10;
                flowLayoutPanel.Controls.Add(card);
            }

        }



        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void panel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
