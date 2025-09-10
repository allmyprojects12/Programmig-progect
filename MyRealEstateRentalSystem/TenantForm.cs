using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyRealEstateRentalSystem
{


    public partial class TenantForm : Form
    {
        Tenant tenant = new Tenant();

        public TenantForm()
        {
            InitializeComponent();
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider1.Icon = SystemIcons.Information;
            errorProvider1.ContainerControl = this;
            dgv_Tenant_info.DataSource = Tenant.GetTenants();
        }

        private void TenantForm_Load(object sender, EventArgs e)
        {

        }

        private void But_add_Click(object sender, EventArgs e)
        {
            tenant.FullName = txb_Full_name.Text;
            tenant.Personal_IDNumber = txb_personal_idnumber.Text;
            tenant.Phone = txb_phone.Text;

            bool success = tenant.InsertTenant(tenant);
            dgv_Tenant_info.DataSource = Tenant.GetTenants();

            if (success)
            {
                ClearControls();
                MessageBox.Show("Tenant has been added successfully");
            }
            else
            {
                MessageBox.Show("Error occurred, please try again...");
            }
        }
        private void ClearControls()
        {
            foreach (Control control in pnl_controls.Controls)
            {
                control.Text = "";
            }
        }
        private void But_clear_Click(object sender, EventArgs e)
        {
            ClearControls();
        }

        private void But_update_Click(object sender, EventArgs e)
        {

            tenant.TenantID = lb_TenantID.Text;
            tenant.FullName = txb_Full_name.Text;
            tenant.Personal_IDNumber = txb_personal_idnumber.Text;
            tenant.Phone = txb_phone.Text;

            bool success = tenant.UpdateTenant(tenant);
            dgv_Tenant_info.DataSource = Tenant.GetTenants();

            if (success)
            {
                ClearControls();
                MessageBox.Show("Tenant has been updated successfully");
            }
            else
            {
                MessageBox.Show("Error occurred, please try again...");
            }
        }

        private void But_delete_Click(object sender, EventArgs e)
        {
            tenant.TenantID = lb_TenantID.Text;

            bool success = tenant.DeleteTenant(tenant);
            dgv_Tenant_info.DataSource = Tenant.GetTenants();

            if (success)
            {
                ClearControls();
                MessageBox.Show("Tenant has been deleted successfully");
            }
            else
            {
                MessageBox.Show("Error occurred, please try again...!");
            }
        }

        private void Btn_back_Click(object sender, EventArgs e)
        {
            Main_Form main_Form = new Main_Form();
            main_Form.Show();
            this.Hide();
        }

        private void control_validating(object sender, CancelEventArgs e)
        {

        }

        private void Txb_FullName_validating(object sender, CancelEventArgs e)
        {
            string error = null;
            if (txb_Full_name.Text == "")
            {
                error = "these field is required";
              //  e.Cancel = true;
            }
            errorProvider1.SetError((Control)sender, error);
        }

        private void txb_personal_idnumber_validating(object sender, CancelEventArgs e)
        {
            string error = null;
            if (txb_Full_name.Text == "")
            {
                error = "these field is required";
              //  e.Cancel = true;
            }
            errorProvider1.SetError((Control)sender, error);
        }

        private void phone_validating(object sender, CancelEventArgs e)
        {
            control_validating(sender, e);
            string error = null;
            if (txb_phone.Text == "")
            {
                error = "these field is required";
               // e.Cancel = true;
            }
            errorProvider1.SetError((Control)sender, error);
        }

        private void Txb_personal_idnumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void personal_idnumber_validating(object sender, CancelEventArgs e)
        {
            control_validating(sender, e);
            string error = null;
            if (txb_personal_idnumber.Text == "")
            {
                error = "these field is required";
               // e.Cancel = true;
            }
            errorProvider1.SetError((Control)sender, error);
        }

        private void Lb_TenantID_Click(object sender, EventArgs e)
        {

        }

        private void Txb_phone_TextChanged(object sender, EventArgs e)
        {

        }

        private void Dgv_Tenant_info_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var index = e.RowIndex;
            if (e.RowIndex >= 0 && e.RowIndex <= 4)
            {
                lb_TenantID.Text = dgv_Tenant_info.Rows[index].Cells[0].Value.ToString();
                txb_Full_name.Text = dgv_Tenant_info.Rows[index].Cells[1].Value.ToString();
                txb_personal_idnumber.Text = dgv_Tenant_info.Rows[index].Cells[2].Value.ToString();
                txb_phone.Text = dgv_Tenant_info.Rows[index].Cells[3].Value.ToString();
            }
        }
    }
}
    
    
