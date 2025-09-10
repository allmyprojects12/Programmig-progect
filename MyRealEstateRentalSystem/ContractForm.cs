using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Data.SqlClient;
 
using System.Drawing.Printing;
using System.Windows.Forms;

namespace MyRealEstateRentalSystem
{
    public partial class ContactForm : Form
    {
     
        public ContactForm()
        {
            InitializeComponent();
            LoadTenants();
            LoadOwners();
            LoadAgents();
            LoadProperties();
            LoadContracts();

        }
        private void CheckExpiredContracts()
        {
            foreach (DataGridViewRow row in dgvContracts.Rows)
            {
                if (row.Cells["EndDate"].Value != null)
                {
                    DateTime endDate = Convert.ToDateTime(row.Cells["EndDate"].Value);

                    if (endDate <= DateTime.Today)
                    {
                        int contractId = Convert.ToInt32(row.Cells["ContractID"].Value);
                        int propertyId = Convert.ToInt32(row.Cells["PropertyID"].Value);

                        Property.UpdateStatus(propertyId, "Available");
                        MessageBox.Show("Contract ID : " + contractId + " has expired on Date :  " + endDate.ToShortDateString());

                    }
                }
            }
        }

        private void LoadTenants()
        {
            comboTenant.DataSource = Tenant.GetTenants();
            comboTenant.DisplayMember = "FullName";
            comboTenant.ValueMember = "TenantID";
            comboTenant.SelectedIndex = -1;
        }
        

        private void LoadOwners()
        {
            comboOwner.DataSource = MyRealEstateRentalSystem.Owner.GetOwners();
            comboOwner.DisplayMember = "FullName";
            comboOwner.ValueMember = "OwnerID";
            comboOwner.SelectedIndex = -1;
        }

        private void LoadAgents()
        {
        
 
                comboAgent.DataSource = MyRealEstateRentalSystem.Agent.GetAgents();
                comboAgent.DisplayMember = "AgentName"; 
                comboAgent.ValueMember = "AgentID";      
                comboAgent.SelectedIndex = -1;           
            

        }
        private void ComboAgent_SelectedIndexChanged(object sender, EventArgs e)
        {
        if (comboAgent.SelectedIndex >= 0 && comboAgent.SelectedItem is DataRowView drv)
        {
     
            txtAgentPhone.Text = drv["AgentPhone"].ToString();
        }
            else if (comboAgent.SelectedIndex == -1)
            {
               
           
            txtAgentPhone.Clear();
        }
    }

        private void LoadProperties()
        {
            comboProperty.DataSource = Property.GetProperties();
            comboProperty.DisplayMember = "Address";
            comboProperty.ValueMember = "PropertyID";
            comboProperty.SelectedIndex = -1;
        }

        private void ComboTenant_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboTenant.SelectedIndex >= 0 && comboTenant.SelectedItem is DataRowView drv)
            {
                txtTenantID.Text = drv["Personal_IDNumber"].ToString();
                txtTenantPhone.Text = drv["Phone"].ToString();
            }
        
