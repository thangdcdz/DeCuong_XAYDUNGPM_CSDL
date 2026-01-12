namespace De5
{
    partial class Form1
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
            this.txtMa = new System.Windows.Forms.TextBox();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.cmbDonViTinh = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dgvDSHH = new System.Windows.Forms.DataGridView();
            this.txtTKma = new System.Windows.Forms.TextBox();
            this.txtTKten = new System.Windows.Forms.TextBox();
            this.ckbTKma = new System.Windows.Forms.CheckBox();
            this.ckbTKten = new System.Windows.Forms.CheckBox();
            this.btnTKiem = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDSHH)).BeginInit();
            this.SuspendLayout();
            // 
            // txtMa
            // 
            this.txtMa.Location = new System.Drawing.Point(95, 44);
            this.txtMa.Name = "txtMa";
            this.txtMa.Size = new System.Drawing.Size(100, 20);
            this.txtMa.TabIndex = 0;
            // 
            // txtTen
            // 
            this.txtTen.Location = new System.Drawing.Point(95, 81);
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new System.Drawing.Size(100, 20);
            this.txtTen.TabIndex = 0;
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Location = new System.Drawing.Point(96, 156);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(100, 20);
            this.txtGhiChu.TabIndex = 0;
            // 
            // cmbDonViTinh
            // 
            this.cmbDonViTinh.FormattingEnabled = true;
            this.cmbDonViTinh.Location = new System.Drawing.Point(95, 120);
            this.cmbDonViTinh.Name = "cmbDonViTinh";
            this.cmbDonViTinh.Size = new System.Drawing.Size(121, 21);
            this.cmbDonViTinh.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Mã hàng hoá:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 81);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Tên hàng hoá:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 123);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Đơn vị tính:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 163);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Ghi chú:";
            // 
            // dgvDSHH
            // 
            this.dgvDSHH.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDSHH.Location = new System.Drawing.Point(246, 38);
            this.dgvDSHH.Name = "dgvDSHH";
            this.dgvDSHH.Size = new System.Drawing.Size(509, 150);
            this.dgvDSHH.TabIndex = 3;
            this.dgvDSHH.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDSHH_RowEnter);
            // 
            // txtTKma
            // 
            this.txtTKma.Location = new System.Drawing.Point(131, 10);
            this.txtTKma.Name = "txtTKma";
            this.txtTKma.Size = new System.Drawing.Size(100, 20);
            this.txtTKma.TabIndex = 4;
            // 
            // txtTKten
            // 
            this.txtTKten.Location = new System.Drawing.Point(365, 11);
            this.txtTKten.Name = "txtTKten";
            this.txtTKten.Size = new System.Drawing.Size(100, 20);
            this.txtTKten.TabIndex = 5;
            // 
            // ckbTKma
            // 
            this.ckbTKma.AutoSize = true;
            this.ckbTKma.Location = new System.Drawing.Point(13, 13);
            this.ckbTKma.Name = "ckbTKma";
            this.ckbTKma.Size = new System.Drawing.Size(112, 17);
            this.ckbTKma.TabIndex = 6;
            this.ckbTKma.Text = "Tìm kiếm theo mã:";
            this.ckbTKma.UseVisualStyleBackColor = true;
            // 
            // ckbTKten
            // 
            this.ckbTKten.AutoSize = true;
            this.ckbTKten.Location = new System.Drawing.Point(246, 13);
            this.ckbTKten.Name = "ckbTKten";
            this.ckbTKten.Size = new System.Drawing.Size(113, 17);
            this.ckbTKten.TabIndex = 6;
            this.ckbTKten.Text = "Tìm kiếm theo tên:";
            this.ckbTKten.UseVisualStyleBackColor = true;
            // 
            // btnTKiem
            // 
            this.btnTKiem.Location = new System.Drawing.Point(483, 9);
            this.btnTKiem.Name = "btnTKiem";
            this.btnTKiem.Size = new System.Drawing.Size(75, 23);
            this.btnTKiem.TabIndex = 7;
            this.btnTKiem.Text = "Tìm kiếm";
            this.btnTKiem.UseVisualStyleBackColor = true;
            this.btnTKiem.Click += new System.EventHandler(this.btnTKiem_Click);
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(17, 205);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(75, 23);
            this.btnThem.TabIndex = 7;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(105, 205);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(75, 23);
            this.btnSua.TabIndex = 7;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(197, 205);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(75, 23);
            this.btnXoa.TabIndex = 7;
            this.btnXoa.Text = "Xoá";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(767, 259);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnTKiem);
            this.Controls.Add(this.ckbTKten);
            this.Controls.Add(this.ckbTKma);
            this.Controls.Add(this.txtTKten);
            this.Controls.Add(this.txtTKma);
            this.Controls.Add(this.dgvDSHH);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbDonViTinh);
            this.Controls.Add(this.txtGhiChu);
            this.Controls.Add(this.txtTen);
            this.Controls.Add(this.txtMa);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDSHH)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtMa;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.ComboBox cmbDonViTinh;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dgvDSHH;
        private System.Windows.Forms.TextBox txtTKma;
        private System.Windows.Forms.TextBox txtTKten;
        private System.Windows.Forms.CheckBox ckbTKma;
        private System.Windows.Forms.CheckBox ckbTKten;
        private System.Windows.Forms.Button btnTKiem;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
    }
}

