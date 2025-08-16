using DoAnWinFX.model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Infrastructure;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAnWinFX.form
{
    public partial class ThemLoaiMA : Form
    {

        public ThemLoaiMA()
        {
            InitializeComponent();

        }
        private void rf()
        {
            try
            {
                Model1 context = new Model1();
                List<LOAI> listLoai = context.LOAIs.ToList();
                BindGrid(listLoai);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void BindGrid(List<LOAI> listLMAs)
        {
            dgvLMA.Rows.Clear();
            foreach (var item in listLMAs)
            {
                int index = dgvLMA.Rows.Add();
                dgvLMA.Rows[index].Cells["maloaimonan"].Value = item.MALOAI;
                dgvLMA.Rows[index].Cells["tenloaimonan"].Value = item.TENLOAI;

            }
        }
        private LOAI TM(String TM)
        {
            Model1 context = new Model1();
            return context.LOAIs.Find(TM);
        }
        private bool rbthem()
        {
            if (txtML.Text == "" || txtTL.Text == "")
            {
                return false;
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
            }

            LOAI KT = TM(txtML.Text);
            if (KT != null)
            {
                MessageBox.Show("Mã món đã tồn tại.");
                return false;
            }


            return true;
        }

        private void clear()
        {
            txtML.Clear();
            txtTL.Clear();

        }
        private void ThemLoaiMA_Load_1(object sender, EventArgs e)
        {
            rf();
        }

        private void btnquaylai_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            var txtmaloaivalue = txtML.Text;
            var txttenloaiValue = txtTL.Text;
            DialogResult result = MessageBox.Show("Chắc chắn muốn thêm loại món ăn này?", "Thông báo", MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK)
            {
                if (rbthem() == false)
                {
                    return;
                }

                try
                {
                    LOAI db = new LOAI();
                    db.MALOAI = txtmaloaivalue;
                    db.TENLOAI = txttenloaiValue;

                    Model1 context = new Model1();
                    context.LOAIs.Add(db);
                    context.SaveChanges();
                    clear();
                    rf();
                }
                catch (Exception ex)
                {
                    // Xử lý lỗi ở đây, có thể hiển thị thông báo lỗi hoặc ghi vào tệp log
                    MessageBox.Show("Lỗi khi thêm l món ăn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show("Chắc muốn sửa không", "Thông Báo", MessageBoxButtons.OKCancel);

            if (rs == DialogResult.OK)
            {
                using (Model1 cn = new Model1())
                {
                    var txtmaloaivalue = txtML.Text;

                    LOAI dbupdate = cn.LOAIs.FirstOrDefault(p => p.MALOAI == txtML.Text);

                    if (dbupdate == null)
                    {
                        MessageBox.Show("Không sửa mã Loại  ");
                        return;
                    }

                    // Cập nhật các thuộc tính của đối tượng
                    dbupdate.MALOAI = txtML.Text;
                    dbupdate.TENLOAI = txtTL.Text;

                    try
                    {
                        cn.SaveChanges();
                        clear();
                        rf();
                        MessageBox.Show("Sửa thành công.");
                    }
                    catch (DbUpdateException ex)
                    {
                        // Xử lý các ngoại lệ cập nhật cơ sở dữ liệu cụ thể ở đây.
                        // Ghi log hoặc hiển thị thông báo lỗi và xử lý ngoại lệ theo cách phù hợp.
                        MessageBox.Show("Lỗi cập nhật cơ sở dữ liệu: " + ex.Message);
                    }
                    catch (Exception ex)
                    {
                        // Xử lý các ngoại lệ khác có thể xảy ra.
                        // Ghi log hoặc hiển thị thông báo lỗi và xử lý ngoại lệ theo cách phù hợp.
                        MessageBox.Show("Đã xảy ra lỗi: " + ex.Message);
                    }
                }
            }
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Chắc chắn muốn xóa không?", "Thông báo", MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK)
            {
                Model1 context = new Model1();
                var txtmaloaivalue = txtML.Text;
                LOAI dbDelete = context.LOAIs.FirstOrDefault(p => p.MALOAI == txtML.Text);
                if (dbDelete != null)
                {
                    context.LOAIs.Remove(dbDelete);
                    context.SaveChanges();
                    rf();
                }
            }
        }

        private void dgvLMA_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {

            int rowIndex = e.RowIndex; // Lưu vị trí của hàng được chọn

            txtML.Text = dgvLMA.Rows[rowIndex].Cells["maloaimonan"].Value.ToString();
            txtTL.Text = dgvLMA.Rows[rowIndex].Cells["tenloaimonan"].Value.ToString();
        }
    }
}
