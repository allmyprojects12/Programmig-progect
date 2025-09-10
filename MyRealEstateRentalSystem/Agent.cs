using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace MyRealEstateRentalSystem
{
    class Agent
    {
        static string myConn = Properties.Settings.Default.DB_Project;

        public string AgentID { get; set; }
        public string AgentName { get; set; }
        public string AgentPhone { get; set; }

        private const string SelectQuery = "SELECT * FROM Agents";
        private const string InsertQuery = "INSERT INTO Agents (AgentName, AgentPhone) VALUES (@AgentName, @AgentPhone)";
        private const string UpdateQuery = "UPDATE Agents SET AgentName=@AgentName, AgentPhone=@AgentPhone WHERE AgentID=@AgentID";
        private const string DeleteQuery = "DELETE FROM Agents WHERE AgentID=@AgentID";
        public static DataTable GetAgents()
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

        public bool InsertAgent(Agent agent)
        {
            int rows;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(InsertQuery, con))
                {
                    com.Parameters.AddWithValue("@AgentName", agent.AgentName);
                    com.Parameters.AddWithValue("@AgentPhone", agent.AgentPhone);
                    rows = com.ExecuteNonQuery();
                }
            }
            return rows > 0;
        }
        public bool UpdateAgent(Agent agent)
        {
            int rows;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(UpdateQuery, con))
                {
                    com.Parameters.AddWithValue("@AgentID", agent.AgentID);
                    com.Parameters.AddWithValue("@AgentName", agent.AgentName);
                    com.Parameters.AddWithValue("@AgentPhone", agent.AgentPhone);
                    rows = com.ExecuteNonQuery();
                }
            }
            return rows > 0;
        }

        public bool DeleteAgent(Agent agent)
        {
            int rows;
            using (SqlConnection con = new SqlConnection(myConn))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand(DeleteQuery, con))
                {
                    com.Parameters.AddWithValue("@AgentID", agent.AgentID);
                    rows = com.ExecuteNonQuery();
                }
            }
            return rows > 0;
        }

    }
}
