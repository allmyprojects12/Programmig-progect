using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MyRealEstateRentalSystem;

namespace MyRealEstateRentalSystem
{
    public partial class LoginForm : Form
    {
        User user = new User();
        public LoginForm()
        {
            InitializeComponent();
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider1.Icon = SystemIcons.Information;
            errorProvider1.ContainerControl = this;

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
      


        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (this.ValidateChildren())
            {
                User user = new User();
                user.Username = txtUsername.Text;
                user.Password = txtPassword.Text;

                if (R_admin.Checked)
                {
                    user.Role = "Admin";
                }
                else if (R_employee.Checked)
                {
                    user.Role = "Employee";
                }
                else
                {
                    MessageBox.Show("Please select your Role !","Error!");
                    return;
                }

                if (user.Login(user))
                {
                    MessageBox.Show("Login compeleted successfully  ","success ");


                    currentUser.UserName = user.Username;
                    currentUser.Role = user.Role;


                    Main_Form main_Form = new Main_Form();
                    main_Form.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Error occurred, please try again...");
                }

            }
            else
            {
                MessageBox.Show("Error occurred, please try again...");
            }

        }

        private void txtUsername_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                errorProvider1.SetError(txtUsername, "your Username is required to login !");
               // e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtUsername, "");
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                errorProvider1.SetError(txtPassword, "your password is required to login !");
               // e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtPassword, "");
            }
        }

        private void R_admin_Validating(object sender, CancelEventArgs e)
        {
            if (!R_admin.Checked == false && !R_employee.Checked == false)
            {

                errorProvider1.SetError(R_admin, "Please select your Role to login !");
                errorProvider1.SetError(R_employee, "Please select your Role to login !");
                // e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(R_admin, "");
                errorProvider1.SetError(R_employee, "");
            }
        }
    }
}
