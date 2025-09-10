using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyRealEstateRentalSystem
{
    public partial class Contracts_Reports_Form : Form
    {
        static string myConn = Properties.Settings.Default.DB_Project;
        public Contracts_Reports_Form()
        {
            InitializeComponent();
            LoadContractReportTypes();
            LoadTenantAutoComplete();

            // العناصر المخفية افتراضياً
            dateFrom.Visible = false;
            dateTo.Visible = false;
            lblFrom.Visible = false;
            lblTo.Visible = false;
            txtTenantName.Visible = false;
            lblTenantName.Visible = false;
        }
        private void LoadContractReportTypes()
        {
            comboContractReports.Items.Clear();
            comboContractReports.Items.Add("All Contracts & Tenants");
            comboContractReports.Items.Add("Active Contracts ");
            comboContractReports.Items.Add("Ended Contracts");
            comboContractReports.Items.Add("Contracts Between Dates");
            comboContractReports.Items.Add("Contracts by Tenant");
            comboContractReports.SelectedIndex = 0;
           
        }

        private void Contracts_Reports_Form_Load(object sender, EventArgs e)
        {

        }

        private void ComboContractReports_SelectedIndexChanged(object sender, EventArgs e)
        {
            dateFrom.Visible = (comboContractReports.SelectedIndex == 3);
            dateTo.Visible = (comboContractReports.SelectedIndex == 3);
            lblFrom.Visible = (comboContractReports.SelectedIndex == 3);
            lblTo.Visible = (comboContractReports.SelectedIndex == 3);
            txtTenantName.Visible = (comboContractReports.SelectedIndex == 4);
            lblTenantName.Visible = (comboContractReports.SelectedIndex == 4);
        }

        private void BtnShowReport_Click(object sender, EventArgs e)
        {
             string query = @"
                SELECT
                    c.ContractID,
                    t.FullName AS TenantName,
                    o.FullName AS OwnerName,
                    p.Type AS PropertyType,
                    p.Address AS PropertyAddress,
                    a.AgentName,
                    c.StartDate,
                    c.EndDate,
                    c.TotalRent
                FROM Contracts c
                INNER JOIN Properties p ON c.PropertyID = p.PropertyID
                INNER JOIN Owners o ON p.OwnerID = o.OwnerID
                INNER JOIN Tenants t ON c.TenantID = t.TenantID
                LEFT JOIN Agents a ON c.AgentID = a.AgentID
            ";

            SqlCommand cmd = new SqlCommand();

            switch (comboContractReports.SelectedIndex)
            {
                case 0:
                    break;
                case 1:
                    query += " WHERE c.EndDate >= GETDATE()";
                    break;
                case 2:
                    query += " WHERE c.EndDate < GETDATE()";
                    break;
                case 3:
                    query += " WHERE c.StartDate >= @FromDate AND c.EndDate <= @ToDate";
                    cmd.Parameters.AddWithValue("@FromDate", dateFrom.Value.Date);
                    cmd.Parameters.AddWithValue("@ToDate", dateTo.Value.Date);
                    break;
                case 4:
                    query += " WHERE t.FullName LIKE '%' + @TenantName + '%'";
                    cmd.Parameters.AddWithValue("@TenantName", txtTenantName.Text.Trim());
                    break;
            }

            LoadContractData(query, cmd);
        }
        private void LoadContractData(string query, SqlCommand cmd)
        {
            using (SqlConnection con = new SqlConnection(myConn))
            {
                cmd.Connection = con;
                cmd.CommandText = query;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvContracts.DataSource = dt;
                foreach (DataGridViewColumn col in dgvContracts.Columns)
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
        }

        private void LoadTenantAutoComplete()
        {
            using (SqlConnection con = new SqlConnection(myConn))
            {
                string query = @"
                    SELECT DISTINCT t.FullName
                    FROM Tenants t
                    INNER JOIN Contracts c ON t.TenantID = c.TenantID";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection tenantNames = new AutoCompleteStringCollection();

                while (reader.Read())
                    tenantNames.Add(reader["FullName"].ToString());

                txtTenantName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtTenantName.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtTenantName.AutoCompleteCustomSource = tenantNames;
            }
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            string reportTitle = comboContractReports.SelectedItem.ToString();
            PrintDataGridView(dgvContracts, reportTitle);
        }
        private void PrintDataGridView(DataGridView dgv, string reportTitle)
        {
            int height = dgv.Height;
            dgv.Height = dgv.RowCount * dgv.RowTemplate.Height + dgv.ColumnHeadersHeight;
 
            this.bmp = new Bitmap(dgv.Width, dgv.Height);
            dgv.DrawToBitmap(this.bmp, new Rectangle(0, 0, dgv.Width, dgv.Height));

            dgv.Height = height;

            printDocument.DefaultPageSettings.Landscape = true;
            printPreviewDialog.Document = printDocument;
            printPreviewDialog.ShowDialog();
        }


        private void Label2_Click(object sender, EventArgs e)
        {

        }
        private Bitmap bmp;

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            string reportTitle = comboContractReports.SelectedItem.ToString();
            Font titleFont = new Font("Arial", 16, FontStyle.Bold);
            SizeF titleSize = g.MeasureString(reportTitle, titleFont);
            float x = (e.PageBounds.Width - titleSize.Width) / 2;
            float y = 20;

            g.DrawString(reportTitle, titleFont, Brushes.Black, x, y);


            g.DrawImage(this.bmp, 60, y + titleSize.Height + 20);
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            Main_Form main_Form = new Main_Form();
            main_Form.Show();
            this.Hide();
        }
    }
}
