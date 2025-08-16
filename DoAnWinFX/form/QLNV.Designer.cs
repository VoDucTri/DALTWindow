namespace DoAnWinFX.form
{
    partial class QLNV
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QLNV));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dvg1 = new System.Windows.Forms.DataGridView();
            this.manhanvien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tennhanvien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.taikhoan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.matkhau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sdt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gioitinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Ca = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.xuongquyen = new System.Windows.Forms.DataGridViewButtonColumn();
            this.btnthem = new System.Windows.Forms.Button();
            this.btnsua = new System.Windows.Forms.Button();
            this.btnxoa = new System.Windows.Forms.Button();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.ccbca = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.Rnu = new System.Windows.Forms.RadioButton();
            this.Rnam = new System.Windows.Forms.RadioButton();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtsdt = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtmatkhau = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txttaikhoan = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txthovaten = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtmnv = new System.Windows.Forms.TextBox();
            this.dvg2 = new System.Windows.Forms.DataGridView();
            this.manhanvien1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tennhanvien1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.taikhoan1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.matkhau1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sdt1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gioitinh1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Ca1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Upquyen = new System.Windows.Forms.DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dvg1)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dvg2)).BeginInit();
            this.SuspendLayout();
            // 
            // dvg1
            // 
            this.dvg1.AllowUserToAddRows = false;
            this.dvg1.AllowUserToDeleteRows = false;
            this.dvg1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvg1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.manhanvien,
            this.tennhanvien,
            this.taikhoan,
            this.matkhau,
            this.sdt,
            this.gioitinh,
            this.Ca,
            this.xuongquyen});
            this.dvg1.Location = new System.Drawing.Point(3, 60);
            this.dvg1.Name = "dvg1";
            this.dvg1.ReadOnly = true;
            this.dvg1.Size = new System.Drawing.Size(844, 191);
            this.dvg1.TabIndex = 0;
            this.dvg1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dvg1_CellClick);
            this.dvg1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dvg1_CellContentClick);
            this.dvg1.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dvg1_CellFormatting);
            // 
            // manhanvien
            // 
            this.manhanvien.FillWeight = 125F;
            this.manhanvien.HeaderText = "Mã Nhân Viên";
            this.manhanvien.Name = "manhanvien";
            this.manhanvien.ReadOnly = true;
            // 
            // tennhanvien
            // 
            this.tennhanvien.FillWeight = 125F;
            this.tennhanvien.HeaderText = "Họ Tên";
            this.tennhanvien.Name = "tennhanvien";
            this.tennhanvien.ReadOnly = true;
            // 
            // taikhoan
            // 
            this.taikhoan.FillWeight = 125F;
            this.taikhoan.HeaderText = "Tài Khoản";
            this.taikhoan.Name = "taikhoan";
            this.taikhoan.ReadOnly = true;
            // 
            // matkhau
            // 
            this.matkhau.HeaderText = "Mật Khẩu";
            this.matkhau.Name = "matkhau";
            this.matkhau.ReadOnly = true;
            // 
            // sdt
            // 
            this.sdt.FillWeight = 125F;
            this.sdt.HeaderText = "Số Điện Thoại";
            this.sdt.Name = "sdt";
            this.sdt.ReadOnly = true;
            // 
            // gioitinh
            // 
            this.gioitinh.FillWeight = 125F;
            this.gioitinh.HeaderText = "Giới Tính";
            this.gioitinh.Name = "gioitinh";
            this.gioitinh.ReadOnly = true;
            // 
            // Ca
            // 
            this.Ca.HeaderText = "Ca";
            this.Ca.Name = "Ca";
            this.Ca.ReadOnly = true;
            // 
            // xuongquyen
            // 
            this.xuongquyen.DataPropertyName = "DOW";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.NullValue = "Dow";
            this.xuongquyen.DefaultCellStyle = dataGridViewCellStyle5;
            this.xuongquyen.HeaderText = "Bỏ Quyền";
            this.xuongquyen.Name = "xuongquyen";
            this.xuongquyen.ReadOnly = true;
            this.xuongquyen.Text = "Dow";
            // 
            // btnthem
            // 
            this.btnthem.Location = new System.Drawing.Point(16, 326);
            this.btnthem.Name = "btnthem";
            this.btnthem.Size = new System.Drawing.Size(106, 26);
            this.btnthem.TabIndex = 2;
            this.btnthem.Text = "Thêm";
            this.btnthem.UseVisualStyleBackColor = true;
            this.btnthem.Click += new System.EventHandler(this.btnthem_Click);
            // 
            // btnsua
            // 
            this.btnsua.Location = new System.Drawing.Point(142, 326);
            this.btnsua.Name = "btnsua";
            this.btnsua.Size = new System.Drawing.Size(106, 26);
            this.btnsua.TabIndex = 3;
            this.btnsua.Text = "Sữa";
            this.btnsua.UseVisualStyleBackColor = true;
            this.btnsua.Click += new System.EventHandler(this.btnsua_Click);
            // 
            // btnxoa
            // 
            this.btnxoa.Location = new System.Drawing.Point(273, 326);
            this.btnxoa.Name = "btnxoa";
            this.btnxoa.Size = new System.Drawing.Size(106, 26);
            this.btnxoa.TabIndex = 4;
            this.btnxoa.Text = "Xóa";
            this.btnxoa.UseVisualStyleBackColor = true;
            this.btnxoa.Click += new System.EventHandler(this.btnxoa_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 24);
            this.label1.TabIndex = 6;
            this.label1.Text = "ADMIN";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 300);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 24);
            this.label2.TabIndex = 7;
            this.label2.Text = "Nhân Viên";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Controls.Add(this.ccbca);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.Rnu);
            this.groupBox1.Controls.Add(this.Rnam);
            this.groupBox1.Controls.Add(this.checkBox1);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txtsdt);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txtmatkhau);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txttaikhoan);
            this.groupBox1.Controls.Add(this.btnxoa);
            this.groupBox1.Controls.Add(this.btnsua);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.btnthem);
            this.groupBox1.Controls.Add(this.txthovaten);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtmnv);
            this.groupBox1.Location = new System.Drawing.Point(879, 119);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(400, 383);
            this.groupBox1.TabIndex = 26;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông Nhân Viên";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(294, 226);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(27, 28);
            this.pictureBox1.TabIndex = 21;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // ccbca
            // 
            this.ccbca.FormattingEnabled = true;
            this.ccbca.Location = new System.Drawing.Point(122, 233);
            this.ccbca.Name = "ccbca";
            this.ccbca.Size = new System.Drawing.Size(166, 21);
            this.ccbca.TabIndex = 20;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label9.Location = new System.Drawing.Point(25, 233);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(87, 17);
            this.label9.TabIndex = 19;
            this.label9.Text = "Ca Làm Việc";
            // 
            // Rnu
            // 
            this.Rnu.AutoSize = true;
            this.Rnu.Location = new System.Drawing.Point(237, 284);
            this.Rnu.Name = "Rnu";
            this.Rnu.Size = new System.Drawing.Size(39, 17);
            this.Rnu.TabIndex = 18;
            this.Rnu.TabStop = true;
            this.Rnu.Text = "Nữ";
            this.Rnu.UseVisualStyleBackColor = true;
            // 
            // Rnam
            // 
            this.Rnam.AutoSize = true;
            this.Rnam.Location = new System.Drawing.Point(132, 284);
            this.Rnam.Name = "Rnam";
            this.Rnam.Size = new System.Drawing.Size(47, 17);
            this.Rnam.TabIndex = 17;
            this.Rnam.TabStop = true;
            this.Rnam.Text = "Nam";
            this.Rnam.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox1.Location = new System.Drawing.Point(299, 153);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(59, 20);
            this.checkBox1.TabIndex = 16;
            this.checkBox1.Text = "Show";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label8.Location = new System.Drawing.Point(23, 284);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(65, 17);
            this.label8.TabIndex = 14;
            this.label8.Text = "Giới Tính";
            // 
            // txtsdt
            // 
            this.txtsdt.Location = new System.Drawing.Point(122, 195);
            this.txtsdt.Name = "txtsdt";
            this.txtsdt.Size = new System.Drawing.Size(166, 20);
            this.txtsdt.TabIndex = 13;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label7.Location = new System.Drawing.Point(25, 195);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(36, 17);
            this.label7.TabIndex = 12;
            this.label7.Text = "SDT";
            // 
            // txtmatkhau
            // 
            this.txtmatkhau.Location = new System.Drawing.Point(122, 153);
            this.txtmatkhau.Name = "txtmatkhau";
            this.txtmatkhau.Size = new System.Drawing.Size(166, 20);
            this.txtmatkhau.TabIndex = 11;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label5.Location = new System.Drawing.Point(25, 153);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 17);
            this.label5.TabIndex = 10;
            this.label5.Text = "Mật Khẩu";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label4.Location = new System.Drawing.Point(25, 116);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 17);
            this.label4.TabIndex = 9;
            this.label4.Text = "Tài Khoản";
            // 
            // txttaikhoan
            // 
            this.txttaikhoan.Location = new System.Drawing.Point(122, 113);
            this.txttaikhoan.Name = "txttaikhoan";
            this.txttaikhoan.Size = new System.Drawing.Size(166, 20);
            this.txttaikhoan.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label3.Location = new System.Drawing.Point(25, 75);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 17);
            this.label3.TabIndex = 3;
            this.label3.Text = "Họ Và Tên";
            // 
            // txthovaten
            // 
            this.txthovaten.Location = new System.Drawing.Point(122, 72);
            this.txthovaten.Name = "txthovaten";
            this.txthovaten.Size = new System.Drawing.Size(236, 20);
            this.txthovaten.TabIndex = 2;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label6.Location = new System.Drawing.Point(25, 40);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(50, 17);
            this.label6.TabIndex = 1;
            this.label6.Text = "Mã NV";
            // 
            // txtmnv
            // 
            this.txtmnv.Location = new System.Drawing.Point(122, 37);
            this.txtmnv.Name = "txtmnv";
            this.txtmnv.Size = new System.Drawing.Size(166, 20);
            this.txtmnv.TabIndex = 0;
            // 
            // dvg2
            // 
            this.dvg2.AllowUserToAddRows = false;
            this.dvg2.AllowUserToDeleteRows = false;
            this.dvg2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvg2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.manhanvien1,
            this.tennhanvien1,
            this.taikhoan1,
            this.matkhau1,
            this.sdt1,
            this.gioitinh1,
            this.Ca1,
            this.Upquyen});
            this.dvg2.Location = new System.Drawing.Point(3, 337);
            this.dvg2.Name = "dvg2";
            this.dvg2.ReadOnly = true;
            this.dvg2.Size = new System.Drawing.Size(844, 191);
            this.dvg2.TabIndex = 27;
            this.dvg2.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dvg2_CellClick);
            this.dvg2.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dvg2_CellFormatting);
            // 
            // manhanvien1
            // 
            this.manhanvien1.FillWeight = 125F;
            this.manhanvien1.HeaderText = "Mã Nhân Viên";
            this.manhanvien1.Name = "manhanvien1";
            this.manhanvien1.ReadOnly = true;
            // 
            // tennhanvien1
            // 
            this.tennhanvien1.FillWeight = 125F;
            this.tennhanvien1.HeaderText = "Họ Tên";
            this.tennhanvien1.Name = "tennhanvien1";
            this.tennhanvien1.ReadOnly = true;
            // 
            // taikhoan1
            // 
            this.taikhoan1.FillWeight = 125F;
            this.taikhoan1.HeaderText = "Tài Khoản";
            this.taikhoan1.Name = "taikhoan1";
            this.taikhoan1.ReadOnly = true;
            // 
            // matkhau1
            // 
            this.matkhau1.HeaderText = "Mật Khẩu";
            this.matkhau1.Name = "matkhau1";
            this.matkhau1.ReadOnly = true;
            // 
            // sdt1
            // 
            this.sdt1.FillWeight = 125F;
            this.sdt1.HeaderText = "Số Điện Thoại";
            this.sdt1.Name = "sdt1";
            this.sdt1.ReadOnly = true;
            // 
            // gioitinh1
            // 
            this.gioitinh1.FillWeight = 125F;
            this.gioitinh1.HeaderText = "Giới Tính";
            this.gioitinh1.Name = "gioitinh1";
            this.gioitinh1.ReadOnly = true;
            // 
            // Ca1
            // 
            this.Ca1.HeaderText = "Ca";
            this.Ca1.Name = "Ca1";
            this.Ca1.ReadOnly = true;
            // 
            // Upquyen
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.NullValue = "Up";
            this.Upquyen.DefaultCellStyle = dataGridViewCellStyle6;
            this.Upquyen.HeaderText = "Up Quyền";
            this.Upquyen.Name = "Upquyen";
            this.Upquyen.ReadOnly = true;
            // 
            // QLNV
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1381, 628);
            this.Controls.Add(this.dvg2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dvg1);
            this.Name = "QLNV";
            this.Text = "QLNV";
            this.Load += new System.EventHandler(this.QLNV_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dvg1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dvg2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dvg1;
        private System.Windows.Forms.Button btnthem;
        private System.Windows.Forms.Button btnsua;
        private System.Windows.Forms.Button btnxoa;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txttaikhoan;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txthovaten;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtmnv;
        private System.Windows.Forms.TextBox txtmatkhau;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtsdt;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView dvg2;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.RadioButton Rnu;
        private System.Windows.Forms.RadioButton Rnam;
        private System.Windows.Forms.ComboBox ccbca;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridViewTextBoxColumn manhanvien;
        private System.Windows.Forms.DataGridViewTextBoxColumn tennhanvien;
        private System.Windows.Forms.DataGridViewTextBoxColumn taikhoan;
        private System.Windows.Forms.DataGridViewTextBoxColumn matkhau;
        private System.Windows.Forms.DataGridViewTextBoxColumn sdt;
        private System.Windows.Forms.DataGridViewTextBoxColumn gioitinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn Ca;
        private System.Windows.Forms.DataGridViewButtonColumn xuongquyen;
        private System.Windows.Forms.DataGridViewTextBoxColumn manhanvien1;
        private System.Windows.Forms.DataGridViewTextBoxColumn tennhanvien1;
        private System.Windows.Forms.DataGridViewTextBoxColumn taikhoan1;
        private System.Windows.Forms.DataGridViewTextBoxColumn matkhau1;
        private System.Windows.Forms.DataGridViewTextBoxColumn sdt1;
        private System.Windows.Forms.DataGridViewTextBoxColumn gioitinh1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Ca1;
        private System.Windows.Forms.DataGridViewButtonColumn Upquyen;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}