namespace DoAnWinFX.form
{
    partial class Order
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
            this.flw1 = new System.Windows.Forms.FlowLayoutPanel();
            this.listView1 = new System.Windows.Forms.ListView();
            this.btnthemban = new System.Windows.Forms.Button();
            this.cbbloai = new System.Windows.Forms.ComboBox();
            this.cbbmonan = new System.Windows.Forms.ComboBox();
            this.btnthemmon = new System.Windows.Forms.Button();
            this.updown = new System.Windows.Forms.NumericUpDown();
            this.txttong = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnthanhtoan = new System.Windows.Forms.Button();
            this.txtten = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.ccbcb = new System.Windows.Forms.ComboBox();
            this.btnchuyen = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.updown)).BeginInit();
            this.SuspendLayout();
            // 
            // flw1
            // 
            this.flw1.Location = new System.Drawing.Point(36, 252);
            this.flw1.Name = "flw1";
            this.flw1.Size = new System.Drawing.Size(828, 319);
            this.flw1.TabIndex = 0;
            // 
            // listView1
            // 
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(36, 48);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(539, 154);
            this.listView1.TabIndex = 1;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // btnthemban
            // 
            this.btnthemban.Location = new System.Drawing.Point(36, 221);
            this.btnthemban.Name = "btnthemban";
            this.btnthemban.Size = new System.Drawing.Size(92, 25);
            this.btnthemban.TabIndex = 2;
            this.btnthemban.Text = "Thêm Bàn";
            this.btnthemban.UseVisualStyleBackColor = true;
            this.btnthemban.Click += new System.EventHandler(this.btnthemban_Click);
            // 
            // cbbloai
            // 
            this.cbbloai.FormattingEnabled = true;
            this.cbbloai.Location = new System.Drawing.Point(677, 48);
            this.cbbloai.Name = "cbbloai";
            this.cbbloai.Size = new System.Drawing.Size(205, 21);
            this.cbbloai.TabIndex = 3;
            this.cbbloai.SelectedIndexChanged += new System.EventHandler(this.cbbloai_SelectedIndexChanged);
            // 
            // cbbmonan
            // 
            this.cbbmonan.FormattingEnabled = true;
            this.cbbmonan.Location = new System.Drawing.Point(677, 91);
            this.cbbmonan.Name = "cbbmonan";
            this.cbbmonan.Size = new System.Drawing.Size(205, 21);
            this.cbbmonan.TabIndex = 4;
            // 
            // btnthemmon
            // 
            this.btnthemmon.Location = new System.Drawing.Point(677, 118);
            this.btnthemmon.Name = "btnthemmon";
            this.btnthemmon.Size = new System.Drawing.Size(92, 25);
            this.btnthemmon.TabIndex = 5;
            this.btnthemmon.Text = "Thêm Món";
            this.btnthemmon.UseVisualStyleBackColor = true;
            this.btnthemmon.Click += new System.EventHandler(this.btnthemmon_Click);
            // 
            // updown
            // 
            this.updown.Location = new System.Drawing.Point(801, 122);
            this.updown.Name = "updown";
            this.updown.Size = new System.Drawing.Size(81, 20);
            this.updown.TabIndex = 6;
            // 
            // txttong
            // 
            this.txttong.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttong.Location = new System.Drawing.Point(721, 159);
            this.txttong.Name = "txttong";
            this.txttong.ReadOnly = true;
            this.txttong.Size = new System.Drawing.Size(161, 29);
            this.txttong.TabIndex = 7;
            this.txttong.Text = "0";
            this.txttong.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(608, 164);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 24);
            this.label1.TabIndex = 8;
            this.label1.Text = "Tổng Tiền";
            // 
            // btnthanhtoan
            // 
            this.btnthanhtoan.Location = new System.Drawing.Point(790, 203);
            this.btnthanhtoan.Name = "btnthanhtoan";
            this.btnthanhtoan.Size = new System.Drawing.Size(92, 39);
            this.btnthanhtoan.TabIndex = 9;
            this.btnthanhtoan.Text = "Thanh Toán";
            this.btnthanhtoan.UseVisualStyleBackColor = true;
            this.btnthanhtoan.Click += new System.EventHandler(this.btnthanhtoan_Click);
            // 
            // txtten
            // 
            this.txtten.Location = new System.Drawing.Point(623, 12);
            this.txtten.Name = "txtten";
            this.txtten.ReadOnly = true;
            this.txtten.Size = new System.Drawing.Size(158, 20);
            this.txtten.TabIndex = 10;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(503, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(114, 20);
            this.label2.TabIndex = 11;
            this.label2.Text = "Tên Nhân Viên";
            // 
            // ccbcb
            // 
            this.ccbcb.FormattingEnabled = true;
            this.ccbcb.Location = new System.Drawing.Point(454, 221);
            this.ccbcb.Name = "ccbcb";
            this.ccbcb.Size = new System.Drawing.Size(121, 21);
            this.ccbcb.TabIndex = 12;
            // 
            // btnchuyen
            // 
            this.btnchuyen.Location = new System.Drawing.Point(581, 218);
            this.btnchuyen.Name = "btnchuyen";
            this.btnchuyen.Size = new System.Drawing.Size(75, 25);
            this.btnchuyen.TabIndex = 13;
            this.btnchuyen.Text = "Chuyển Bàn";
            this.btnchuyen.UseVisualStyleBackColor = true;
            this.btnchuyen.Click += new System.EventHandler(this.btnchuyen_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(582, 49);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 20);
            this.label3.TabIndex = 14;
            this.label3.Text = "Loại Món";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(582, 92);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 20);
            this.label4.TabIndex = 15;
            this.label4.Text = "Tên Món";
            // 
            // Order
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(905, 609);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnchuyen);
            this.Controls.Add(this.ccbcb);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtten);
            this.Controls.Add(this.btnthanhtoan);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txttong);
            this.Controls.Add(this.updown);
            this.Controls.Add(this.btnthemmon);
            this.Controls.Add(this.cbbmonan);
            this.Controls.Add(this.cbbloai);
            this.Controls.Add(this.btnthemban);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.flw1);
            this.Name = "Order";
            this.Text = "Order";
            this.Load += new System.EventHandler(this.Order_Load);
            ((System.ComponentModel.ISupportInitialize)(this.updown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flw1;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.Button btnthemban;
        private System.Windows.Forms.ComboBox cbbloai;
        private System.Windows.Forms.ComboBox cbbmonan;
        private System.Windows.Forms.Button btnthemmon;
        private System.Windows.Forms.NumericUpDown updown;
        private System.Windows.Forms.TextBox txttong;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnthanhtoan;
        private System.Windows.Forms.TextBox txtten;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox ccbcb;
        private System.Windows.Forms.Button btnchuyen;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}