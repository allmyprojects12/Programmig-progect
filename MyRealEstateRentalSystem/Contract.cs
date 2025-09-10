using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;


namespace MyRealEstateRentalSystem
{
    class Contract
    {
        static string myConn = Properties.Settings.Default.DB_Project;

        public int ContractID { get; set; }
        public int PropertyID { get; set; }
        public int TenantID { get; set; }
        public int AgentID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalRent { get; set; }
        public int OwnerID { get; set; }
   

        private const string SelectQuery = "SELECT * FROM Contracts";
        private const string InsertQuery = "INSERT INTO Contracts (PropertyID, TenantID, AgentID, StartDate, EndDate, TotalRent, OwnerID ) VALUES (@PropertyID, @TenantID, @AgentID, @StartDate, @EndDate, @TotalRent, @OwnerID)";
        private const string UpdateQuery = "UPDATE Contracts SET PropertyID=@PropertyID, TenantID=@TenantID, AgentID=@AgentID, StartDate=@StartDate, EndDate=@EndDate, TotalRent=@TotalRent, OwnerID=@OwnerID  WHERE ContractID=@ContractID";
        private const string DeleteQuery = "DELETE FROM Contracts WHERE ContractID=@ContractID";

        public static DataTable GetContracts()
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
        public   bool InsertContract(Contract contract)
        {
            int rows;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(InsertQuery, con))
                {
                    com.Parameters.AddWithValue("@PropertyID", contract.PropertyID);
                    com.Parameters.AddWithValue("@TenantID", contract.TenantID);
                    com.Parameters.AddWithValue("@AgentID", contract.AgentID);
                    com.Parameters.AddWithValue("@StartDate", contract.StartDate);
                    com.Parameters.AddWithValue("@EndDate", contract.EndDate);
                    com.Parameters.AddWithValue("@TotalRent", contract.TotalRent);
                    com.Parameters.AddWithValue("@OwnerID", contract.OwnerID);
                   
                    rows = com.ExecuteNonQuery();
                }
                if (rows > 0)
                {
                    Property.UpdateStatus(contract.PropertyID, "Rented");
                }
            }
           
            return rows > 0;
        }

        public bool UpdateContract(Contract contract)
        {
            int rows;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();

                using (SqlCommand com = new SqlCommand(UpdateQuery, con))
                {
                    com.Parameters.AddWithValue("@ContractID", contract.ContractID);
                    com.Parameters.AddWithValue("@PropertyID", contract.PropertyID);
                    com.Parameters.AddWithValue("@TenantID", contract.TenantID);
                    com.Parameters.AddWithValue("@AgentID", contract.AgentID);
                    com.Parameters.AddWithValue("@StartDate", contract.StartDate);
                    com.Parameters.AddWithValue("@EndDate", contract.EndDate);
                    com.Parameters.AddWithValue("@TotalRent", contract.TotalRent);
                    com.Parameters.AddWithValue("@OwnerID", contract.OwnerID);
                     
                    rows = com.ExecuteNonQuery();
                }

            }
            return rows > 0;
        }

        public   bool DeleteContract(Contract contract)
        {
            int rows;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(DeleteQuery, con))
                {
                    com.Parameters.AddWithValue("@ContractID", contract.ContractID);
                    rows = com.ExecuteNonQuery();
                }

            }
            if (rows > 0)
            {
                Property.UpdateStatus(contract.PropertyID, "Available");
            }

            return rows > 0;
        }



    }

}
    

