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
    public partial class AddBan : Form
    {
        public AddBan()
        {
            InitializeComponent();
        }
        private void rf()
        {
            try
            {
                Model1 context = new Model1();
                List<BAN> listBan = context.BANs.ToList();
                BindGrid(listBan);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void BindGrid(List<BAN> listBan)
        {
            dgsv.Rows.Clear();
            foreach (var item in listBan)
            {
                int index = dgsv.Rows.Add();
                dgsv.Rows[index].Cells["maban"].Value = item.MABAN;
                dgsv.Rows[index].Cells["tenban"].Value = item.TENBAN;
                dgsv.Rows[index].Cells["trangthai"].Value = item.SLOT;
            }
        }


        private void AddBan_Load(object sender, EventArgs e)
        {
            rf();
        }
        private BAN TB(String TB)
        {
            Model1 context = new Model1();
            return context.BANs.Find(TB);
        }
        private bool rbthem()
        {
            if (txtmaban.Text == "" || txttenban.Text == "" )
            {
                return false;
                MessageBox.Show("Nhập Đủ Thông Tin");
            }

            BAN TK = TB(txtmaban.Text);
            if (TK != null)
            {
                MessageBox.Show("Mã Bàn Tồn Tại");
                return false;
            }


            return true;
        }
        private void btnthem_Click(object sender, EventArgs e)
        {
            var txtmabanvalue = txtmaban.Text;
            var txttenbanValue = txttenban.Text;
            DialogResult result = MessageBox.Show("Chắc chắn muốn Thêm bàn này?", "Thông báo", MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK)
            {

                if (rbthem() == false)
                {
                    return;
                }
                BAN db = new BAN();
                db.MABAN = txtmabanvalue;
                db.TENBAN = txttenbanValue;
                db.SLOT = "Trống";
                Model1 context = new Model1();
                context.BANs.Add(db);
                context.SaveChanges();
                clear();
                rf();
            }
        }
        private void clear()
        {
            txtmaban.Clear();
            txttenban.Clear();
            
        }

        private void dgsv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;
            txtmaban.Text = dgsv.Rows[rowIndex].Cells["maban"].Value.ToString();
            txttenban.Text = dgsv.Rows[rowIndex].Cells["tenban"].Value.ToString();
            
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Chắc chắn muốn xóa không?", "Thông báo", MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK)
            {
                Model1 context = new Model1();
                var txtmapcvalue = txtmaban.Text;
                BAN dbDelete = context.BANs.FirstOrDefault(p => p.MABAN == txtmaban.Text);
                if (dbDelete != null)
                {
                    context.BANs.Remove(dbDelete);
                    context.SaveChanges();
                    rf();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show("Chắc muốn sữa không", "Thông Báo", MessageBoxButtons.OKCancel);
            if (rs == DialogResult.OK)
            {
                Model1 cn = new Model1();
                var txtmabanvalue = txtmaban.Text;
                BAN dbupdate = cn.BANs.FirstOrDefault(p => p.MABAN == txtmaban.Text);
                if (dbupdate == null)
                {
                    MessageBox.Show("ko sữa mã Bàn ");
                    return;
                }
                dbupdate.MABAN = txtmaban.Text;
                dbupdate.TENBAN = txttenban.Text;             
                cn.SaveChanges();
                clear();
                rf();

            }
        }
    }
}
