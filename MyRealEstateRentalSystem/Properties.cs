using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace MyRealEstateRentalSystem
{
    class Property
    {
        static string myConn = Properties.Settings.Default.DB_Project;

        public int PropertyID { get; set; }
        public string Type { get; set; }
        public string Address { get; set; }
        public string Description { get; set; }
        public decimal MonthlyRent { get; set; }
        public string Status { get; set; }
        public int OwnerID { get; set; }
        
        private const string SelectQuery = "SELECT * FROM Properties";
        private const string InsertQuery = "INSERT INTO Properties (OwnerID,Type, Address, Description,MonthlyRent, Status) VALUES ( @OwnerID,@Type, @Address, @Description, @TotalRent, @Status)";
        private const string UpdateQuery = "UPDATE Properties SET OwnerID=@OwnerID ,Type=@Type, Address=@Address, Description=@Description, MonthlyRent=@MonthlyRent, Status=@Status WHERE PropertyID=@PropertyID";
        private const string DeleteQuery = "DELETE FROM Properties WHERE PropertyID=@PropertyID";

        public static void UpdateStatus(int propertyID, string status)
        {
            using (SqlConnection con = new SqlConnection(myConn))
            {
                string query = "UPDATE Properties SET Status = @Status WHERE PropertyID = @PropertyID";
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@PropertyID", propertyID);
                  
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static DataTable GetProperties()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(SelectQuery, con))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(com))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public bool InsertProperty(Property property)
        {
            int rows;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(InsertQuery, con))
                {
                    com.Parameters.AddWithValue("@OwnerID", property.OwnerID);
                    com.Parameters.AddWithValue("@Type", property.Type);
                    com.Parameters.AddWithValue("@Address", property.Address);
                    com.Parameters.AddWithValue("@Description", property.Description);
                    com.Parameters.AddWithValue("@MonthlyRent", property.MonthlyRent);
                    com.Parameters.AddWithValue("@Status", property.Status);
                  
                    rows = com.ExecuteNonQuery();
                }
            }
            return rows > 0;
        }

        public bool UpdateProperty(Property property)
        {
            int rows;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(UpdateQuery, con))
                {
                    com.Parameters.AddWithValue("@PropertyID", property.PropertyID);
                    com.Parameters.AddWithValue("@OwnerID", property.OwnerID);
                   
                    com.Parameters.AddWithValue("@Type", property.Type);
                    com.Parameters.AddWithValue("@Address", property.Address);
                    com.Parameters.AddWithValue("@Description", property.Description);
                    com.Parameters.AddWithValue("@MonthlyRent", property.MonthlyRent);
                    com.Parameters.AddWithValue("@Status", property.Status);
                   
                    rows = com.ExecuteNonQuery();
                }
            }
            return rows > 0;
        }

        public bool DeleteProperty(Property property)
        {
            int rows;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(DeleteQuery, con))
                {
                    com.Parameters.AddWithValue("@PropertyID", property.PropertyID);
                    rows = com.ExecuteNonQuery();
                }
            }
            return rows > 0;
        }
    }
}