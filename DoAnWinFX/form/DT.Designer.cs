namespace DoAnWinFX.form
{
    partial class DT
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
            this.dgvDoanhThu = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btTimKiem = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpXuat = new System.Windows.Forms.DateTimePicker();
            this.dtpNhap = new System.Windows.Forms.DateTimePicker();
            this.datexuatrp = new System.Windows.Forms.DateTimePicker();
            this.xuatrp = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvDoanhThu
            // 
            this.dgvDoanhThu.AllowUserToAddRows = false;
            this.dgvDoanhThu.AllowUserToDeleteRows = false;
            this.dgvDoanhThu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDoanhThu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4});
            this.dgvDoanhThu.Location = new System.Drawing.Point(85, 118);
            this.dgvDoanhThu.Margin = new System.Windows.Forms.Padding(2);
            this.dgvDoanhThu.Name = "dgvDoanhThu";
            this.dgvDoanhThu.ReadOnly = true;
            this.dgvDoanhThu.RowHeadersWidth = 51;
            this.dgvDoanhThu.RowTemplate.Height = 24;
            this.dgvDoanhThu.Size = new System.Drawing.Size(758, 301);
            this.dgvDoanhThu.TabIndex = 14;
            // 
            // Column1
            // 
            this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column1.HeaderText = "Tên bàn";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column2.HeaderText = "Tổng tiền";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column3
            // 
            this.Column3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column3.HeaderText = "Ngày vào";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column4
            // 
            this.Column4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column4.HeaderText = "Ngày ra";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            // 
            // btTimKiem
            // 
            this.btTimKiem.Location = new System.Drawing.Point(723, 81);
            this.btTimKiem.Margin = new System.Windows.Forms.Padding(2);
            this.btTimKiem.Name = "btTimKiem";
            this.btTimKiem.Size = new System.Drawing.Size(86, 33);
            this.btTimKiem.TabIndex = 13;
            this.btTimKiem.Text = "Tìm Kiếm";
            this.btTimKiem.UseVisualStyleBackColor = true;
            this.btTimKiem.Click += new System.EventHandler(this.btTimKiem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(393, 90);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 13);
            this.label1.TabIndex = 12;
            this.label1.Text = "Đến ngày";
            // 
            // dtpXuat
            // 
            this.dtpXuat.Location = new System.Drawing.Point(484, 85);
            this.dtpXuat.Margin = new System.Windows.Forms.Padding(2);
            this.dtpXuat.Name = "dtpXuat";
            this.dtpXuat.Size = new System.Drawing.Size(151, 20);
            this.dtpXuat.TabIndex = 10;
            // 
            // dtpNhap
            // 
            this.dtpNhap.Location = new System.Drawing.Point(199, 85);
            this.dtpNhap.Margin = new System.Windows.Forms.Padding(2);
            this.dtpNhap.Name = "dtpNhap";
            this.dtpNhap.Size = new System.Drawing.Size(151, 20);
            this.dtpNhap.TabIndex = 11;
            // 
            // datexuatrp
            // 
            this.datexuatrp.Location = new System.Drawing.Point(594, 458);
            this.datexuatrp.Margin = new System.Windows.Forms.Padding(2);
            this.datexuatrp.Name = "datexuatrp";
            this.datexuatrp.Size = new System.Drawing.Size(151, 20);
            this.datexuatrp.TabIndex = 16;
            // 
            // xuatrp
            // 
            this.xuatrp.Location = new System.Drawing.Point(760, 455);
            this.xuatrp.Name = "xuatrp";
            this.xuatrp.Size = new System.Drawing.Size(100, 23);
            this.xuatrp.TabIndex = 15;
            this.xuatrp.Text = "Xuất Doanh Thu";
            this.xuatrp.UseVisualStyleBackColor = true;
            this.xuatrp.Click += new System.EventHandler(this.xuatrp_Click);
            // 
            // DT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(954, 517);
            this.Controls.Add(this.datexuatrp);
            this.Controls.Add(this.xuatrp);
            this.Controls.Add(this.dgvDoanhThu);
            this.Controls.Add(this.btTimKiem);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtpXuat);
            this.Controls.Add(this.dtpNhap);
            this.Name = "DT";
            this.Text = "DT";
            this.Load += new System.EventHandler(this.DT_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDoanhThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.Button btTimKiem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpXuat;
        private System.Windows.Forms.DateTimePicker dtpNhap;
        private System.Windows.Forms.DateTimePicker datexuatrp;
        private System.Windows.Forms.Button xuatrp;
    }
}