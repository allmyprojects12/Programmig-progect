
using System;
using System.Data;
using System.Data.SqlClient;


namespace MyRealEstateRentalSystem
{
    class User
    {
        public static string myConn = Properties.Settings.Default.DB_Project;
        public string UserID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }

        private const string SelectQuery = "SELECT UserID, Username, Role FROM Users WHERE Username=@Username AND Password=@Password AND Role=@Role";
        private const string InsertQuery = "INSERT INTO Users (Username, Password, Role) VALUES (@Username, @Password, @Role)";
        private const string UpdateQuery = "UPDATE Users SET Username=@Username, Password=@Password, Role=@Role WHERE UserID=@UserID";
        private const string DeleteQuery = "DELETE FROM Users WHERE UserID=@UserID";

        public static DataTable GetUsers()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand("SELECT UserID, Username,Password, Role FROM Users", con))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(com))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public bool Login(User user)
        {
            // تحقق من أن الدور تم تحديده
         /*   if (string.IsNullOrEmpty(user.Role))
            {
                throw new ArgumentException("لم يتم اختيار الدور (Role) للمستخدم.");
            }
            */
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(SelectQuery, con))
                {
                    com.Parameters.AddWithValue("@Username", user.Username);
                    com.Parameters.AddWithValue("@Password", user.Password);
                    com.Parameters.AddWithValue("@Role", user.Role);

                    using (SqlDataReader reader = com.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            UserID = reader["UserID"].ToString();
                            Username = reader["Username"].ToString();
                            Role = reader["Role"].ToString();
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }
        }

        public bool InsertUser(User user)
        {
            int rows;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(InsertQuery, con))
                {
                    com.Parameters.AddWithValue("@Username", user.Username);
                    com.Parameters.AddWithValue("@Password", user.Password);
                    com.Parameters.AddWithValue("@Role", user.Role);
                    rows = com.ExecuteNonQuery();
                }
            }
            return rows > 0;
        }

        public bool UpdateUser(User user)
        {
            int rows;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(UpdateQuery, con))
                {
                    com.Parameters.AddWithValue("@UserID", user.UserID);
                    com.Parameters.AddWithValue("@Username", user.Username);
                    com.Parameters.AddWithValue("@Password", user.Password);
                    com.Parameters.AddWithValue("@Role", user.Role);
                    rows = com.ExecuteNonQuery();
                }
            }
            return rows > 0;
        }

        public bool DeleteUser(User user)
        {
            int rows;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(DeleteQuery, con))
                {
                    com.Parameters.AddWithValue("@UserID", user.UserID);
                    rows = com.ExecuteNonQuery();
                }
            }
            return rows > 0;
        }
    }
}
