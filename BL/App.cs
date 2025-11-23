using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp.BL
{
    public class App
    {
        public User current_user;
        public Queue<Post> main_feed;
        public List<Post> all_posts;
        public List<User> all_users;

        public App()
        {
            this.all_users = new List<User>();
            this.main_feed = new Queue<Post>();
            this.all_posts = new List<Post>();
        }

        public App(User current_user)
        {
            this.current_user = current_user;

            this.all_users = new List<User>();
            this.main_feed = new Queue<Post>();
            this.all_posts = new List<Post>();
        }

        public void setCurrentUser(User user)
        {
            this.current_user = user;
        }

        public void add_new_user(User new_user)
        {
            this.all_users.Add(new_user);
        }

        public bool userLogin(string username,string password)
        {
            foreach (User user in all_users)
            {
                if (user.get_username() == username && user.get_password() == password)
                {
                    return true;
                }
            }
            return false;
        }

        public User getCurrentUser(string username, string password)
        {
            foreach (User user in all_users)
            {
                if (user.get_username() == username && user.get_password() == password)
                {
                    return user;
                }
            }
            return null;
        }

        public User getCurrentUser()
        {
            if (current_user == null)
            return null;
            return current_user;
        }

        public int getCurrentUserId()
        {
            if (current_user == null) return -1;
            return this.current_user.get_user_id();
        }

        public void setCurrentUserToNull()
        {
            this.current_user = null;
        }

        public List<Post> SearchPosts(string keyword)
        {
            List<Post> searchResults = new List<Post>();


            foreach (Post p in this.all_posts)
            {
                if (p.get_title().Contains(keyword))
                {
                    searchResults.Add(p);
                }
            }
            return searchResults;
        }



        public List<Post> SortPostsByLikes()
        {
            List<Post> sortedList = new List<Post>(this.all_posts);

            if (sortedList.Count <= 1)
            {
                return sortedList;
            }
            return MergeSort(sortedList);
        }

        private List<Post> MergeSort(List<Post> unsortedList)
        {
            if (unsortedList.Count <= 1)
            {
                return unsortedList;
            }

            int middle = unsortedList.Count / 2;
            List<Post> left = unsortedList.GetRange(0, middle);
            List<Post> right = unsortedList.GetRange(middle, unsortedList.Count - middle);

            left = MergeSort(left);
            right = MergeSort(right);

            return Merge(left, right);
        }

        private List<Post> Merge(List<Post> left, List<Post> right)
        {
            List<Post> result = new List<Post>();

            while (left.Count > 0 && right.Count > 0)
            {
               
                if (left[0].get_liked_count() >= right[0].get_liked_count())
                {
                    result.Add(left[0]);
                    left.RemoveAt(0);
                }
                else
                {
                    result.Add(right[0]);
                    right.RemoveAt(0);
                }
            }
            while (left.Count > 0)
            {
                result.Add(left[0]);
                left.RemoveAt(0);
            }

            while (right.Count > 0)
            {
                result.Add(right[0]);
                right.RemoveAt(0);
            }

            return result;
        }
    }
}
