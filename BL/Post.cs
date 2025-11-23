using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using WindowsFormsApp.DL;

namespace WindowsFormsApp.BL
{
    public class Post
    {
        public static int nextId = 10000;

        private int post_id;
        private string post_title;
        private string post_content;
        private int author_id;
        private DateTime timestamp;

        public List<(int Id, string Comment)> all_comments;
        public List<int> liked_by;
        public List<int> unliked_by;
        public bool is_deleted;



        public Post(int author_id,string post_title, string post_content)
        {
            this.post_id = nextId;
            this.post_title = post_title;
            this.author_id = author_id;
            this.post_content = post_content;
            this.is_deleted = false;

            nextId++;

            this.liked_by = new List<int>();
            this.unliked_by = new List<int>();
            this.all_comments = new List<(int Id, string Comment)>();
        }

        public Post(int post_id,int author_id, string post_title, string post_content,bool is_deleted,DateTime timestamp)
        {
            this.post_id = post_id;
            this.post_title = post_title;
            this.author_id = author_id;
            this.post_content = post_content;
            this.is_deleted = is_deleted;
            this.timestamp = timestamp;

            nextId++;

            this.liked_by = new List<int>();
            this.unliked_by = new List<int>();
            this.all_comments = new List<(int Id, string Comment)>();
        }

        public int get_post_id()
        {
            return post_id;
        }

        public void set_content(string new_content)
        {
            this.post_content = new_content;
        }

        public string get_content()
        {
            return this.post_content;
        }

        public string get_DateTime()
        {
            return timestamp.ToString();
        }
        public void set_title(string new_title)
        {
            this.post_title = new_title;
        }

        public string get_title()
        {
            return this.post_title;
        }

        public void add_comment_to_post(int author_id,string comment)
        {
            (int Id, string Comment) newComment = (author_id, comment);
            all_comments.Add(newComment);

        }

        public void like_post(int author_id)
        {
            this.liked_by.Add(author_id);
            PostDL.AddActionInDB(this.post_id, author_id, "LIKE");
        }

        public void remove_like(int author_id)
        {
            this.liked_by.Remove(author_id);
            PostDL.RemoveActionInDB(this.post_id, author_id, "LIKE");
        }

        public int get_liked_count() { return this.liked_by.Count; }

        public int get_unliked_count() { return this.unliked_by.Count; }

        public int get_comment_count() { return this.all_comments.Count; }
        public void delete_post()
        {
            this.is_deleted = true;
        }

        public int get_author_id()
        {
            return this.author_id;
        }


    }
}
