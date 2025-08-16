using DoAnWinFX.model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAnWinFX.form
{
    public partial class QLNV : Form
    {
        public QLNV()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void QLNV_Load(object sender, EventArgs e)
        {
            txtmatkhau.PasswordChar = '*';
            rf();
        }
        private bool rbxoa()
        {
            if (txtmnv.Text == "")
            {
                MessageBox.Show("Chọn Thông Tin Nhân Viên Xóa");
                return false;
            }
           
            
            
            return true;
        }
        private PHANQUYEN TNV(String MNV)
        {
            Model1 context = new Model1();
            return context.PHANQUYENs.Find(MNV);
        }
        private PHANQUYEN TAK(String TK)
        {
            Model1 context = new Model1();
            return context.PHANQUYENs.FirstOrDefault(p => p.TAIKHOAN == TK);
        }
        private PHANQUYEN CSDT(String SDT)
        {
            Model1 context = new Model1();
            return context.PHANQUYENs.FirstOrDefault(p => p.SDT == SDT);
        }

        private bool rb()
        {
            if (txtmnv.Text == "")
            {
                MessageBox.Show("Chọn Thông Tin Nhân Viên Sữa");
                return false;
            }
           
                return true;
        }
        private bool rbthem()
        {
            if (txtmnv.Text == "" || txthovaten.Text ==""||txttaikhoan.Text == ""||txtmatkhau.Text == ""|| txtsdt.Text == "")
            {
                MessageBox.Show("Nhập Đủ thông tin cần thêm");
                return false;
            }
            if (int.TryParse(txtsdt.Text, out int DTB) == false)
            {
                MessageBox.Show("Nhập Lại SDT");
                return false;
            }
            PHANQUYEN Tsv = TNV(txtmnv.Text);
            if (Tsv != null)
            {
                MessageBox.Show("Mã Nhân Viên Đã Tồn Tại");
                return false;
            }
            PHANQUYEN TK = TAK(txttaikhoan.Text);
            if (TK != null)
            {
                MessageBox.Show("Tài Khoản tồn tại");
                return false;
            }
            PHANQUYEN SDT = CSDT(txtsdt.Text);
            if (SDT != null)
            {
                MessageBox.Show("SDT tồn tại");
                return false;
            }



            return true;
        }
        private void FillPQCombobox(List<PHAN_CONG> listPC)
        {
            this.ccbca.DataSource = listPC;
            this.ccbca.DisplayMember = "TENCA";
            this.ccbca.ValueMember = "MAPHANCONG";
        }
        private void rf()
        {
            try
            {
                Model1 context = new Model1();
                List<PHAN_CONG> listPC = context.PHAN_CONG.ToList();
                List<PHANQUYEN> listPQ = context.PHANQUYENs.ToList();
                FillPQCombobox(listPC);
                BindGrid(listPQ);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void BindGrid(List<PHANQUYEN> listPQ)
        {
            dvg1.Rows.Clear();
            var query = from item in listPQ
                        where item.ROLE == true
                        select item;


            foreach (var item in query)
            {
                int index = dvg1.Rows.Add();
                dvg1.Rows[index].Cells["manhanvien"].Value = item.MANHANVIEN;
                dvg1.Rows[index].Cells["tennhanvien"].Value = item.TENNHANVIEN;
                dvg1.Rows[index].Cells["taikhoan"].Value = item.TAIKHOAN;
                dvg1.Rows[index].Cells["matkhau"].Value = item.MATKHAU;
                dvg1.Rows[index].Cells["sdt"].Value = item.SDT;
                dvg1.Rows[index].Cells["gioitinh"].Value = item.GIOITINH;
                dvg1.Rows[index].Cells["Ca"].Value = item.PHAN_CONG.TENCA;

            }

            dvg2.Rows.Clear();
            var query1 = from item in listPQ
                        where item.ROLE == false
                        select item;
            foreach (var item in query1)
            {
                int index = dvg2.Rows.Add();
                dvg2.Rows[index].Cells["manhanvien1"].Value = item.MANHANVIEN;
                dvg2.Rows[index].Cells["tennhanvien1"].Value = item.TENNHANVIEN;
                dvg2.Rows[index].Cells["taikhoan1"].Value = item.TAIKHOAN;
                dvg2.Rows[index].Cells["matkhau1"].Value = item.MATKHAU;
                dvg2.Rows[index].Cells["sdt1"].Value = item.SDT;
                dvg2.Rows[index].Cells["gioitinh1"].Value = item.GIOITINH;
                dvg2.Rows[index].Cells["Ca1"].Value = item.PHAN_CONG.TENCA;
            }
        }

        private void dvg1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          
        }

        private void dvg1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 3 && e.Value != null)
            {
                e.Value = new string('*', e.Value.ToString().Length);
            }
           
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {

                txtmatkhau.PasswordChar = '\0';
            }
            else
            {
                txtmatkhau.PasswordChar = '*';
            }
        }
        private void dvg1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           
            int rowIndex = e.RowIndex;
            txtmnv.Text = dvg1.Rows[rowIndex].Cells["manhanvien"].Value.ToString();
            txthovaten.Text = dvg1.Rows[rowIndex].Cells["tennhanvien"].Value.ToString();
            txttaikhoan.Text = dvg1.Rows[rowIndex].Cells["taikhoan"].Value.ToString();
            txtmatkhau.Text = dvg1.Rows[rowIndex].Cells["matkhau"].Value.ToString();
            txtsdt.Text = dvg1.Rows[rowIndex].Cells["sdt"].Value.ToString();
            string gioiTinh = dvg1.Rows[e.RowIndex].Cells["gioitinh"].Value.ToString();

            // Cập nhật radio buttons dựa trên giới tính
            if (gioiTinh == "Nam  ")
            {
                Rnam.Checked = true;
                Rnu.Checked = false;
            }
            else if (gioiTinh == "Nữ   ")
            {
                Rnam.Checked = false;
                Rnu.Checked = true;
            }

            if (e.ColumnIndex == 7)
            {
                DialogResult result = MessageBox.Show("Chắc chắn muốn bỏ quyền nhân viên này?", "Thông báo", MessageBoxButtons.OKCancel);
                if (result == DialogResult.OK)
                {
                    Model1 context = new Model1();
                    String txtmnvValue = txtmnv.Text;
                    PHANQUYEN dbUpdate = context.PHANQUYENs.FirstOrDefault(p => p.MANHANVIEN == txtmnvValue);
                    if (dbUpdate == null)
                    {
                        MessageBox.Show("Không tìm thấy nhân viên " + txtmnvValue);
                        return;
                    }
                    dbUpdate.ROLE = false;
                    context.SaveChanges();
                    rf();
                }
                

            }

        }

        private void dvg2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;
            txtmnv.Text = dvg2.Rows[rowIndex].Cells["manhanvien1"].Value.ToString();
            txthovaten.Text = dvg2.Rows[rowIndex].Cells["tennhanvien1"].Value.ToString();
            txttaikhoan.Text = dvg2.Rows[rowIndex].Cells["taikhoan1"].Value.ToString();
            txtmatkhau.Text = dvg2.Rows[rowIndex].Cells["matkhau1"].Value.ToString();
            txtsdt.Text = dvg2.Rows[rowIndex].Cells["sdt1"].Value.ToString();
            string gioiTinh = dvg2.Rows[e.RowIndex].Cells["gioitinh1"].Value.ToString();

            // Cập nhật radio buttons dựa trên giới tính
            if (gioiTinh == "Nam  ")
            {
                Rnam.Checked = true;
                Rnu.Checked = false;
            }
            else if (gioiTinh == "Nữ   ")
            {
                Rnam.Checked = false;
                Rnu.Checked = true;
            }

            if (e.ColumnIndex == 7)
            {
                DialogResult result = MessageBox.Show("Chắc chắn muốn Up quyền nhân viên này?", "Thông báo", MessageBoxButtons.OKCancel);
                if (result == DialogResult.OK)
                {
                    Model1 context = new Model1();
                    String txtmnvValue = txtmnv.Text;
                    PHANQUYEN dbUpdate = context.PHANQUYENs.FirstOrDefault(p => p.MANHANVIEN == txtmnvValue);
                    if (dbUpdate == null)
                    {
                        MessageBox.Show("Không tìm thấy nhân viên " + txtmnvValue);
                        return;
                    }
                    dbUpdate.ROLE = true;
                    context.SaveChanges();
                    rf();
                }


            }
        }


        private void dvg2_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 3 && e.Value != null)
            {
                e.Value = new string('*', e.Value.ToString().Length);
            }
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Chắc chắn muốn xóa không?", "Thông báo", MessageBoxButtons.OKCancel);
            if(rbxoa() == false)
            {
                return;
            }

            if (result == DialogResult.OK) {

                Model1 context = new Model1();
                var txtmnvValue = txtmnv.Text;
                PHANQUYEN dbDelete = context.PHANQUYENs.FirstOrDefault(p => p.MANHANVIEN == txtmnvValue);
                if (dbDelete != null)
                {
                    context.PHANQUYENs.Remove(dbDelete);
                    context.SaveChanges();
                    rf();
                }



            }
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Chắc chắn muốn sữa nhân viên này?", "Thông báo", MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK)
            {
                PHANQUYEN Tsv = TNV(txtmnv.Text);
        
                Model1 context = new Model1();
                String txtmnvValue = txtmnv.Text;
                PHANQUYEN dbUpdate = context.PHANQUYENs.FirstOrDefault(p => p.MANHANVIEN == txtmnvValue);
                if (dbUpdate == null)
                {
                    MessageBox.Show("KO Sữa mã nhân viên " );
                    return;
                }
                dbUpdate.MANHANVIEN = txtmnv.Text;
                dbUpdate.TENNHANVIEN = txthovaten.Text;
                dbUpdate.TAIKHOAN = txttaikhoan.Text;
                dbUpdate.MATKHAU = txtmatkhau.Text;
                dbUpdate.GIOITINH = Rnu.Checked ? "Nữ" : "Nam";
                dbUpdate.SDT = txtsdt.Text;
                dbUpdate.MAPHANCONG = (String)ccbca.SelectedValue;
                context.SaveChanges();
                rf();
                clear();
            }
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            var txtManvValue = txtmnv.Text;
            var txthotenValue = txthovaten.Text;
            var txttaikhoanValue = txttaikhoan.Text;
            var txtmatkhauValue = txtmatkhau.Text;
            var txtsdtvValue = txtsdt.Text;
            var txtgioitinhValue = Rnu.Checked ? "Nữ" : "Nam";
            var ccbcavalue = ccbca.SelectedValue;

            DialogResult result = MessageBox.Show("Chắc chắn muốn sữa nhân viên này?", "Thông báo", MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK)
            {
          
                if (rbthem() == false)
                {
                    return;
                }               
                PHANQUYEN db = new PHANQUYEN();
                db.MANHANVIEN = txtManvValue;
                db.TENNHANVIEN = txthotenValue;
                db.TAIKHOAN = txttaikhoanValue;
                db.MATKHAU = txtmatkhauValue;
                db.SDT = txtsdtvValue;
                db.GIOITINH = txtgioitinhValue;
                db.ROLE = false;
                db.MAPHANCONG = (String)ccbcavalue;
                Model1 context = new Model1();
                context.PHANQUYENs.Add(db);
                context.SaveChanges();
                clear();
                rf();
            }
        }
        private void clear()
        {
           txtmnv.Clear();
            txthovaten.Clear();
            txttaikhoan.Clear();
            txtmatkhau.Clear();
            txtsdt.Clear();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            PhanCong otherform = new PhanCong();
            otherform.ShowDialog();
        }
    }
}
