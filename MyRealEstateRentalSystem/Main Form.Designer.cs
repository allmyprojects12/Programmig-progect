namespace MyRealEstateRentalSystem
{
    partial class Main_Form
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.tms_PropertiesManagement = new System.Windows.Forms.ToolStripMenuItem();
            this.tms_UsersManagement = new System.Windows.Forms.ToolStripMenuItem();
            this.tms_TenantsManagement = new System.Windows.Forms.ToolStripMenuItem();
            this.tms_ContractsManagment = new System.Windows.Forms.ToolStripMenuItem();
            this.tms_OwnersManagement = new System.Windows.Forms.ToolStripMenuItem();
            this.tms_AgentsManagement = new System.Windows.Forms.ToolStripMenuItem();
            this.tms_CTRM = new System.Windows.Forms.ToolStripMenuItem();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tms_PORM = new System.Windows.Forms.ToolStripMenuItem();
            this.tms_Exit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.Control;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label1.Font = new System.Drawing.Font("Edwardian Script ITC", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(104, 379);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(485, 50);
            this.label1.TabIndex = 1;
            this.label1.Text = "Welcome To Real Estate Management System";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // menuStrip1
            // 
            this.menuStrip1.AutoSize = false;
            this.menuStrip1.Font = new System.Drawing.Font("DecoType Naskh Extensions", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.menuStrip1.Size = new System.Drawing.Size(689, 36);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.MenuStrip1_ItemClicked);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tms_PropertiesManagement,
            this.tms_UsersManagement,
            this.tms_TenantsManagement,
            this.tms_ContractsManagment,
            this.tms_OwnersManagement,
            this.tms_AgentsManagement,
            this.tms_CTRM,
            this.tms_PORM,
            this.tms_Exit});
            this.toolStripMenuItem1.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.toolStripMenuItem1.RightToLeftAutoMirrorImage = true;
            this.toolStripMenuItem1.Size = new System.Drawing.Size(113, 32);
            this.toolStripMenuItem1.Text = "Main menu /";
            // 
            // tms_PropertiesManagement
            // 
            this.tms_PropertiesManagement.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tms_PropertiesManagement.Name = "tms_PropertiesManagement";
            this.tms_PropertiesManagement.Size = new System.Drawing.Size(378, 24);
            this.tms_PropertiesManagement.Text = "Properties Management";
            this.tms_PropertiesManagement.Click += new System.EventHandler(this.Tms_PropertiesManagement_Click);
            // 
            // tms_UsersManagement
            // 
            this.tms_UsersManagement.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tms_UsersManagement.Name = "tms_UsersManagement";
            this.tms_UsersManagement.Size = new System.Drawing.Size(378, 24);
            this.tms_UsersManagement.Text = "Users Management";
            this.tms_UsersManagement.Click += new System.EventHandler(this.Tms_UsersManagement_Click);
            // 
            // tms_TenantsManagement
            // 
            this.tms_TenantsManagement.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tms_TenantsManagement.Name = "tms_TenantsManagement";
            this.tms_TenantsManagement.Size = new System.Drawing.Size(378, 24);
            this.tms_TenantsManagement.Text = "Tenants Management";
            this.tms_TenantsManagement.Click += new System.EventHandler(this.Tms_TenantsManagement_Click);
            // 
            // tms_ContractsManagment
            // 
            this.tms_ContractsManagment.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tms_ContractsManagment.Name = "tms_ContractsManagment";
            this.tms_ContractsManagment.Size = new System.Drawing.Size(378, 24);
            this.tms_ContractsManagment.Text = "Contracts Management";
            this.tms_ContractsManagment.Click += new System.EventHandler(this.Tms_ContractsManagment_Click);
            // 
            // tms_OwnersManagement
            // 
            this.tms_OwnersManagement.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tms_OwnersManagement.Name = "tms_OwnersManagement";
            this.tms_OwnersManagement.Size = new System.Drawing.Size(378, 24);
            this.tms_OwnersManagement.Text = "Owners Management";
            this.tms_OwnersManagement.Click += new System.EventHandler(this.Tms_OwnersManagement_Click);
            // 
            // tms_AgentsManagement
            // 
            this.tms_AgentsManagement.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tms_AgentsManagement.Name = "tms_AgentsManagement";
            this.tms_AgentsManagement.Size = new System.Drawing.Size(378, 24);
            this.tms_AgentsManagement.Text = "Agents Management";
            this.tms_AgentsManagement.Click += new System.EventHandler(this.Tms_AgentsManagement_Click);
            // 
            // tms_CTRM
            // 
            this.tms_CTRM.ForeColor = System.Drawing.SystemColors.ControlText;
            this.tms_CTRM.Name = "tms_CTRM";
            this.tms_CTRM.Size = new System.Drawing.Size(378, 24);
            this.tms_CTRM.Text = "Contracts & Tenants  Reports Managment";
            this.tms_CTRM.Click += new System.EventHandler(this.Tms_Exit_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBox1.Image = global::MyRealEstateRentalSystem.Properties.Resources._1754713635193;
            this.pictureBox1.Location = new System.Drawing.Point(2, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(136, 129);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.SystemColors.Control;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(139, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(430, 36);
            this.label2.TabIndex = 5;
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tms_PORM
            // 
            this.tms_PORM.ForeColor = System.Drawing.SystemColors.ControlText;
            this.tms_PORM.Name = "tms_PORM";
            this.tms_PORM.Size = new System.Drawing.Size(378, 24);
            this.tms_PORM.Text = "Properties & Owners Reports Managment";
            // 
            // tms_Exit
            // 
            this.tms_Exit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.tms_Exit.Name = "tms_Exit";
            this.tms_Exit.Size = new System.Drawing.Size(378, 24);
            this.tms_Exit.Text = "Exit";
            this.tms_Exit.Click += new System.EventHandler(this.Tms_Exit_Click_1);
            // 
            // Main_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.BackgroundImage = global::MyRealEstateRentalSystem.Properties.Resources.IMG_20250809_073819__1_;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(689, 446);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.DoubleBuffered = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Main_Form";
            this.Text = "Main_Form";
            this.Load += new System.EventHandler(this.Main_Form_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem tms_PropertiesManagement;
        private System.Windows.Forms.ToolStripMenuItem tms_UsersManagement;
        private System.Windows.Forms.ToolStripMenuItem tms_TenantsManagement;
        private System.Windows.Forms.ToolStripMenuItem tms_ContractsManagment;
        private System.Windows.Forms.ToolStripMenuItem tms_OwnersManagement;
        private System.Windows.Forms.ToolStripMenuItem tms_AgentsManagement;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ToolStripMenuItem tms_CTRM;
        private System.Windows.Forms.ToolStripMenuItem tms_PORM;
        private System.Windows.Forms.ToolStripMenuItem tms_Exit;
    }
}