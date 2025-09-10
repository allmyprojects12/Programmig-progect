using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MyRealEstateRentalSystem
{
    public partial class OwnersForm : Form
    {
        Owner owner = new Owner();
        public OwnersForm()
        {
            InitializeComponent();
            dgv_Owner_info.DataSource = MyRealEstateRentalSystem.Owner.GetOwners();

        }
        private bool Validate_All_Fields_Owners()
        {
            bool isValid = true;


            if (string.IsNullOrWhiteSpace(txb_OwnerName.Text) || txb_OwnerName.Text.Length < 15)
            {
                errorProvider1.SetError(txb_OwnerName, "Full name must be at least 15 characters !");
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(txb_OwnerName, "");
            }


            if (string.IsNullOrWhiteSpace(txb_Personal_ID_num.Text) || txb_Personal_ID_num.Text.Length != 11 || !txb_Personal_ID_num.Text.StartsWith("01") || !txb_Personal_ID_num.Text.All(char.IsDigit))
            {
                errorProvider1.SetError(txb_Personal_ID_num, "Personal ID number must be 11 digits and start with 01 !");
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(txb_Personal_ID_num, "");
            }


            if (string.IsNullOrWhiteSpace(txb_Phone.Text) || txb_Phone.Text.Length != 9 || txb_Phone.Text[0] != '7' || !txb_Phone.Text.All(char.IsDigit))
            {
                errorProvider1.SetError(txb_Phone, "Phone must be 9 digits and start with 7 !");
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(txb_Phone, "");
            }

            return isValid;
        }

       
        private void OwnersForm_Load(object sender, EventArgs e)
        {


        }
        private void ClearControls()
        {
            foreach (Control control in pnl_controls.Controls)
            {
                control.Text = "";
            }
        }
        private void But_add_Click(object sender, EventArgs e)
        {
            try
            {
                if(this.Validate_All_Fields_Owners())
                {
                    owner.FullName = txb_OwnerName.Text;
                    owner.Personal_IDNumber = txb_Personal_ID_num.Text;
                    owner.PhoneNumber = txb_Phone.Text;
                
                bool success = owner.InsertOwner(owner);
                    dgv_Owner_info.DataSource = MyRealEstateRentalSystem.Owner.GetOwners();

                    if (success)
                {
                    ClearControls();
                    MessageBox.Show("Owner has been added successfully");
                }
                else
                {
                        MessageBox.Show("Error occurred,Owner is not added ! , try again...");
                    }
            }
                else
                {
                    MessageBox.Show("Error ,Owner is not added , try again...!", "Data Validating Error !");
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("DataBase error ! " + sqlEx.Message,"DB_Erorr !");
            }
        }

        private void But_clear_Click(object sender, EventArgs e)
        {
            ClearControls();
        }

        private void But_update_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.Validate_All_Fields_Owners())
                {
                    owner.FullName = txb_OwnerName.Text;
                    owner.Personal_IDNumber = txb_Personal_ID_num.Text;
                    owner.PhoneNumber = txb_Phone.Text;

                    bool success = owner.UpdateOwner(owner);
                    dgv_Owner_info.DataSource = MyRealEstateRentalSystem.Owner.GetOwners();

                    if (success)
                    {
                        ClearControls();
                        MessageBox.Show("Owner has been updated successfully");
                    }
                    else
                    {
                        MessageBox.Show("Error occurred,Owner is not updated ! , try again...");
                    }
                }
                else
                {
                    MessageBox.Show("Error ,Owner is not updated ! , try again...","Data Validating Error !");
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("DataBase error ! " + sqlEx.Message, "DB_Erorr !");
            }
        }

        private void But_delete_Click(object sender, EventArgs e)
        {
            try
            {


                if (dgv_Owner_info.CurrentRow == null)
                {
                    MessageBox.Show(" please select an Owner to delete !");
                    return;

                }
                DialogResult result = MessageBox.Show("Are you sure you want to delete this Owner ?", "Confirm delete ",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    owner.OwnerID = Convert.ToInt32(dgv_Owner_info.CurrentRow.Cells[0].Value);

                   owner.UpdateOwner(owner);
                    dgv_Owner_info.DataSource = MyRealEstateRentalSystem.Owner.GetOwners();
                    ClearControls();
                    MessageBox.Show("Owner has been deleted successfully");

                }
                else
                {
                    MessageBox.Show("Error occurred,the Owner is not deleted please try again...!");
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("DataBase error ! " + sqlEx.Message, "DB_Erorr");
            }
        }

        private void Btn_back_Click(object sender, EventArgs e)
        {
            Main_Form main_Form = new Main_Form();
            main_Form.Show();
            this.Hide();
        }

        private void Dgv_Owner_info_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                var index = e.RowIndex;
                if (e.RowIndex >= 0 && e.RowIndex <= 4)
                {
                    lb_OwnerID.Text = dgv_Owner_info.Rows[index].Cells[0].Value.ToString();
                    txb_OwnerName.Text = dgv_Owner_info.Rows[index].Cells[1].Value.ToString();
                    txb_Personal_ID_num.Text = dgv_Owner_info.Rows[index].Cells[2].Value.ToString();
                    txb_Phone.Text = dgv_Owner_info.Rows[index].Cells[3].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(" error ! Row is not selected ..! " + ex.Message);
            }
           
        }
    }
}
