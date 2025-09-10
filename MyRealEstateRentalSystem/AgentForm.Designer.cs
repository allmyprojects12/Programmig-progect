namespace MyRealEstateRentalSystem
{
    partial class AgentForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_ag_name = new System.Windows.Forms.TextBox();
            this.txt_phone = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.But_add = new System.Windows.Forms.Button();
            this.but_up = new System.Windows.Forms.Button();
            this.but_delete = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.dgv_agent = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.pan_ag = new System.Windows.Forms.Panel();
            this.lb_ag_id = new System.Windows.Forms.Label();
            this.but_cleare = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_agent)).BeginInit();
            this.pan_ag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8F);
            this.label1.Location = new System.Drawing.Point(14, 106);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Full Name :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8F);
            this.label2.Location = new System.Drawing.Point(7, 136);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Phone num :";
            // 
            // txt_ag_name
            // 
            this.txt_ag_name.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txt_ag_name.Location = new System.Drawing.Point(3, 34);
            this.txt_ag_name.Name = "txt_ag_name";
            this.txt_ag_name.Size = new System.Drawing.Size(265, 20);
            this.txt_ag_name.TabIndex = 2;
            // 
            // txt_phone
            // 
            this.txt_phone.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txt_phone.Location = new System.Drawing.Point(3, 64);
            this.txt_phone.Name = "txt_phone";
            this.txt_phone.Size = new System.Drawing.Size(265, 20);
            this.txt_phone.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 50);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(133, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "Agent Information:";
            // 
            // But_add
            // 
            this.But_add.Font = new System.Drawing.Font("Tahoma", 8F);
            this.But_add.Location = new System.Drawing.Point(15, 170);
            this.But_add.Name = "But_add";
            this.But_add.Size = new System.Drawing.Size(57, 23);
            this.But_add.TabIndex = 5;
            this.But_add.Text = "Add";
            this.But_add.UseVisualStyleBackColor = true;
            this.But_add.Click += new System.EventHandler(this.But_add_Click);
            // 
            // but_up
            // 
            this.but_up.Font = new System.Drawing.Font("Tahoma", 8F);
            this.but_up.Location = new System.Drawing.Point(82, 170);
            this.but_up.Name = "but_up";
            this.but_up.Size = new System.Drawing.Size(59, 23);
            this.but_up.TabIndex = 6;
            this.but_up.Text = "Update";
            this.but_up.UseVisualStyleBackColor = true;
            this.but_up.Click += new System.EventHandler(this.But_up_Click);
            // 
            // but_delete
            // 
            this.but_delete.Font = new System.Drawing.Font("Tahoma", 8F);
            this.but_delete.Location = new System.Drawing.Point(154, 170);
            this.but_delete.Name = "but_delete";
            this.but_delete.Size = new System.Drawing.Size(56, 23);
            this.but_delete.TabIndex = 7;
            this.but_delete.Text = "Delete";
            this.but_delete.UseVisualStyleBackColor = true;
            this.but_delete.Click += new System.EventHandler(this.But_delete_Click);
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Tahoma", 8F);
            this.button4.Location = new System.Drawing.Point(296, 170);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(62, 23);
            this.button4.TabIndex = 8;
            this.button4.Text = "Back ";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.Button4_Click);
            // 
            // dgv_agent
            // 
            this.dgv_agent.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgv_agent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_agent.Location = new System.Drawing.Point(12, 212);
            this.dgv_agent.Name = "dgv_agent";
            this.dgv_agent.Size = new System.Drawing.Size(350, 150);
            this.dgv_agent.TabIndex = 9;
            this.dgv_agent.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.Dgv_agent_RowHeaderMouseClick);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 8F);
            this.label5.Location = new System.Drawing.Point(19, 78);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 13);
            this.label5.TabIndex = 11;
            this.label5.Text = "AgentID :";
            // 
            // pan_ag
            // 
            this.pan_ag.Controls.Add(this.lb_ag_id);
            this.pan_ag.Controls.Add(this.txt_ag_name);
            this.pan_ag.Controls.Add(this.txt_phone);
            this.pan_ag.Location = new System.Drawing.Point(78, 69);
            this.pan_ag.Name = "pan_ag";
            this.pan_ag.Size = new System.Drawing.Size(284, 92);
            this.pan_ag.TabIndex = 12;
            // 
            // lb_ag_id
            // 
            this.lb_ag_id.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.lb_ag_id.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_ag_id.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lb_ag_id.Location = new System.Drawing.Point(4, 8);
            this.lb_ag_id.Name = "lb_ag_id";
            this.lb_ag_id.Size = new System.Drawing.Size(264, 19);
            this.lb_ag_id.TabIndex = 4;
            // 
            // but_cleare
            // 
            this.but_cleare.Font = new System.Drawing.Font("Tahoma", 8F);
            this.but_cleare.Location = new System.Drawing.Point(227, 170);
            this.but_cleare.Name = "but_cleare";
            this.but_cleare.Size = new System.Drawing.Size(54, 23);
            this.but_cleare.TabIndex = 13;
            this.but_cleare.Text = "Clear";
            this.but_cleare.UseVisualStyleBackColor = true;
            this.but_cleare.Click += new System.EventHandler(this.But_cleare_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(101, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(169, 19);
            this.label8.TabIndex = 35;
            this.label8.Text = "Agent Management";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(9, 196);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(228, 13);
            this.label9.TabIndex = 41;
            this.label9.Text = "Choose which agent you to update or delete :";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::MyRealEstateRentalSystem.Properties.Resources.SmartSelect_20250809_073153_Google;
            this.pictureBox1.Location = new System.Drawing.Point(333, 1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(53, 49);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 47;
            this.pictureBox1.TabStop = false;
            // 
            // AgentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::MyRealEstateRentalSystem.Properties.Resources.SmartSelect_20250809_073153_Google;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(374, 384);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.but_cleare);
            this.Controls.Add(this.pan_ag);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dgv_agent);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.but_delete);
            this.Controls.Add(this.but_up);
            this.Controls.Add(this.But_add);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.Name = "AgentForm";
            this.Text = "ali";
            this.Load += new System.EventHandler(this.AgentForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_agent)).EndInit();
            this.pan_ag.ResumeLayout(false);
            this.pan_ag.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_ag_name;
        private System.Windows.Forms.TextBox txt_phone;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button But_add;
        private System.Windows.Forms.Button but_up;
        private System.Windows.Forms.Button but_delete;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.DataGridView dgv_agent;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel pan_ag;
        private System.Windows.Forms.Label lb_ag_id;
        private System.Windows.Forms.Button but_cleare;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}