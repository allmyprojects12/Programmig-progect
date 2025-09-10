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
    public partial class UserForm : Form
    {
        User user = new User();

 

        public UserForm()
        {
            InitializeComponent();
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider1.Icon = SystemIcons.Information;
            errorProvider1.ContainerControl = this;
            dgv_user_info.DataSource = User.GetUsers();
        }

        private void UserForm_Load(object sender, EventArgs e)
        {

        }

        private void But_add_Click(object sender, EventArgs e)
        {
            if (this.ValidateChildren())
            {
                 user.Username = txb_user_name.Text;
            user.Password = txb_pass.Text;
            user.Role = txb_Role.Text;

            bool success = user.InsertUser(user);
            dgv_user_info.DataSource = User.GetUsers();

            if (success)
            {
                ClearControls();
                MessageBox.Show("User has been added successfully");
            }
            else
            {
                MessageBox.Show("Error occurred, please try again...");
            }  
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
            if (this.ValidateChildren())
            {
                user.UserID = lb_id.Text;
                user.Username = txb_user_name.Text;
                user.Password = txb_pass.Text;
                user.Role = txb_Role.Text;

                bool success = user.UpdateUser(user);
                dgv_user_info.DataSource = User.GetUsers();

                if (success)
                {
                    ClearControls();
                    MessageBox.Show("User has been updated successfully");
                }
                else
                {
                    MessageBox.Show("Error occurred, please try again...");
                }
            }

           
        }

        private void But_delete_Click(object sender, EventArgs e)
        {
            user.UserID = lb_id.Text;

            bool success = user.DeleteUser(user);
            dgv_user_info.DataSource = User.GetUsers();

            if (success)
            {
                ClearControls();
                MessageBox.Show("User has been deleted successfully");
            }
            else
            {
                MessageBox.Show("Error occurred, please try again...!");
            }
        }

        private void Dgv_user_info_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var index = e.RowIndex;
            if (e.RowIndex >= 0 && e.RowIndex <= 4)
            {
                lb_id.Text = dgv_user_info.Rows[index].Cells[0].Value.ToString();
                txb_user_name.Text = dgv_user_info.Rows[index].Cells[1].Value.ToString();
                txb_pass.Text = dgv_user_info.Rows[index].Cells[2].Value.ToString();
                txb_Role.Text = dgv_user_info.Rows[index].Cells[3].Value.ToString();
            }
        }

        private void Btn_back_Click(object sender, EventArgs e)
        {
             
            Main_Form main_Form = new Main_Form(); 
            main_Form.Show();
            this.Hide();
        }

        private void PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void txbUsername_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txb_user_name.Text))
            {
                errorProvider1.SetError(txb_user_name, "User name is required");
                //e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txb_user_name, "");
            }
        }

        private void txbPass_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txb_pass.Text))
            {
                errorProvider1.SetError(txb_pass, "Password is required");
              //  e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txb_pass, "");
            }
        }
        
        private void txbRole_Validating(object sender, CancelEventArgs e)
        {
            string role = txb_Role.Text.Trim();
            if (string.IsNullOrWhiteSpace(role))
            {
                errorProvider1.SetError(txb_Role, "User Role is required");
              //  e.Cancel = true;
            }
            else if (role != "Admin" && role != "Employee")
            {
                errorProvider1.SetError(txb_Role, "Role must be either 'Admin' or 'Employee'");
                //e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txb_Role, "");
            }
        }
    }
}
