using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DBFinalProject.Utility;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using WindowsFormsApp.BL;
using System.Collections;
using System.Data.SqlClient;
using WindowsFormsApp.Utility;

namespace WindowsFormsApp.DL
{
    public class UserDL
    {
        public UserDL() { }
        public static bool AddUserInDB(User user)
        {
            string query = $"INSERT INTO Users (user_id,username, full_name, password_hash) " +
                   $"VALUES ({user.get_user_id()},'{user.get_username()}', '{user.get_fullname()}', '{user.get_password()}');";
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

        public static bool EditUser(int UserId, string newFullName, string newUsername)
        {
            string query = "UPDATE Users " +
                           "SET full_name = @FullName, username = @Username " +
                           "WHERE user_id = @UserID;";

            try
            {
                using (var connection = DatabaseHelper.Instance.getConnection())
                {
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FullName", newFullName);
                        command.Parameters.AddWithValue("@Username", newUsername);
                        command.Parameters.AddWithValue("@UserID", UserId);

                        int rowsAffected = command.ExecuteNonQuery();

                        return rowsAffected > 0;
                    }
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062) // MySQL error code for Duplicate Entry
                {
                    MessageBox.Show("Error: That username is already taken.", "Update Failed");
                }
                else
                {
                    MessageBox.Show($"Database Error: {ex.Message}", "Update Failed");
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating user: {ex.Message}", "System Error");
                return false;
            }
        }

        public static bool EditUser(int UserId, string newFullName, string newUsername,string newPassword)
        {
            string query = "UPDATE Users " +
                           "SET full_name = @FullName, username = @Username , password_hash = @newPassword " +
                           "WHERE user_id = @UserID;";

            try
            {
                using (var connection = DatabaseHelper.Instance.getConnection())
                {
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FullName", newFullName);
                        command.Parameters.AddWithValue("@Username", newUsername);
                        command.Parameters.AddWithValue("@newPassword", newPassword);
                        command.Parameters.AddWithValue("@UserID", UserId);

                        int rowsAffected = command.ExecuteNonQuery();

                        return rowsAffected > 0;
                    }
                }
            }
            catch (MySqlException ex)
            { 
                if (ex.Number == 1062) 
                {
                    MessageBox.Show("Error: That username is already taken.", "Update Failed");
                    return false;
                }
                else
                {
                    MessageBox.Show($"Database Error: {ex.Message}", "Update Failed");
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating user: {ex.Message}", "System Error");
                return false;
            }
        }

        public static bool MakeFriends(int user_id,int friend_id)
        {
            string query = $"INSERT INTO friendships (user_id_1,user_id_2) " +
                   $"VALUES ({user_id},{friend_id});";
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

        public static bool RemoveFriendship(int user1, int user2)
        {
            string query = $@"
                                DELETE FROM friendships 
                                WHERE (user_id_1 = {user1} AND user_id_2 = {user2}) 
                                   OR (user_id_1 = {user2} AND user_id_2 = {user1});";

            try
            {
               
                int rowsAffected = DatabaseHelper.Instance.Update(query);
                return rowsAffected == 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error removing friendship: " + ex.Message, "Database Error");
                return false;
            }
        }

        public static User getUserById(int id)
        {
            User user = null;

            string query = $"SELECT username, full_name, password_hash FROM Users WHERE user_id = {id}";

            try
            {
                DatabaseHelper helper = DatabaseHelper.Instance;

                using (MySqlConnection connection = helper.getConnection())
                {
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string username = reader.GetString("username");
                                string fullName = reader.GetString("full_name");
                                string passwordHash = reader.GetString("password_hash");

                                user = new User
                                (
                                    id,
                                    username,
                                    fullName
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error loading user {id}: {ex.Message}", "Data Load Error");
                return null;
            }

            return user;
        }

        public static List<User> LoadAllUsers()
        {
            List<User> usersList = new List<User>();

            string query = "SELECT user_id, username, full_name, password_hash FROM Users;";

            try
            {
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    while (reader.Read())
                    {
                        int id = reader.GetInt32("user_id");
                        string username = reader.GetString("username");
                        string fullName = reader.GetString("full_name");
                        string hashedPassword = reader.GetString("password_hash");

                        User newUser = new User(id, fullName, username, hashedPassword);
                        usersList.Add(newUser);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Database Load Error");
            }

            return usersList;
        }

        public static bool areFriends(int user1,int user2)
        {
            string query = $"SELECT 1 from friendships WHERE (user_id_1 = {user1} and user_id_2 = {user2}) OR  (user_id_1 = {user2} and user_id_2 = {user1}) ";
            try
            {
                DatabaseHelper helper = DatabaseHelper.Instance;

                using (var connection = helper.getConnection())
                {
                    using (var command = new MySqlCommand(query, connection))
                    {
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            int count = Convert.ToInt32(result);
                            return count > 0;
                        }
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error");
                return false;
            }
        }

        public static List<(int, int)> LoadAllFriends()
        {
            List<(int, int)> allFriendships = new List<(int, int)>();

            string query = "SELECT user_id_1, user_id_2 FROM friendships";

            try
            {
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    while (reader.Read())
                    {
                        int user1 = reader.GetInt32(0);
                        int user2 = reader.GetInt32(1);
                        allFriendships.Add((user1, user2));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex}");
                return new List<(int, int)>();
            }

            return allFriendships;
        }

        public static LinkList<(int, int)> LoadAllFriendsList()
        {
            LinkList<(int, int)> allFriendships = new LinkList<(int, int)>();

            string query = "SELECT user_id_1, user_id_2 FROM friendships";

            try
            {
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    while (reader.Read())
                    {
                        int user1 = reader.GetInt32(0);
                        int user2 = reader.GetInt32(1);
                        allFriendships.AddLast((user1, user2));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex}");
                return new LinkList<(int, int)>();
            }
            return allFriendships;
        }


        public static string getFullnameById(int id)
        {
            string fullName = "";
            string query = $"SELECT full_name FROM Users WHERE user_id = {id};";
            try
            {
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    while (reader.Read())
                    {
                        fullName = reader.GetString("full_name");   
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Database Load Error");
                return "";
            }
            return fullName;
        }

        public static string getUsernameById(int id)
        {
            string fullName = "";
            string query = $"SELECT username FROM Users WHERE user_id = {id};";
            try
            {
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    while (reader.Read())
                    {
                        fullName = reader.GetString("username");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Database Load Error");
                return "";
            }
            return fullName;
        }

        public static bool isDuplicateUsername(string username)
        {
            string query = $"SELECT 1 from Users WHERE username = '{username}'";
            try
            {
                int rowsAffected = DatabaseHelper.Instance.Update(query);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error");
                return false;
            }
        }
    }
}
