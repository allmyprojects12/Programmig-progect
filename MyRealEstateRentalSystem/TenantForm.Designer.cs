namespace MyRealEstateRentalSystem
{
    partial class TenantForm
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
            this.components = new System.ComponentModel.Container();
            this.btn_back = new System.Windows.Forms.Button();
            this.txb_phone = new System.Windows.Forms.TextBox();
            this.txb_Full_name = new System.Windows.Forms.TextBox();
            this.lb_TenantID = new System.Windows.Forms.Label();
            this.dgv_Tenant_info = new System.Windows.Forms.DataGridView();
            this.label9 = new System.Windows.Forms.Label();
            this.but_clear = new System.Windows.Forms.Button();
            this.but_delete = new System.Windows.Forms.Button();
            this.but_update = new System.Windows.Forms.Button();
            this.but_add = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.pnl_controls = new System.Windows.Forms.Panel();
            this.txb_personal_idnumber = new System.Windows.Forms.MaskedTextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Tenant_info)).BeginInit();
            this.pnl_controls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_back
            // 
            this.btn_back.Location = new System.Drawing.Point(277, 250);
            this.btn_back.Name = "btn_back";
            this.btn_back.Size = new System.Drawing.Size(110, 23);
            this.btn_back.TabIndex = 42;
            this.btn_back.Text = "Back to MainForm";
            this.btn_back.UseVisualStyleBackColor = true;
            this.btn_back.Click += new System.EventHandler(this.Btn_back_Click);
            // 
            // txb_phone
            // 
            this.txb_phone.Location = new System.Drawing.Point(4, 109);
            this.txb_phone.Name = "txb_phone";
            this.txb_phone.Size = new System.Drawing.Size(306, 20);
            this.txb_phone.TabIndex = 14;
            this.txb_phone.TextChanged += new System.EventHandler(this.Txb_phone_TextChanged);
            this.txb_phone.Validating += new System.ComponentModel.CancelEventHandler(this.phone_validating);
            // 
            // txb_Full_name
            // 
            this.txb_Full_name.Location = new System.Drawing.Point(4, 41);
            this.txb_Full_name.Name = "txb_Full_name";
            this.txb_Full_name.Size = new System.Drawing.Size(306, 20);
            this.txb_Full_name.TabIndex = 10;
            this.txb_Full_name.Validating += new System.ComponentModel.CancelEventHandler(this.Txb_FullName_validating);
            // 
            // lb_TenantID
            // 
            this.lb_TenantID.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lb_TenantID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_TenantID.Location = new System.Drawing.Point(7, 11);
            this.lb_TenantID.Name = "lb_TenantID";
            this.lb_TenantID.Size = new System.Drawing.Size(303, 18);
            this.lb_TenantID.TabIndex = 9;
            this.lb_TenantID.Click += new System.EventHandler(this.Lb_TenantID_Click);
            // 
            // dgv_Tenant_info
            // 
            this.dgv_Tenant_info.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgv_Tenant_info.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Tenant_info.Location = new System.Drawing.Point(15, 293);
            this.dgv_Tenant_info.Name = "dgv_Tenant_info";
            this.dgv_Tenant_info.Size = new System.Drawing.Size(432, 149);
            this.dgv_Tenant_info.TabIndex = 41;
            this.dgv_Tenant_info.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.Dgv_Tenant_info_RowHeaderMouseClick);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(13, 276);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(221, 13);
            this.label9.TabIndex = 40;
            this.label9.Text = "Choose which user you to update or delete :";
            // 
            // but_clear
            // 
            this.but_clear.Location = new System.Drawing.Point(210, 250);
            this.but_clear.Name = "but_clear";
            this.but_clear.Size = new System.Drawing.Size(62, 23);
            this.but_clear.TabIndex = 39;
            this.but_clear.Text = "Clear";
            this.but_clear.UseVisualStyleBackColor = true;
            this.but_clear.Click += new System.EventHandler(this.But_clear_Click);
            // 
            // but_delete
            // 
            this.but_delete.Location = new System.Drawing.Point(144, 250);
            this.but_delete.Name = "but_delete";
            this.but_delete.Size = new System.Drawing.Size(62, 23);
            this.but_delete.TabIndex = 38;
            this.but_delete.Text = "Delete";
            this.but_delete.UseVisualStyleBackColor = true;
            this.but_delete.Click += new System.EventHandler(this.But_delete_Click);
            // 
            // but_update
            // 
            this.but_update.Location = new System.Drawing.Point(78, 250);
            this.but_update.Name = "but_update";
            this.but_update.Size = new System.Drawing.Size(62, 23);
            this.but_update.TabIndex = 37;
            this.but_update.Text = "Update";
            this.but_update.UseVisualStyleBackColor = true;
            this.but_update.Click += new System.EventHandler(this.But_update_Click);
            // 
            // but_add
            // 
            this.but_add.Location = new System.Drawing.Point(8, 250);
            this.but_add.Name = "but_add";
            this.but_add.Size = new System.Drawing.Size(62, 23);
            this.but_add.TabIndex = 36;
            this.but_add.Text = "Add";
            this.but_add.UseVisualStyleBackColor = true;
            this.but_add.Click += new System.EventHandler(this.But_add_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(119, 4);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(185, 19);
            this.label8.TabIndex = 34;
            this.label8.Text = "Tentant Management";
            // 
            // pnl_controls
            // 
            this.pnl_controls.BackgroundImage = global::MyRealEstateRentalSystem.Properties.Resources.SmartSelect_20250809_073153_Google;
            this.pnl_controls.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pnl_controls.Controls.Add(this.txb_personal_idnumber);
            this.pnl_controls.Controls.Add(this.txb_phone);
            this.pnl_controls.Controls.Add(this.txb_Full_name);
            this.pnl_controls.Controls.Add(this.lb_TenantID);
            this.pnl_controls.Location = new System.Drawing.Point(112, 88);
            this.pnl_controls.Name = "pnl_controls";
            this.pnl_controls.Size = new System.Drawing.Size(326, 143);
            this.pnl_controls.TabIndex = 35;
            // 
            // txb_personal_idnumber
            // 
            this.txb_personal_idnumber.Location = new System.Drawing.Point(4, 72);
            this.txb_personal_idnumber.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txb_personal_idnumber.Name = "txb_personal_idnumber";
            this.txb_personal_idnumber.Size = new System.Drawing.Size(306, 20);
            this.txb_personal_idnumber.TabIndex = 13;
            this.txb_personal_idnumber.Validating += new System.ComponentModel.CancelEventHandler(this.personal_idnumber_validating);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(4, 54);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(146, 16);
            this.label7.TabIndex = 33;
            this.label7.Text = "Tentant information :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(50, 199);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(44, 13);
            this.label5.TabIndex = 32;
            this.label5.Text = "Phone :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(5, 163);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(109, 13);
            this.label3.TabIndex = 31;
            this.label3.Text = "Personal_IDNumber :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(38, 128);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 13);
            this.label2.TabIndex = 30;
            this.label2.Text = "FullName :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(37, 96);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 13);
            this.label1.TabIndex = 29;
            this.label1.Text = "TenantID :";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::MyRealEstateRentalSystem.Properties.Resources.SmartSelect_20250809_073153_Google;
            this.pictureBox1.Location = new System.Drawing.Point(388, 1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(64, 57);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 43;
            this.pictureBox1.TabStop = false;
            // 
            // TenantForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::MyRealEstateRentalSystem.Properties.Resources.SmartSelect_20250809_073153_Google;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(454, 469);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btn_back);
            this.Controls.Add(this.dgv_Tenant_info);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.but_clear);
            this.Controls.Add(this.but_delete);
            this.Controls.Add(this.but_update);
            this.Controls.Add(this.but_add);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.pnl_controls);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "TenantForm";
            this.Text = "Tenant";
            this.Load += new System.EventHandler(this.TenantForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Tenant_info)).EndInit();
            this.pnl_controls.ResumeLayout(false);
            this.pnl_controls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_back;
        private System.Windows.Forms.TextBox txb_phone;
        private System.Windows.Forms.TextBox txb_Full_name;
        private System.Windows.Forms.Label lb_TenantID;
        private System.Windows.Forms.DataGridView dgv_Tenant_info;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button but_clear;
        private System.Windows.Forms.Button but_delete;
        private System.Windows.Forms.Button but_update;
        private System.Windows.Forms.Button but_add;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel pnl_controls;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.MaskedTextBox txb_personal_idnumber;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}