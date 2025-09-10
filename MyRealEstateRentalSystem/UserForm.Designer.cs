namespace MyRealEstateRentalSystem
{
    partial class UserForm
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
            this.dgv_user_info = new System.Windows.Forms.DataGridView();
            this.label9 = new System.Windows.Forms.Label();
            this.but_clear = new System.Windows.Forms.Button();
            this.but_delete = new System.Windows.Forms.Button();
            this.but_update = new System.Windows.Forms.Button();
            this.but_add = new System.Windows.Forms.Button();
            this.txb_Role = new System.Windows.Forms.TextBox();
            this.txb_pass = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txb_user_name = new System.Windows.Forms.TextBox();
            this.lb_id = new System.Windows.Forms.Label();
            this.pnl_controls = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_back = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_user_info)).BeginInit();
            this.pnl_controls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_user_info
            // 
            this.dgv_user_info.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgv_user_info.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_user_info.Location = new System.Drawing.Point(9, 289);
            this.dgv_user_info.Name = "dgv_user_info";
            this.dgv_user_info.Size = new System.Drawing.Size(387, 149);
            this.dgv_user_info.TabIndex = 27;
            this.dgv_user_info.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.Dgv_user_info_RowHeaderMouseClick);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(1, 269);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(221, 13);
            this.label9.TabIndex = 26;
            this.label9.Text = "Choose which user you to update or delete :";
            // 
            // but_clear
            // 
            this.but_clear.Location = new System.Drawing.Point(230, 243);
            this.but_clear.Name = "but_clear";
            this.but_clear.Size = new System.Drawing.Size(62, 23);
            this.but_clear.TabIndex = 4;
            this.but_clear.Text = "Clear";
            this.but_clear.UseVisualStyleBackColor = true;
            this.but_clear.Click += new System.EventHandler(this.But_clear_Click);
            // 
            // but_delete
            // 
            this.but_delete.Location = new System.Drawing.Point(159, 243);
            this.but_delete.Name = "but_delete";
            this.but_delete.Size = new System.Drawing.Size(62, 23);
            this.but_delete.TabIndex = 3;
            this.but_delete.Text = "Delete";
            this.but_delete.UseVisualStyleBackColor = true;
            this.but_delete.Click += new System.EventHandler(this.But_delete_Click);
            // 
            // but_update
            // 
            this.but_update.Location = new System.Drawing.Point(81, 243);
            this.but_update.Name = "but_update";
            this.but_update.Size = new System.Drawing.Size(62, 23);
            this.but_update.TabIndex = 2;
            this.but_update.Text = "Update";
            this.but_update.UseVisualStyleBackColor = true;
            this.but_update.Click += new System.EventHandler(this.But_update_Click);
            // 
            // but_add
            // 
            this.but_add.Location = new System.Drawing.Point(10, 243);
            this.but_add.Name = "but_add";
            this.but_add.Size = new System.Drawing.Size(62, 23);
            this.but_add.TabIndex = 1;
            this.but_add.Text = "Add";
            this.but_add.UseVisualStyleBackColor = true;
            this.but_add.Click += new System.EventHandler(this.But_add_Click);
            // 
            // txb_Role
            // 
            this.txb_Role.Location = new System.Drawing.Point(4, 109);
            this.txb_Role.Name = "txb_Role";
            this.txb_Role.Size = new System.Drawing.Size(297, 20);
            this.txb_Role.TabIndex = 2;
            this.txb_Role.Validating += new System.ComponentModel.CancelEventHandler(this.txbRole_Validating);
            // 
            // txb_pass
            // 
            this.txb_pass.Location = new System.Drawing.Point(4, 76);
            this.txb_pass.Name = "txb_pass";
            this.txb_pass.Size = new System.Drawing.Size(297, 20);
            this.txb_pass.TabIndex = 1;
            this.txb_pass.Validating += new System.ComponentModel.CancelEventHandler(this.txbPass_Validating);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(127, 6);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(157, 19);
            this.label8.TabIndex = 20;
            this.label8.Text = "User Management";
            // 
            // txb_user_name
            // 
            this.txb_user_name.Location = new System.Drawing.Point(5, 41);
            this.txb_user_name.Name = "txb_user_name";
            this.txb_user_name.Size = new System.Drawing.Size(297, 20);
            this.txb_user_name.TabIndex = 0;
            this.txb_user_name.Validating += new System.ComponentModel.CancelEventHandler(this.txbUsername_Validating);
            // 
            // lb_id
            // 
            this.lb_id.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lb_id.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_id.Location = new System.Drawing.Point(7, 11);
            this.lb_id.Name = "lb_id";
            this.lb_id.Size = new System.Drawing.Size(294, 18);
            this.lb_id.TabIndex = 9;
            // 
            // pnl_controls
            // 
            this.pnl_controls.Controls.Add(this.txb_Role);
            this.pnl_controls.Controls.Add(this.txb_pass);
            this.pnl_controls.Controls.Add(this.txb_user_name);
            this.pnl_controls.Controls.Add(this.lb_id);
            this.pnl_controls.Location = new System.Drawing.Point(77, 77);
            this.pnl_controls.Name = "pnl_controls";
            this.pnl_controls.Size = new System.Drawing.Size(319, 150);
            this.pnl_controls.TabIndex = 0;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(6, 50);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(124, 16);
            this.label7.TabIndex = 19;
            this.label7.Text = "User information :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(33, 188);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(35, 13);
            this.label5.TabIndex = 18;
            this.label5.Text = "Role :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(19, 156);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 13);
            this.label3.TabIndex = 17;
            this.label3.Text = "Password :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 121);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 13);
            this.label2.TabIndex = 16;
            this.label2.Text = "User name :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(26, 88);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 13);
            this.label1.TabIndex = 15;
            this.label1.Text = "User ID :";
            // 
            // btn_back
            // 
            this.btn_back.Location = new System.Drawing.Point(295, 243);
            this.btn_back.Name = "btn_back";
            this.btn_back.Size = new System.Drawing.Size(101, 23);
            this.btn_back.TabIndex = 5;
            this.btn_back.Text = "Back to MainForm";
            this.btn_back.UseVisualStyleBackColor = true;
            this.btn_back.Click += new System.EventHandler(this.Btn_back_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::MyRealEstateRentalSystem.Properties.Resources.SmartSelect_20250809_073153_Google;
            this.pictureBox1.Location = new System.Drawing.Point(346, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(64, 57);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 29;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.PictureBox1_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // UserForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::MyRealEstateRentalSystem.Properties.Resources.SmartSelect_20250809_073153_Google;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(412, 450);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btn_back);
            this.Controls.Add(this.dgv_user_info);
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
            this.Name = "UserForm";
            this.Text = "UserForm";
            this.Load += new System.EventHandler(this.UserForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_user_info)).EndInit();
            this.pnl_controls.ResumeLayout(false);
            this.pnl_controls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_user_info;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button but_clear;
        private System.Windows.Forms.Button but_delete;
        private System.Windows.Forms.Button but_update;
        private System.Windows.Forms.Button but_add;
        private System.Windows.Forms.TextBox txb_Role;
        private System.Windows.Forms.TextBox txb_pass;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txb_user_name;
        private System.Windows.Forms.Label lb_id;
        private System.Windows.Forms.Panel pnl_controls;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_back;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}