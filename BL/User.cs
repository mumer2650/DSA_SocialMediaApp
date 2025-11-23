using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp.UI;

namespace WindowsFormsApp.BL
{
    public struct UserAction
    {
        public string action_type;
        public Post action_on;

        public UserAction(Post action_on,string action_type) {  this.action_on = action_on; this.action_type = action_type;}
    }
    public class User
    {
        public static int nextId = 10000;

        private int user_id;
        private string full_name;
        private string username;
        private string hashed_password;

        public List<int> friends;
        public List<Post> my_posts;
        public Stack<UserAction> recent_action;
        public Stack<System.Windows.Forms.Form> recently_viewed;

        public User(string full_name,string username,string password) 
        { 
            this.user_id = nextId;
            this.full_name = full_name;
            this.username = username;
            this.hashed_password = password;

            User.nextId++;

            this.friends = new List<int>();
            this.my_posts = new List<Post>();
            this.recent_action = new Stack<UserAction>();
            this.recently_viewed = new Stack<System.Windows.Forms.Form>();
        }

        public User(int user_id,string full_name, string username, string password)
        {
            this.user_id = user_id;
            this.full_name = full_name;
            this.username = username;
            this.hashed_password = password;

            User.nextId++;

            this.friends = new List<int>();
            this.my_posts = new List<Post>();
            this.recent_action = new Stack<UserAction>();
            this.recently_viewed = new Stack<System.Windows.Forms.Form>();
        }

        public User(int user_id, string full_name, string username)
        {
            this.user_id = user_id;
            this.full_name = full_name;
            this.username = username;


            this.friends = new List<int>();
            this.my_posts = new List<Post>();
            this.recent_action = new Stack<UserAction>();
            this.recently_viewed = new Stack<System.Windows.Forms.Form>();
        }

        public void EditUser(string new_username,string new_fullname)
        {
            this.username = new_username;
            this.full_name = new_fullname;
        }

        public void EditUser(string new_username, string new_fullname,string password)
        {
            this.username = new_username;
            this.full_name = new_fullname;
            this.hashed_password = password;
        }

        public void add_new_freind(int new_freind)
        {
            friends.Add(new_freind);
        }

        public int get_user_id()
        {
            return user_id;
        }

        public string get_fullname()
        {
            return full_name;
        }

        public string get_password()
        {
            return hashed_password;
        }

        public string get_username()
        {
            return username;
        }

        public bool isValidPassword(string password)
        {
            return password == hashed_password;
        }

        public void SortFriendsList()
        {

        }

    }
}
