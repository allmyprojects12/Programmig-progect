using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace MyRealEstateRentalSystem
{
    class Tenant
    {
        static string myConn = Properties.Settings.Default.DB_Project;

        public string TenantID { get; set; }
        public string FullName { get; set; }
        public string Personal_IDNumber { get; set; }
        public string Phone { get; set; }

        private const string SelectQuery = "SELECT * FROM Tenants";
        private const string InsertQuery = "INSERT INTO Tenants (FullName, Personal_IDNumber, Phone) VALUES (@FullName, @Personal_IDNumber, @Phone)";
        private const string UpdateQuery = "UPDATE Tenants SET FullName=@FullName, Personal_IDNumber=@Personal_IDNumber, Phone=@Phone WHERE TenantID=@TenantID";
        private const string DeleteQuery = "DELETE FROM Tenants WHERE TenantID=@TenantID";

        public static DataTable GetTenants()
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

        public bool InsertTenant(Tenant tenant)
        {
            int rows;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(InsertQuery, con))
                {
                    com.Parameters.AddWithValue("@FullName", tenant.FullName);
                    com.Parameters.AddWithValue("@Personal_IDNumber", tenant.Personal_IDNumber);
                    com.Parameters.AddWithValue("@Phone", tenant.Phone);
                    rows = com.ExecuteNonQuery();
                }
            }
            return rows > 0;
        }

        public bool UpdateTenant(Tenant tenant)
        {
            int rows;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(UpdateQuery, con))
                {
                    com.Parameters.AddWithValue("@TenantID", tenant.TenantID);
                    com.Parameters.AddWithValue("@FullName", tenant.FullName);
                    com.Parameters.AddWithValue("@Personal_IDNumber", tenant.Personal_IDNumber);
                    com.Parameters.AddWithValue("@Phone", tenant.Phone);
                    rows = com.ExecuteNonQuery();
                }
            }
            return rows > 0;
        }

        public bool DeleteTenant(Tenant tenant)
        {
            int rows;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(DeleteQuery, con))
                {
                    com.Parameters.AddWithValue("@TenantID", tenant.TenantID);
                    rows = com.ExecuteNonQuery();
                }
            }
            return rows > 0;
        }
    }

}

