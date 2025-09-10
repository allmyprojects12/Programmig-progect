using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MyRealEstateRentalSystem
{
    public partial class PropertyForm : Form
    {
        Property property = new Property();
        public PropertyForm()
        {
            InitializeComponent();
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider1.Icon = SystemIcons.Information;
            errorProvider1.ContainerControl = this;
        }

        private void PropertyForm_Load(object sender, EventArgs e)
        {
            txb_Type.Focus();
            combo_status.Items.Clear();
            combo_status.Items.Add("Available");
            combo_status.Items.Add("Rented");
            combo_status.SelectedIndex = -1;
            dgv_Property_info.DataSource = Property.GetProperties();
            LoadOwners();

        }
        private void LoadOwners()
        {
            DataTable dt = MyRealEstateRentalSystem.Owner.GetOwners();
             
            comboOwner.DataSource = dt;
            comboOwner.DisplayMember = "FullName";
            comboOwner.ValueMember = "OwnerID";
            comboOwner.SelectedIndex = -1;
        }

        private bool ValidateAllFields()
        {
            bool isValid = true;


            if (string.IsNullOrWhiteSpace(txb_Type.Text))
            {
                errorProvider1.SetError(txb_Type, "Please select a property type.");
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(txb_Type, "");
            }


            if (string.IsNullOrWhiteSpace(txb_Address.Text))
            {
                errorProvider1.SetError(txb_Address, "Please enter the property address.");
                isValid = false;
            }
            else if (txb_Address.Text.Length < 5)
            {
                errorProvider1.SetError(txb_Address, "The address is too short !");
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(txb_Address, "");
            }


            if (string.IsNullOrWhiteSpace(txb_Description.Text))
            {
                errorProvider1.SetError(txb_Description, "Please enter the property Description !");
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(txb_Description, "");
            }


            if (string.IsNullOrWhiteSpace(txb_MonthlyRent.Text))
            {
                errorProvider1.SetError(txb_MonthlyRent, "Please enter the property MonthlyRent amount !");
                isValid = false;
            }
            else if (!decimal.TryParse(txb_MonthlyRent.Text, out decimal rent) || rent <= 0)
            {
                errorProvider1.SetError(txb_MonthlyRent, "Rent must be a valid positive number !");
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(txb_MonthlyRent, "");
            }
             
            if (string.IsNullOrWhiteSpace(combo_status.Text))
            {
                errorProvider1.SetError(combo_status, "Please select the property status !");
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(combo_status, "");
            }
             
            if (comboOwner.SelectedIndex < 0)
            {
                errorProvider1.SetError(comboOwner, "Please select an owner for this property !");
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(comboOwner, "");
            }

            return isValid;
        }


        private void But_add_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateAllFields())
                {
                     
                    property.OwnerID = Convert.ToInt32(comboOwner.SelectedValue);
                    property.Type = txb_Type.Text;
                    property.Address = txb_Address.Text;
                    property.Description = txb_Description.Text;
                    property.MonthlyRent = Convert.ToDecimal(txb_MonthlyRent.Text);
                    property.Status = combo_status.SelectedItem.ToString();



                    bool success = property.InsertProperty(property);
                    dgv_Property_info.DataSource = Property.GetProperties();

                    if (success)
                    {
                        ClearControls();
                        MessageBox.Show("Property has been added successfully .");
                    }
             
                }
                else
                {
                    MessageBox.Show("Data error! please correct the errors befor adding the property ! ");
                }

            }
            catch(SqlException sqlEx) 
            {
                MessageBox.Show("DataBase error ! " + sqlEx.Message);
            }


        }
        private void ClearControls()
        {
            foreach (Control control in pnl_controls.Controls)
            {
                control.Text = "";
            }
        }
        private void Btn_back_Click(object sender, EventArgs e)
        {
            Main_Form main_Form = new Main_Form();
            main_Form.Show();
            this.Hide();
        }

        private void But_update_Click(object sender, EventArgs e)
        {
            try
            {


                if (ValidateAllFields())
                {
                    string status = combo_status.SelectedItem.ToString();

                    property.PropertyID = Convert.ToInt32(lb_PropertyID.Text);
                    property.OwnerID = property.OwnerID = Convert.ToInt32(comboOwner.SelectedValue);
                    property.Type = txb_Type.Text;
                    property.Address = txb_Address.Text;
                    property.Description = txb_Description.Text;
                    property.MonthlyRent = Convert.ToDecimal(txb_MonthlyRent.Text);
                    property.Status = combo_status.SelectedItem.ToString();




                    bool success = property.UpdateProperty(property);
                    dgv_Property_info.DataSource = Property.GetProperties();

                    if (success)
                    {
                        ClearControls();
                        MessageBox.Show("Property has been updated successfully");
                    }
                    else
                    {
                        MessageBox.Show("Data error! please correct the errors befor updateing the property ! ");
                    }

                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("DataBase error ! " + sqlEx.Message);
            }
           

        }

        private void But_delete_Click(object sender, EventArgs e)
        {
            try
            {


                if (dgv_Property_info.CurrentRow == null)
                {
                    MessageBox.Show(" please select a property to delete !");
                    return;

                }
                DialogResult result = MessageBox.Show("Are you sure you want to delete this property ?", "Confirm delete ",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    property.PropertyID = Convert.ToInt32(dgv_Property_info.CurrentRow.Cells["PropertyID"].Value);

                    property.DeleteProperty(property);
                    dgv_Property_info.DataSource = Property.GetProperties();
                    ClearControls();
                    MessageBox.Show("Property has been deleted successfully");

                }
                else
                {
                    MessageBox.Show("Error occurred,the property is not deleted please try again...!");
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("DataBase error ! " + sqlEx.Message);
            }
 
        }

        private void But_clear_Click(object sender, EventArgs e)
        {
            ClearControls();
        }

        private void Dgv_Property_info_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            
            try
            {



                var index = e.RowIndex;
                if (e.RowIndex >= 0 && e.RowIndex < 7)
                {
                    lb_PropertyID.Text = dgv_Property_info.Rows[index].Cells[0].Value.ToString();
                    comboOwner.SelectedValue = dgv_Property_info.Rows[index].Cells[1].Value.ToString();
                    txb_Type.Text = dgv_Property_info.Rows[index].Cells[2].Value.ToString();
                    txb_Address.Text = dgv_Property_info.Rows[index].Cells[3].Value.ToString();
                    txb_Description.Text = dgv_Property_info.Rows[index].Cells[4].Value.ToString();
                    txb_MonthlyRent.Text = dgv_Property_info.Rows[index].Cells[5].Value.ToString();
                    combo_status.Text = dgv_Property_info.Rows[index].Cells[6].Value.ToString();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(" error ! Row is not selected ..! " + ex.Message);
            }
        }

        

        

        private void Lb_PropertyID_Click(object sender, EventArgs e)
        {

        }

        private void Combo_status_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        
        private void Txb_Type_Validating(object sender, CancelEventArgs e)
        {

        }
    }
}