            else if (comboTenant.SelectedIndex==-1)
            {
                
                
                txtTenantID.Clear();
                txtTenantPhone.Clear();
            }
}



        private void ComboOwner_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboOwner.SelectedIndex >= 0 && comboOwner.SelectedItem is DataRowView drv)
            {
        
                txtOwnerID.Text = drv["Personal_IDNumber"].ToString();
                txtOwnerPhone.Text = drv["PhoneNumber"].ToString();

                 
                DataTable dtProperties = Property.GetProperties();
                DataView dv = new DataView(dtProperties);
                dv.RowFilter = "OwnerID = " + drv["OwnerID"] + " AND Status = 'Available'";
                //هذا السطر يفلتر العقارات على حسب المالك والحالة اذا كانت متوفرة (متاح للتأجير ) 0
                comboProperty.DataSource = dv;
                comboProperty.DisplayMember = "Address"; 
                comboProperty.ValueMember = "PropertyID";
         
            }
            else
            {
               
                comboProperty.DataSource = null;
                txtOwnerID.Clear();
                txtOwnerPhone.Clear();
            }
           


        }

        private void ComboProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboProperty.SelectedIndex >= 0 && comboProperty.SelectedItem is DataRowView drv)
            {
                txtStatus.Text = drv["Status"].ToString();  
                txtMonthlyRent.Text = drv["MonthlyRent"].ToString();
                txtPropertyType.Text = drv["Type"].ToString();
                txtDescription.Text = drv["Description"].ToString();
            
                CalculateTotalRent();
            }
            else
            {
                txtStatus.Clear();
                txtMonthlyRent.Clear();
                txtPropertyType.Clear();
                txtDescription.Clear();
                lblTotalRent.Text = "0.00";
            }
        }
        
       
       
        private void CalculateTotalRent()
        {
            if (decimal.TryParse(txtMonthlyRent.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal TotalRent))
            {
                int months = ((dateEnd.Value.Year - dateStart.Value.Year) * 12) + dateEnd.Value.Month - dateStart.Value.Month;
                if (months < 1) months = 1;
                lblTotalRent.Text = (TotalRent * months).ToString("N2");
            }
        }
        private void LoadContracts()
        { 
             dgvContracts.DataSource = Contract.GetContracts();
        }

    

        private void Button3_Click(object sender, EventArgs e)
        {

        }

     
        private void ContactForm_Load(object sender, EventArgs e)
        {
            lblCurrentDate.Text = "Date: " + DateTime.Now.ToString(" dd/MM/yyyy", new CultureInfo("en-US"));

            lblDayName.Text ="Day: "+ DateTime.Now.DayOfWeek.ToString();

            if (comboTenant.Items.Count > 0) comboTenant.SelectedIndex = -1;
            if (comboOwner.Items.Count > 0) comboOwner.SelectedIndex = -1;
            if (comboProperty.Items.Count > 0) comboProperty.SelectedIndex = -1;
            if (comboAgent.Items.Count > 0) comboAgent.SelectedIndex = -1;

            dateStart.Value = DateTime.Now;
            dateEnd.Value = DateTime.Now;
            CheckExpiredContracts();
        }

        
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidateChildren())
                {
                    Contract c = new Contract
                    {
                        TenantID = (int)comboTenant.SelectedValue,
                        OwnerID = (int)comboOwner.SelectedValue,
                        PropertyID = (int)comboProperty.SelectedValue,
                        AgentID = (int)comboAgent.SelectedValue,
                        StartDate = dateStart.Value,
                        EndDate = dateEnd.Value,
                        TotalRent = decimal.Parse(lblTotalRent.Text)
                    };
                    c.InsertContract(c);
                    ClearControls();
                    MessageBox.Show("Contract has been added successfully!", "success");
                    LoadContracts();
                }
                else
                {
                    MessageBox.Show("Error in the Contract data occurred, please please correct the errors and try again...!");
                }

            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Conection error!  " + sqlEx.Message);
            }


        }
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidateChildren() && int.TryParse(txtContractID.Text, out int id))
                {
                    Contract c = new Contract
                    {
                        ContractID = id,
                        TenantID = (int)comboTenant.SelectedValue,
                        OwnerID = (int)comboOwner.SelectedValue,
                        PropertyID = (int)comboProperty.SelectedValue,
                        AgentID = (int)comboAgent.SelectedValue,
                        StartDate = dateStart.Value,
                        EndDate = dateEnd.Value,
                        TotalRent = decimal.Parse(lblTotalRent.Text)
                    };
                    c.UpdateContract(c);
                    ClearControls();
                    MessageBox.Show("Contract has been updated successfully!", "success");
                    LoadContracts();
                }
                else
                {
                    MessageBox.Show("Error in the Contract data occurred, please please correct the errors and try again...!");
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("DataBase error ! " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("  The prperty  may be is currently in a Contract  ! " + ex.Message,"Unexpected error !");
            }

        }
        private void ClearControls()
        {
            txtContractID.Clear();
            txtTenantID.Clear();
            txtTenantPhone.Clear();
            txtOwnerID.Clear();
            txtOwnerPhone.Clear();
            txtDescription.Clear();
            txtMonthlyRent.Clear();
            txtPropertyType.Clear();
            txtAgentPhone.Clear();


            if (comboTenant.Items.Count > 0) comboTenant.SelectedIndex = -1;
            if (comboOwner.Items.Count > 0) comboOwner.SelectedIndex = -1;
            if (comboProperty.Items.Count > 0) comboProperty.SelectedIndex = -1;
            if (comboAgent.Items.Count > 0) comboAgent.SelectedIndex = -1;

            dateStart.Value = DateTime.Now;
            dateEnd.Value = DateTime.Now;
            lblTotalRent.Text = "0.00";
        }
        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearControls();
        }
        private Bitmap memoryImage;
        private void BtnPrint_Click(object sender, EventArgs e)
        {
            

        
            Rectangle rect = new Rectangle(0, 0, this.Size.Width, this.Size.Height);
            memoryImage = new Bitmap(this.Size.Width, this.Size.Height);
            this.DrawToBitmap(memoryImage, rect);
            this.printDialog.Document = this.printDocument;
            if (this.printDialog.ShowDialog() == DialogResult.OK)
            {
                printPreviewDialog.Document = printDocument;
                printPreviewDialog.ShowDialog();
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            Main_Form main_Form = new Main_Form();
            main_Form.Show();
            this.Hide(); this.Close();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtContractID.Text, out int id))
            {
                Contract contract = new Contract { ContractID = id }; 
                if (contract.DeleteContract(contract))              
                {
                    MessageBox.Show("Contract has been deleted successfully!","success");
                    LoadContracts();
                    ClearControls();
                }
                else
                {
                    MessageBox.Show("Error occurred, please try again...!");
                }
            }

        }
          private void Btn_show_Click(object sender, EventArgs e)
        {
            btnAdd.Visible = btnUpdate.Visible = btnDelete.Visible = btnClear.Visible = btnPrint.Visible = dgvContracts.Visible = true;
        }
        private void DgvContracts_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var row = (DataRowView)dgvContracts.CurrentRow?.DataBoundItem;
            if (row != null)
            {
                txtContractID.Text = row["ContractID"].ToString();
                comboTenant.SelectedValue = row["TenantID"];
                comboOwner.SelectedValue = row["OwnerID"];
                comboProperty.SelectedValue = row["PropertyID"];
                comboAgent.SelectedValue = row["AgentID"];

                if (row["StartDate"] != DBNull.Value)
                    dateStart.Value = Convert.ToDateTime(row["StartDate"]);
                if (row["EndDate"] != DBNull.Value)
                    dateEnd.Value = Convert.ToDateTime(row["EndDate"]);

                lblTotalRent.Text = row["TotalRent"].ToString();
                if (row["EndDate"] != DBNull.Value)
                {
                    DateTime endDate = Convert.ToDateTime(row["EndDate"]);
                    if (endDate <= DateTime.Today)
                    {
                        int contractId = Convert.ToInt32(row["ContractID"]);
                        MessageBox.Show("Contract ID " + contractId + " has expired on Date : " + endDate.ToShortDateString());
                    }
                }
            }

        }

        private void Label19_Click(object sender, EventArgs e)
        {

        }

        private void Label26_Click(object sender, EventArgs e)
        {
            
        }
    }
}      