namespace MyRealEstateRentalSystem
{
    partial class OwnersForm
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
            this.dgv_Owner_info = new System.Windows.Forms.DataGridView();
            this.label9 = new System.Windows.Forms.Label();
            this.but_clear = new System.Windows.Forms.Button();
            this.but_delete = new System.Windows.Forms.Button();
            this.txb_Phone = new System.Windows.Forms.TextBox();
            this.txb_Personal_ID_num = new System.Windows.Forms.TextBox();
            this.txb_OwnerName = new System.Windows.Forms.TextBox();
            this.but_update = new System.Windows.Forms.Button();
            this.but_add = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.pnl_controls = new System.Windows.Forms.Panel();
            this.lb_OwnerID = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Owner_info)).BeginInit();
            this.pnl_controls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_back
            // 
            this.btn_back.Location = new System.Drawing.Point(350, 243);
            this.btn_back.Name = "btn_back";
            this.btn_back.Size = new System.Drawing.Size(73, 23);
            this.btn_back.TabIndex = 7;
            this.btn_back.Text = "Back ";
            this.btn_back.UseVisualStyleBackColor = true;
            this.btn_back.Click += new System.EventHandler(this.Btn_back_Click);
            // 
            // dgv_Owner_info
            // 
            this.dgv_Owner_info.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgv_Owner_info.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Owner_info.Location = new System.Drawing.Point(5, 290);
            this.dgv_Owner_info.Name = "dgv_Owner_info";
            this.dgv_Owner_info.Size = new System.Drawing.Size(422, 149);
            this.dgv_Owner_info.TabIndex = 55;
            this.dgv_Owner_info.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.Dgv_Owner_info_RowHeaderMouseClick);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(3, 269);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(230, 13);
            this.label9.TabIndex = 54;
            this.label9.Text = "Choose which owner you to update or delete :";
            // 
            // but_clear
            // 
            this.but_clear.Location = new System.Drawing.Point(267, 243);
            this.but_clear.Name = "but_clear";
            this.but_clear.Size = new System.Drawing.Size(62, 23);
            this.but_clear.TabIndex = 6;
            this.but_clear.Text = "Clear";
            this.but_clear.UseVisualStyleBackColor = true;
            this.but_clear.Click += new System.EventHandler(this.But_clear_Click);
            // 
            // but_delete
            // 
            this.but_delete.Location = new System.Drawing.Point(179, 243);
            this.but_delete.Name = "but_delete";
            this.but_delete.Size = new System.Drawing.Size(62, 23);
            this.but_delete.TabIndex = 5;
            this.but_delete.Text = "Delete";
            this.but_delete.UseVisualStyleBackColor = true;
            this.but_delete.Click += new System.EventHandler(this.But_delete_Click);
            // 
            // txb_Phone
            // 
            this.txb_Phone.Location = new System.Drawing.Point(5, 109);
            this.txb_Phone.Name = "txb_Phone";
            this.txb_Phone.Size = new System.Drawing.Size(305, 20);
            this.txb_Phone.TabIndex = 2;
            // 
            // txb_Personal_ID_num
            // 
            this.txb_Personal_ID_num.Location = new System.Drawing.Point(5, 76);
            this.txb_Personal_ID_num.Name = "txb_Personal_ID_num";
            this.txb_Personal_ID_num.Size = new System.Drawing.Size(305, 20);
            this.txb_Personal_ID_num.TabIndex = 1;
            // 
            // txb_OwnerName
            // 
            this.txb_OwnerName.Location = new System.Drawing.Point(6, 44);
            this.txb_OwnerName.Name = "txb_OwnerName";
            this.txb_OwnerName.Size = new System.Drawing.Size(305, 20);
            this.txb_OwnerName.TabIndex = 0;
            // 
            // but_update
            // 
            this.but_update.Location = new System.Drawing.Point(100, 243);
            this.but_update.Name = "but_update";
            this.but_update.Size = new System.Drawing.Size(62, 23);
            this.but_update.TabIndex = 4;
            this.but_update.Text = "Update";
            this.but_update.UseVisualStyleBackColor = true;
            this.but_update.Click += new System.EventHandler(this.But_update_Click);
            // 
            // but_add
            // 
            this.but_add.Location = new System.Drawing.Point(24, 243);
            this.but_add.Name = "but_add";
            this.but_add.Size = new System.Drawing.Size(62, 23);
            this.but_add.TabIndex = 3;
            this.but_add.Text = "Add";
            this.but_add.UseVisualStyleBackColor = true;
            this.but_add.Click += new System.EventHandler(this.But_add_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(121, 4);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(173, 19);
            this.label8.TabIndex = 48;
            this.label8.Text = "Owner Management";
            // 
            // pnl_controls
            // 
            this.pnl_controls.Controls.Add(this.txb_Phone);
            this.pnl_controls.Controls.Add(this.txb_Personal_ID_num);
            this.pnl_controls.Controls.Add(this.txb_OwnerName);
            this.pnl_controls.Controls.Add(this.lb_OwnerID);
            this.pnl_controls.Location = new System.Drawing.Point(95, 76);
            this.pnl_controls.Name = "pnl_controls";
            this.pnl_controls.Size = new System.Drawing.Size(332, 150);
            this.pnl_controls.TabIndex = 49;
            // 
            // lb_OwnerID
            // 
            this.lb_OwnerID.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lb_OwnerID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_OwnerID.Location = new System.Drawing.Point(9, 11);
            this.lb_OwnerID.Name = "lb_OwnerID";
            this.lb_OwnerID.Size = new System.Drawing.Size(301, 18);
            this.lb_OwnerID.TabIndex = 9;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(0, 53);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(137, 16);
            this.label7.TabIndex = 47;
            this.label7.Text = "Owner information :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(18, 186);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 13);
            this.label5.TabIndex = 46;
            this.label5.Text = "PhoneNumber :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(0, 155);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 13);
            this.label3.TabIndex = 45;
            this.label3.Text = "Personal_ID_num :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(39, 121);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 13);
            this.label2.TabIndex = 44;
            this.label2.Text = "Full name :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(42, 88);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 43;
            this.label1.Text = "OwnerID :";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::MyRealEstateRentalSystem.Properties.Resources.SmartSelect_20250809_073153_Google;
            this.pictureBox1.Location = new System.Drawing.Point(376, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(64, 57);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 56;
            this.pictureBox1.TabStop = false;
            // 
            // OwnersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::MyRealEstateRentalSystem.Properties.Resources.SmartSelect_20250809_073153_Google;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(441, 463);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btn_back);
            this.Controls.Add(this.dgv_Owner_info);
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
            this.Name = "OwnersForm";
            this.Text = "OwnersForm";
            this.Load += new System.EventHandler(this.OwnersForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Owner_info)).EndInit();
            this.pnl_controls.ResumeLayout(false);
            this.pnl_controls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_back;
        private System.Windows.Forms.DataGridView dgv_Owner_info;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button but_clear;
        private System.Windows.Forms.Button but_delete;
        private System.Windows.Forms.TextBox txb_Phone;
        private System.Windows.Forms.TextBox txb_Personal_ID_num;
        private System.Windows.Forms.TextBox txb_OwnerName;
        private System.Windows.Forms.Button but_update;
        private System.Windows.Forms.Button but_add;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel pnl_controls;
        private System.Windows.Forms.Label lb_OwnerID;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}