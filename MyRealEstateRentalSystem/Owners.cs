using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;



namespace MyRealEstateRentalSystem
{
    public class Owner
    {
        public static string myConn = Properties.Settings.Default.DB_Project;

    public int OwnerID { get; set; }
    public string FullName { get; set; }
    public string Personal_IDNumber { get; set; }
    public string PhoneNumber { get; set; }

    private const string SelectQuery = "SELECT * FROM Owners";
    private const string InsertQuery = "INSERT INTO Owners (FullName, Personal_IDNumber, PhoneNumber) VALUES (@FullName, @Personal_IDNumber, @PhoneNumber)";
    private const string UpdateQuery = "UPDATE Owners SET FullName=@FullName, Personal_IDNumber=@Personal_IDNumber, PhoneNumber=@PhoneNumber WHERE OwnerID=@OwnerID";
    private const string DeleteQuery = "DELETE FROM Owners WHERE OwnerID=@OwnerID";

    public static DataTable GetOwners()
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

    public bool InsertOwner(Owner owner)
    {
        int rows;
        using (SqlConnection con = new SqlConnection(myConn))
        {
            con.Open();
            using (SqlCommand com = new SqlCommand(InsertQuery, con))
            {
                com.Parameters.AddWithValue("@FullName", owner.FullName);
                com.Parameters.AddWithValue("@Personal_IDNumber", owner.Personal_IDNumber);
                com.Parameters.AddWithValue("@PhoneNumber", owner.PhoneNumber);
                rows = com.ExecuteNonQuery();
            }
        }
        return rows > 0;
    }

    public bool UpdateOwner(Owner owner)
    {
        int rows;
        using (SqlConnection con = new SqlConnection(myConn))
        {
            con.Open();
            using (SqlCommand com = new SqlCommand(UpdateQuery, con))
            {
                com.Parameters.AddWithValue("@OwnerID", owner.OwnerID);
                com.Parameters.AddWithValue("@FullName", owner.FullName);
                com.Parameters.AddWithValue("@Personal_IDNumber", owner.Personal_IDNumber);
                com.Parameters.AddWithValue("@PhoneNumber", owner.PhoneNumber);
                rows = com.ExecuteNonQuery();
            }
        }
        return rows > 0;
    }

    public bool DeleteOwner(Owner owner)
    {
        int rows;
        using (SqlConnection con = new SqlConnection(myConn))
        {
            con.Open();
            using (SqlCommand com = new SqlCommand(DeleteQuery, con))
            {
                com.Parameters.AddWithValue("@OwnerID", owner.OwnerID);
                rows = com.ExecuteNonQuery();
            }
        }
        return rows > 0;
    }
}
} 