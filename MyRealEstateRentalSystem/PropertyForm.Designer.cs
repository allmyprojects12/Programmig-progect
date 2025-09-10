namespace MyRealEstateRentalSystem
{
    partial class PropertyForm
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
            this.dgv_Property_info = new System.Windows.Forms.DataGridView();
            this.label9 = new System.Windows.Forms.Label();
            this.but_clear = new System.Windows.Forms.Button();
            this.but_delete = new System.Windows.Forms.Button();
            this.but_update = new System.Windows.Forms.Button();
            this.but_add = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnl_controls = new System.Windows.Forms.Panel();
            this.comboOwner = new System.Windows.Forms.ComboBox();
            this.txb_MonthlyRent = new System.Windows.Forms.TextBox();
            this.combo_status = new System.Windows.Forms.ComboBox();
            this.txb_Description = new System.Windows.Forms.TextBox();
            this.txb_Address = new System.Windows.Forms.TextBox();
            this.txb_Type = new System.Windows.Forms.TextBox();
            this.lb_PropertyID = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Property_info)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.pnl_controls.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_back
            // 
            this.btn_back.Location = new System.Drawing.Point(380, 272);
            this.btn_back.Name = "btn_back";
            this.btn_back.Size = new System.Drawing.Size(74, 23);
            this.btn_back.TabIndex = 5;
            this.btn_back.Text = "Back";
            this.btn_back.UseVisualStyleBackColor = true;
            this.btn_back.Click += new System.EventHandler(this.Btn_back_Click);
            // 
            // dgv_Property_info
            // 
            this.dgv_Property_info.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgv_Property_info.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Property_info.Location = new System.Drawing.Point(7, 314);
            this.dgv_Property_info.Name = "dgv_Property_info";
            this.dgv_Property_info.Size = new System.Drawing.Size(471, 149);
            this.dgv_Property_info.TabIndex = 41;
            this.dgv_Property_info.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.Dgv_Property_info_RowHeaderMouseClick);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(7, 298);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(221, 13);
            this.label9.TabIndex = 40;
            this.label9.Text = "Choose which user you to update or delete :";
            // 
            // but_clear
            // 
            this.but_clear.Location = new System.Drawing.Point(294, 272);
            this.but_clear.Name = "but_clear";
            this.but_clear.Size = new System.Drawing.Size(62, 23);
            this.but_clear.TabIndex = 4;
            this.but_clear.Text = "Clear";
            this.but_clear.UseVisualStyleBackColor = true;
            this.but_clear.Click += new System.EventHandler(this.But_clear_Click);
            // 
            // but_delete
            // 
            this.but_delete.Location = new System.Drawing.Point(204, 272);
            this.but_delete.Name = "but_delete";
            this.but_delete.Size = new System.Drawing.Size(62, 23);
            this.but_delete.TabIndex = 3;
            this.but_delete.Text = "Delete";
            this.but_delete.UseVisualStyleBackColor = true;
            this.but_delete.Click += new System.EventHandler(this.But_delete_Click);
            // 
            // but_update
            // 
            this.but_update.Location = new System.Drawing.Point(121, 272);
            this.but_update.Name = "but_update";
            this.but_update.Size = new System.Drawing.Size(62, 23);
            this.but_update.TabIndex = 2;
            this.but_update.Text = "Update";
            this.but_update.UseVisualStyleBackColor = true;
            this.but_update.Click += new System.EventHandler(this.But_update_Click);
            // 
            // but_add
            // 
            this.but_add.Location = new System.Drawing.Point(38, 271);
            this.but_add.Name = "but_add";
            this.but_add.Size = new System.Drawing.Size(62, 23);
            this.but_add.TabIndex = 1;
            this.but_add.Text = "Add";
            this.but_add.UseVisualStyleBackColor = true;
            this.but_add.Click += new System.EventHandler(this.But_add_Click);
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(7, 2);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(471, 23);
            this.label8.TabIndex = 34;
            this.label8.Text = "Property Management";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.label7.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(-4, 57);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(104, 17);
            this.label7.TabIndex = 33;
            this.label7.Text = " Property info :";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::MyRealEstateRentalSystem.Properties.Resources.SmartSelect_20250809_073153_Google;
            this.pictureBox1.Location = new System.Drawing.Point(412, 1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(64, 57);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 46;
            this.pictureBox1.TabStop = false;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Yu Gothic", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(27, 107);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 12);
            this.label4.TabIndex = 62;
            this.label4.Text = "OwnerID :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Yu Gothic", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(39, 237);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(39, 12);
            this.label6.TabIndex = 61;
            this.label6.Text = "Status :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Yu Gothic", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(7, 214);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(71, 12);
            this.label10.TabIndex = 60;
            this.label10.Text = "Monthly Rent :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Yu Gothic", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(13, 186);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 12);
            this.label5.TabIndex = 59;
            this.label5.Text = "Description :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Yu Gothic", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(31, 161);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 12);
            this.label3.TabIndex = 58;
            this.label3.Text = "Address :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Yu Gothic", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(5, 134);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 12);
            this.label2.TabIndex = 57;
            this.label2.Text = "Property Type :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Yu Gothic", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(14, 82);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 12);
            this.label1.TabIndex = 56;
            this.label1.Text = "Property ID :";
            // 
            // pnl_controls
            // 
            this.pnl_controls.BackgroundImage = global::MyRealEstateRentalSystem.Properties.Resources.SmartSelect_20250809_073153_Google;
            this.pnl_controls.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pnl_controls.Controls.Add(this.comboOwner);
            this.pnl_controls.Controls.Add(this.txb_MonthlyRent);
            this.pnl_controls.Controls.Add(this.combo_status);
            this.pnl_controls.Controls.Add(this.txb_Description);
            this.pnl_controls.Controls.Add(this.txb_Address);
            this.pnl_controls.Controls.Add(this.txb_Type);
            this.pnl_controls.Controls.Add(this.lb_PropertyID);
            this.pnl_controls.Location = new System.Drawing.Point(81, 75);
            this.pnl_controls.Name = "pnl_controls";
            this.pnl_controls.Size = new System.Drawing.Size(385, 190);
            this.pnl_controls.TabIndex = 63;
            // 
            // comboOwner
            // 
            this.comboOwner.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.comboOwner.FormattingEnabled = true;
            this.comboOwner.Location = new System.Drawing.Point(3, 27);
            this.comboOwner.Name = "comboOwner";
            this.comboOwner.Size = new System.Drawing.Size(369, 21);
            this.comboOwner.TabIndex = 0;
            // 
            // txb_MonthlyRent
            // 
            this.txb_MonthlyRent.Location = new System.Drawing.Point(3, 134);
            this.txb_MonthlyRent.Name = "txb_MonthlyRent";
            this.txb_MonthlyRent.Size = new System.Drawing.Size(369, 20);
            this.txb_MonthlyRent.TabIndex = 4;
            // 
            // combo_status
            // 
            this.combo_status.FormattingEnabled = true;
            this.combo_status.Location = new System.Drawing.Point(3, 159);
            this.combo_status.Name = "combo_status";
            this.combo_status.Size = new System.Drawing.Size(369, 21);
            this.combo_status.TabIndex = 5;
            // 
            // txb_Description
            // 
            this.txb_Description.Location = new System.Drawing.Point(3, 107);
            this.txb_Description.Multiline = true;
            this.txb_Description.Name = "txb_Description";
            this.txb_Description.Size = new System.Drawing.Size(369, 20);
            this.txb_Description.TabIndex = 3;
            // 
            // txb_Address
            // 
            this.txb_Address.Location = new System.Drawing.Point(3, 82);
            this.txb_Address.Name = "txb_Address";
            this.txb_Address.Size = new System.Drawing.Size(369, 20);
            this.txb_Address.TabIndex = 2;
            // 
            // txb_Type
            // 
            this.txb_Type.Location = new System.Drawing.Point(3, 54);
            this.txb_Type.Name = "txb_Type";
            this.txb_Type.Size = new System.Drawing.Size(369, 20);
            this.txb_Type.TabIndex = 1;
            // 
            // lb_PropertyID
            // 
            this.lb_PropertyID.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lb_PropertyID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_PropertyID.Location = new System.Drawing.Point(3, 4);
            this.lb_PropertyID.Name = "lb_PropertyID";
            this.lb_PropertyID.Size = new System.Drawing.Size(369, 18);
            this.lb_PropertyID.TabIndex = 9;
            // 
            // PropertyForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::MyRealEstateRentalSystem.Properties.Resources.SmartSelect_20250809_073153_Google;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(486, 483);
            this.Controls.Add(this.pnl_controls);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btn_back);
            this.Controls.Add(this.dgv_Property_info);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.but_clear);
            this.Controls.Add(this.but_delete);
            this.Controls.Add(this.but_update);
            this.Controls.Add(this.but_add);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.DoubleBuffered = true;
            this.Name = "PropertyForm";
            this.Text = "PropertyForm";
            this.Load += new System.EventHandler(this.PropertyForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Property_info)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.pnl_controls.ResumeLayout(false);
            this.pnl_controls.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_back;
        private System.Windows.Forms.DataGridView dgv_Property_info;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button but_clear;
        private System.Windows.Forms.Button but_delete;
        private System.Windows.Forms.Button but_update;
        private System.Windows.Forms.Button but_add;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Panel pnl_controls;
        private System.Windows.Forms.ComboBox comboOwner;
        private System.Windows.Forms.TextBox txb_MonthlyRent;
        private System.Windows.Forms.ComboBox combo_status;
        private System.Windows.Forms.TextBox txb_Description;
        private System.Windows.Forms.TextBox txb_Address;
        private System.Windows.Forms.TextBox txb_Type;
        private System.Windows.Forms.Label lb_PropertyID;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}