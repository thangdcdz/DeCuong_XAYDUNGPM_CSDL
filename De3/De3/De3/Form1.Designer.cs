namespace De3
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
            this.txtTKma = new System.Windows.Forms.TextBox();
            this.txtTkten = new System.Windows.Forms.TextBox();
            this.txtMa = new System.Windows.Forms.TextBox();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.ckbTKma = new System.Windows.Forms.CheckBox();
            this.ckbTKten = new System.Windows.Forms.CheckBox();
            this.btnTKiem = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.dgvDSNN = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDSNN)).BeginInit();
            this.SuspendLayout();
            // 
            // txtTKma
            // 
            this.txtTKma.Location = new System.Drawing.Point(150, 20);
            this.txtTKma.Name = "txtTKma";
            this.txtTKma.Size = new System.Drawing.Size(100, 20);
            this.txtTKma.TabIndex = 0;
            // 
            // txtTkten
            // 
            this.txtTkten.Location = new System.Drawing.Point(377, 21);
            this.txtTkten.Name = "txtTkten";
            this.txtTkten.Size = new System.Drawing.Size(100, 20);
            this.txtTkten.TabIndex = 0;
            // 
            // txtMa
            // 
            this.txtMa.Location = new System.Drawing.Point(117, 55);
            this.txtMa.Name = "txtMa";
            this.txtMa.Size = new System.Drawing.Size(100, 20);
            this.txtMa.TabIndex = 0;
            // 
            // txtTen
            // 
            this.txtTen.Location = new System.Drawing.Point(114, 88);
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new System.Drawing.Size(100, 20);
            this.txtTen.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Mã ngoại ngữ:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(26, 88);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tên ngoại ngữ:";
            // 
            // ckbTKma
            // 
            this.ckbTKma.AutoSize = true;
            this.ckbTKma.Location = new System.Drawing.Point(32, 23);
            this.ckbTKma.Name = "ckbTKma";
            this.ckbTKma.Size = new System.Drawing.Size(112, 17);
            this.ckbTKma.TabIndex = 2;
            this.ckbTKma.Text = "Tìm kiếm theo mã:";
            this.ckbTKma.UseVisualStyleBackColor = true;
            // 
            // ckbTKten
            // 
            this.ckbTKten.AutoSize = true;
            this.ckbTKten.Location = new System.Drawing.Point(258, 23);
            this.ckbTKten.Name = "ckbTKten";
            this.ckbTKten.Size = new System.Drawing.Size(113, 17);
            this.ckbTKten.TabIndex = 2;
            this.ckbTKten.Text = "Tìm kiếm theo tên:";
            this.ckbTKten.UseVisualStyleBackColor = true;
            // 
            // btnTKiem
            // 
            this.btnTKiem.Location = new System.Drawing.Point(497, 23);
            this.btnTKiem.Name = "btnTKiem";
            this.btnTKiem.Size = new System.Drawing.Size(75, 23);
            this.btnTKiem.TabIndex = 3;
            this.btnTKiem.Text = "Tìm kiếm";
            this.btnTKiem.UseVisualStyleBackColor = true;
            this.btnTKiem.Click += new System.EventHandler(this.btnTKiem_Click);
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(29, 135);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(75, 23);
            this.btnThem.TabIndex = 3;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(125, 135);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(75, 23);
            this.btnSua.TabIndex = 3;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(222, 135);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(75, 23);
            this.btnXoa.TabIndex = 3;
            this.btnXoa.Text = "Xoá";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // dgvDSNN
            // 
            this.dgvDSNN.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDSNN.Location = new System.Drawing.Point(303, 52);
            this.dgvDSNN.Name = "dgvDSNN";
            this.dgvDSNN.Size = new System.Drawing.Size(269, 150);
            this.dgvDSNN.TabIndex = 4;
            this.dgvDSNN.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDSNN_RowEnter);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(592, 248);
            this.Controls.Add(this.dgvDSNN);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnTKiem);
            this.Controls.Add(this.ckbTKten);
            this.Controls.Add(this.ckbTKma);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtTen);
            this.Controls.Add(this.txtMa);
            this.Controls.Add(this.txtTkten);
            this.Controls.Add(this.txtTKma);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDSNN)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtTKma;
        private System.Windows.Forms.TextBox txtTkten;
        private System.Windows.Forms.TextBox txtMa;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox ckbTKma;
        private System.Windows.Forms.CheckBox ckbTKten;
        private System.Windows.Forms.Button btnTKiem;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.DataGridView dgvDSNN;
    }
}

