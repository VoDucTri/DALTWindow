using DoAnWinFX.model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAnWinFX.form
{
    public partial class QLMA : Form
    {

        public QLMA()
        {
            InitializeComponent();

        }
        private void rf()
        {
            try
            {
                Model1 context = new Model1();
                List<MONAN> listMon = context.MONANs.ToList();
                List<LOAI> listLoai = context.LOAIs.ToList();
                BindGrid(listMon);
                FillLoaiMACombobox(listLoai);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void BindGrid(List<MONAN> listMAs)
        {
            dgvMA.Rows.Clear();
            foreach (var item in listMAs)
            {
                int index = dgvMA.Rows.Add();
                dgvMA.Rows[index].Cells["mamonan"].Value = item.MAMONAN;
                dgvMA.Rows[index].Cells["tenmonan"].Value = item.TENMONAN;
                dgvMA.Rows[index].Cells["gia"].Value = item.GIA;
                dgvMA.Rows[index].Cells["loaimon"].Value = item.LOAI.TENLOAI;
            }
        }
        private void QLMA_Load(object sender, EventArgs e)
        {
            rf();
        }
        private void FillLoaiMACombobox(List<LOAI> listLMAs)
        {
            this.cmbLMA.DataSource = listLMAs;
            this.cmbLMA.DisplayMember = "TENLOAI";
            this.cmbLMA.ValueMember = "MALOAI";
        }
        private MONAN MA(String MA)
        {
            Model1 context = new Model1();
            return context.MONANs.Find(MA);
        }
        private bool rb()
        {
            if (txtMMA.Text == "" || txtTMA.Text == "" || txtG.Text == "" || cmbLMA.Text == "")
            {
                return false;
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin món ăn");
            }
            if (float.TryParse(txtG.Text, out float GIA) == false)
            {
                MessageBox.Show("Nhập Lại Gia bằng số ");
                return false;
            }
            return true;
        }
        private bool rbthem()
        {

            MONAN KT = MA(txtMMA.Text);
            if (KT != null)
            {
                MessageBox.Show("Mã món ăn đã tồn tại.");
                return false;
            }


            return true;
        }

        private void btnThemLoai_Click_1(object sender, EventArgs e)
        {
            ThemLoaiMA themLoaiForm = new ThemLoaiMA();
            themLoaiForm.Show();
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            //string maMA = txtMMA.Text;
            // string tenMA = txtTMA.Text;
            // float gia = float.Parse(txtG.Text);
            // string maLoai = cmbLMA.SelectedValue.ToString();
            var txtmamonanvalue = txtMMA.Text;
            var txttenmonValue = txtTMA.Text;
            string txtgiaValue = txtG.Text;
            var cmbmaloaivalue = cmbLMA.SelectedValue.ToString();
            DialogResult result = MessageBox.Show("Chắc chắn muốn thêm món ăn này?", "Thông báo", MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK)
            {
                if (rb() == false)
                {
                    return;
                }
                if (rbthem() == false)
                {
                    return;
                }

                try
                {
                    MONAN db = new MONAN();
                    db.MAMONAN = txtmamonanvalue;
                    db.TENMONAN = txttenmonValue;
                    db.GIA = float.Parse(txtG.Text); ;
                    db.MALOAI = cmbmaloaivalue;

                    Model1 context = new Model1();
                    context.MONANs.Add(db);
                    context.SaveChanges();
                    clear();
                    rf();
                }
                catch (Exception ex)
                {
                    // Xử lý lỗi ở đây, có thể hiển thị thông báo lỗi hoặc ghi vào tệp log
                    MessageBox.Show("Lỗi khi thêm món ăn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }


        }
        private void clear()
        {
            txtMMA.Text = string.Empty;
            txtTMA.Text = string.Empty;
            txtG.Text = string.Empty;
            cmbLMA.SelectedIndex = -1;


        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show("Chắc muốn sữa không", "Thông Báo", MessageBoxButtons.OKCancel);
            if (rs == DialogResult.OK)
            {
                if (rb() == false)
                {
                    return;
                }
                Model1 cn = new Model1();
                var txtmamonValue = txtMMA.Text;
                MONAN dbupdate = cn.MONANs.FirstOrDefault(p => p.MAMONAN == txtMMA.Text);
                if (dbupdate == null)
                {
                    MessageBox.Show("ko sữa mã món ăn ");
                    return;
                }
                dbupdate.MAMONAN = txtMMA.Text;
                dbupdate.TENMONAN = txtTMA.Text;
                dbupdate.GIA = float.Parse(txtG.Text);
                dbupdate.MALOAI = cmbLMA.SelectedValue.ToString();




                cn.SaveChanges();
                clear();
                rf();
            }
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
             DialogResult result = MessageBox.Show("Chắc chắn muốn xóa không?", "Thông báo", MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK)
            {
                Model1 context = new Model1();
                var txtmamon = txtMMA.Text;
                MONAN dbDelete = context.MONANs.FirstOrDefault(p => p.MAMONAN == txtMMA.Text);
                if (dbDelete != null)
                {
                    context.MONANs.Remove(dbDelete);
                    context.SaveChanges();
                    rf();
                }
            }
        }

        private void dgvMA_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex; // Lưu vị trí của hàng được chọn

            txtMMA.Text = dgvMA.Rows[rowIndex].Cells["mamonan"].Value.ToString();
            txtTMA.Text = dgvMA.Rows[rowIndex].Cells["tenmonan"].Value.ToString();
            cmbLMA.Text = dgvMA.Rows[rowIndex].Cells["loaimon"].Value.ToString();
            txtG.Text = dgvMA.Rows[rowIndex].Cells["gia"].Value.ToString();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            Model1 context = new Model1();
            var txtSearchValue = txtTimKiem.Text;
            var listMAs = context.MONANs.Where(x => x.MAMONAN.Contains(txtSearchValue) || x.TENMONAN.Contains(txtSearchValue) || x.GIA.ToString().Contains(txtSearchValue)).ToList();
            BindGrid(listMAs);

        }
    }
    }



