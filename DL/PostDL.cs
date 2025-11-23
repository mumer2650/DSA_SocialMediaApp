using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DBFinalProject.Utility;
using System.Windows.Forms;
using WindowsFormsApp.BL;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using MySql.Data.MySqlClient;

namespace WindowsFormsApp.DL
{
    public class PostDL
    {
        public static bool addPostInDB(Post post)
        {
            string query = $"INSERT INTO posts (post_id,author_id, title, content) " +
                   $"VALUES ({post.get_post_id()},'{post.get_author_id()}', '{post.get_title()}', '{post.get_content()}');";
            try
            {
                DatabaseHelper.Instance.Update(query);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inserting user: " + ex.Message, "Database Error");
                return false;
            }
        }

        public static bool EditPost(int postId, string newTitle, string newContent)
        {
            string query = $"UPDATE posts " +
                           $"SET title = '{newTitle}', content = '{newContent}' " +
                           $"WHERE post_id = {postId};";

            try
            {
                int rowsAffected = DatabaseHelper.Instance.Update(query);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating post: " + ex.Message, "Database Error");
                return false;
            }
        }



        public static bool DeletePost(int postId)
        {
            string query = $"UPDATE posts " +
                           $"SET is_deleted = 1 " +
                           $"WHERE post_id = {postId};";

            try
            {
                int rowsAffected = DatabaseHelper.Instance.Update(query);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting post: " + ex.Message, "Database Error");
                return false;
            }
        }

        public static bool RecoverPost(int postId)
        {
            string query = $"UPDATE posts " +
                           $"SET is_deleted = 0 " +
                           $"WHERE post_id = {postId};";

            try
            {
                int rowsAffected = DatabaseHelper.Instance.Update(query);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error recovering post: " + ex.Message, "Database Error");
                return false;
            }
        }

        public static List<Post> LoadAllPosts()
        {
            List<Post> postList = new List<Post>();

            string query = "SELECT post_id, author_id, title, content, is_deleted, timestamp FROM posts;";

            try
            {
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    while (reader.Read())
                    {
                        int id = reader.GetInt32("post_id");
                        int authorId = reader.GetInt32("author_id");
                        string title = reader.GetString("title");
                        string content = reader.GetString("content");
                        bool isDeleted = reader.GetBoolean("is_deleted");
                        DateTime timestamp = reader.GetDateTime("timestamp");

                        Post new_post = new Post(id, authorId, title, content, isDeleted, timestamp);
                        postList.Add(new_post);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Database Load Error");
            }

            return postList;
        }

        public static List<Post> LoadMyPosts(int author_id)
        {
            List<Post> postList = new List<Post>();

            string query = $"SELECT post_id, author_id, title, content, is_deleted, timestamp FROM posts WHERE author_id = {author_id};";

            try
            {
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    while (reader.Read())
                    {
                        int id = reader.GetInt32("post_id");
                        int authorId = reader.GetInt32("author_id");
                        string title = reader.GetString("title");
                        string content = reader.GetString("content");
                        bool isDeleted = reader.GetBoolean("is_deleted");
                        DateTime timestamp = reader.GetDateTime("timestamp");

                        Post new_post = new Post(id, authorId, title, content, isDeleted, timestamp);
                        postList.Add(new_post);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Database Load Error");
            }

            return postList;
        }

        public static void AddActionInDB(int post_id, int author_id, string action)
        {
            string query = $"INSERT INTO Interactions (post_id,user_id, action_type) " +
                   $"VALUES ({post_id},{author_id}, '{action}');";
            try
            {
                DatabaseHelper.Instance.Update(query);
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message, "Database Error");
            }

        }

        public static void RemoveActionInDB(int post_id, int author_id, string action)
        {
            string query = $"DELETE FROM Interactions Where post_id = {post_id} AND user_id = {author_id}  AND  action_type = '{action}'";
            try
            {
                DatabaseHelper.Instance.Update(query);
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message, "Database Error");
            }

        }

        public static List<int> GetUserIDsWithAction(int postID, string action)
        {
            List<int> userIDs = new List<int>();

            string query = "SELECT user_id FROM Interactions " +
                           "WHERE post_id = @PostID AND action_type = @Action;";

            try
            {
                using (var connection = DatabaseHelper.Instance.getConnection())
                {
                    using (var command = new MySql.Data.MySqlClient.MySqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue("@PostID", postID);
                        command.Parameters.AddWithValue("@Action", action);


                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                userIDs.Add(reader.GetInt32("user_id"));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving user IDs: {ex.Message}", "Database Error");
            }

            return userIDs;
        }


        public static bool isActionAlreadyDone(int postID, int userID, string action)
        {
            string query = "SELECT 1 FROM Interactions " +
                           "WHERE post_id = @PostID AND user_id = @UserID AND action_type = @Action;";

            try
            {
                using (var connection = DatabaseHelper.Instance.getConnection())
                {
                    using (var command = new MySqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue("@PostID", postID);
                        command.Parameters.AddWithValue("@UserID", userID);
                        command.Parameters.AddWithValue("@Action", action);


                        object result = command.ExecuteScalar();
                        return result != null;
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Database Error: " + e.Message, "Error");
                return false;
            }
        }

        public static void AddCommentToPost(int post_id, int author_id, string content)
        {
            string query = $"INSERT INTO comments (post_id,author_id, content) " +
                   $"VALUES ({post_id},{author_id}, '{content}');";
            try
            {
                DatabaseHelper.Instance.Update(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error posting a comment: " + ex.Message, "Database Error");
            }
        }

        public static List<(int Id, string Comment)> LoadAllComments(Post post)
        {

            var commentsData = new List<(int Id, string Comment)>();

            string query = $"SELECT author_id, content FROM Comments WHERE post_id = {post.get_post_id()};";

            try
            {
              
                using (var connection = DatabaseHelper.Instance.getConnection())
                {
                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int postId = reader.GetInt32("author_id");
                                string content = reader.GetString("content");

                                commentsData.Add((postId, content));
                            }
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Error loading comments from DB: {ex.Message}", "Database Error");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "System Error");
            }

            return commentsData;
        }


    }
}
