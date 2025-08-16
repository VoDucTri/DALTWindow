using DoAnWinFX.model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAnWinFX.form
{
    public partial class PhanCong : Form
    {
        public PhanCong()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private PHAN_CONG MPC(String TK)
        {
            Model1 context = new Model1();
            return context.PHAN_CONG.Find(TK);
        }
        private bool rbthem()
        {
            if(txtmapc.Text == ""||txtTenCa.Text == ""||txtca.Text == "")
            {
                return false;
                MessageBox.Show("Nhập Đủ Thông Tin");
            }

            PHAN_CONG TK = MPC(txtmapc.Text);
            if (TK != null)
            {
                MessageBox.Show("Mã Phân Công Đã Tồn Tại");
                return false;
            }


            return true;
        }
            private void rf()
        {
            try
            {
                Model1 context = new Model1();             
                List<PHAN_CONG> listPC = context.PHAN_CONG.ToList();
                BindGrid(listPC);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void BindGrid(List<PHAN_CONG> listPC)
        {
            dgsv.Rows.Clear();
            foreach (var item in listPC)
            {
                int index = dgsv.Rows.Add();
                dgsv.Rows[index].Cells["maphancong"].Value = item.MAPHANCONG;
                dgsv.Rows[index].Cells["tenca"].Value = item.TENCA;
                dgsv.Rows[index].Cells["ca"].Value = item.CA;
            }
        }

        private void PhanCong_Load(object sender, EventArgs e)
        {
            rf();
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Chắc chắn muốn xóa không?", "Thông báo", MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK)
            {
                Model1 context = new Model1();
                var txtmapcvalue = txtmapc.Text;
                PHAN_CONG dbDelete = context.PHAN_CONG.FirstOrDefault(p => p.MAPHANCONG == txtmapc.Text);
                if (dbDelete != null)
                {
                    context.PHAN_CONG.Remove(dbDelete);
                    context.SaveChanges();
                    rf();
                }
            }
        }

        private void btnsua_Click(object sender, EventArgs e)
        {   
            DialogResult rs = MessageBox.Show("Chắc muốn sữa không","Thông Báo",MessageBoxButtons.OKCancel);
            if(rs == DialogResult.OK)
            {           
                Model1 cn = new Model1();
                var txtmapcvalue = txtmapc.Text;
                PHAN_CONG dbupdate = cn.PHAN_CONG.FirstOrDefault(p => p.MAPHANCONG == txtmapc.Text);
                if (dbupdate == null)
                {
                    MessageBox.Show("ko sữa mã phân công ");
                    return;
                }
                dbupdate.MAPHANCONG = txtmapc.Text;
                dbupdate.TENCA = txtTenCa.Text;
                dbupdate.CA = txtca.Text;
                cn.SaveChanges();
                clear();
                rf();

            }
            
        }

     

        private void dgsv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;
            txtmapc.Text = dgsv.Rows[rowIndex].Cells["maphancong"].Value.ToString();
            txtTenCa.Text = dgsv.Rows[rowIndex].Cells["tenca"].Value.ToString();
            txtca.Text = dgsv.Rows[rowIndex].Cells["ca"].Value.ToString();
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            var txtMapcValue = txtmapc.Text;
            var txttencaValue = txtTenCa.Text;
            var txtcaValue = txtca.Text;
           

            DialogResult result = MessageBox.Show("Chắc chắn muốn Thêm ca này?", "Thông báo", MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK)
            {

                if (rbthem() == false)
                {
                    return;
                }
                PHAN_CONG db = new PHAN_CONG();
                db.MAPHANCONG = txtMapcValue;
                db.TENCA = txttencaValue;
                db.CA = txtcaValue;                             
                Model1 context = new Model1();
                context.PHAN_CONG.Add(db);
                context.SaveChanges();
                clear();
                rf();
            }

        }
        private void clear()
        {
            txtca.Clear();
            txtmapc.Clear();
            txtTenCa.Clear();
        }
    }
}
