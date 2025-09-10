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
    public partial class Main_Form : Form
    {
        public Main_Form()
        {
            InitializeComponent();

         
            string role = currentUser.Role; 
            string username = currentUser.UserName; 

            if (role == "Employee")
            {
                tms_PropertiesManagement.Enabled = false;
                tms_UsersManagement.Enabled = false;
                label2.Text = " Current user : "+username +" , Role : Employee ";
            }
            else if (role == "Admin")
            {
                tms_PropertiesManagement.Enabled = true; 
                tms_UsersManagement.Enabled = true;

                label2.Text = " Current user : " + username + " , Role : Adminstrator";

            } 
        }

        private void Main_Form_Load(object sender, EventArgs e)
        {
            
        }

        private void MenuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void Tms_OwnersManagement_Click(object sender, EventArgs e)
        {
            OwnersForm ownersForm = new OwnersForm();
            ownersForm.Show();
            this.Hide();
        }

        private void Tms_AgentsManagement_Click(object sender, EventArgs e)
        {
            AgentForm agentForm = new AgentForm();
            agentForm.Show();
            this.Hide();
        }

        private void Tms_ContractsManagment_Click(object sender, EventArgs e)
        {
            ContactForm contactForm = new ContactForm();
            contactForm.Show();
            this.Hide();
        }

        private void Tms_PropertiesManagement_Click(object sender, EventArgs e)
        {
            PropertyForm propertyForm = new PropertyForm();
            propertyForm.Show();
            this.Hide();

        }

        private void Tms_UsersManagement_Click(object sender, EventArgs e)
        {
            UserForm userForm = new UserForm();
            userForm.Show();
            this.Hide();
        }

        private void Tms_Exit_Click(object sender, EventArgs e)
        {
            Contracts_Reports_Form contracts_Reports_Form = new Contracts_Reports_Form();
            contracts_Reports_Form.Show();
            this.Hide();

        }

        private void Tms_TenantsManagement_Click(object sender, EventArgs e)
        {
            TenantForm tenantForm = new TenantForm();
            tenantForm.Show();
            this.Close();

        }

        private void Tms_Exit_Click_1(object sender, EventArgs e)
        {
            this.Close();
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
        }
    }
}

