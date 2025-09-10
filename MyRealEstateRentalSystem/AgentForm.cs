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
    public partial class AgentForm : Form
    {
        Agent agent = new Agent();
        public AgentForm()
        {
            InitializeComponent();
            dgv_agent.DataSource = Agent.GetAgents();
        }

        private void Button4_Click(object sender, EventArgs e)
        {
            Main_Form main_Form = new Main_Form();
            main_Form.Show();
            this.Hide();
        }

        private void But_add_Click(object sender, EventArgs e)
        {
            agent.AgentID = lb_ag_id.Text;
            agent.AgentName = txt_ag_name.Text;
            agent.AgentPhone = txt_phone.Text;
            bool success = agent.InsertAgent(agent);
            dgv_agent.DataSource = Agent.GetAgents();
            if (success)
            {
                ClearControls();
                MessageBox.Show("Agent has been added successfully");
            }
            else
            {
                MessageBox.Show("Error occurred, please try again...");
            }

        }
        private void ClearControls()
        {
            foreach (Control control in pan_ag.Controls)
            {
                control.Text = "";
            }
        }

        private void But_delete_Click(object sender, EventArgs e)
        {
            agent.AgentID = lb_ag_id.Text;
            dgv_agent.DataSource = Agent.GetAgents();
            bool success = agent.DeleteAgent(agent);
            if (success)
            {
                ClearControls();
                MessageBox.Show("Agent has been delete successfully");
            }
            else
            {
                MessageBox.Show("Error occurred, please try again...");
            }

        }

        private void But_cleare_Click(object sender, EventArgs e)
        {
            ClearControls();
        }

        private void But_up_Click(object sender, EventArgs e)
        {
            agent.AgentID = lb_ag_id.Text;
            agent.AgentName = txt_ag_name.Text;
            agent.AgentPhone = txt_phone.Text;

            bool success = agent.UpdateAgent(agent);
            dgv_agent.DataSource = Agent.GetAgents();

            if (success)
            {
                ClearControls();
                MessageBox.Show("Agent has been updated successfully");
            }
            else
            {
                MessageBox.Show("Error occurred, please try again...");
            }
        }

        private void Dgv_agent_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var index = e.RowIndex;
            if (e.RowIndex >= 0 && e.RowIndex <3)
            {
                lb_ag_id.Text = dgv_agent.Rows[index].Cells[0].Value.ToString();
                txt_ag_name.Text = dgv_agent.Rows[index].Cells[1].Value.ToString();
                txt_phone.Text = dgv_agent.Rows[index].Cells[2].Value.ToString();
                
            }
        }

        private void AgentForm_Load(object sender, EventArgs e)
        {

        }
    }
}
