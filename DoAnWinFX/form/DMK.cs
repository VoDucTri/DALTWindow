using DoAnWinFX.model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Remoting.Contexts;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAnWinFX.form
{
    public partial class DMK : Form
    {
        String tknv = "";
        public DMK(String tkn)
        {
            InitializeComponent();
            tknv = tkn;
        }
        private bool rbthem()
        {
            if (txtnlaipass.Text == "" || txtpasscu.Text == "" || txtpassmoi.Text == "" )
            {
                MessageBox.Show("Nhập Đủ thông tin đổi mật khẩu");
                return false;
            }
            return true;
        }
        private void clear()
        {
            txtnlaipass.Clear();    
            txtpasscu.Clear();  
            txtpassmoi.Clear();
        }
            private void btndoi_Click(object sender, EventArgs e)
        {
            Model1 db = new Model1();
            var txtpasscuvalue = txtpasscu.Text;
            var txtpassmoivalue = txtpassmoi.Text;
            var txtnlaivalue = txtnlaipass.Text;
            PHANQUYEN user = db.PHANQUYENs.Where(u => u.TAIKHOAN == tknv && u.MATKHAU == txtpasscuvalue).FirstOrDefault();
            DialogResult result = MessageBox.Show("Chắc chắn muốn Đổi Mật Khẩu?", "Thông báo", MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK)
            {
                if(rbthem() == false)
                {
                    return;
                }
                if (user != null)
                {
                    if (txtpassmoivalue == txtnlaivalue)
                    {

                        PHANQUYEN dbUpdate = db.PHANQUYENs.FirstOrDefault(p => p.TAIKHOAN == user.TAIKHOAN);


                        if (dbUpdate != null)
                        {
                            dbUpdate.MATKHAU = txtpassmoivalue;
                            db.SaveChanges();
                            clear();
                            MessageBox.Show("Đổi Mật Khẩu Thành Công");
                        }
                    }
                    else if(txtpassmoivalue != txtnlaivalue)
                    {
                        MessageBox.Show("Mật Khẩu xác nhận không khớp");
                    }
                }
                else if (user == null)
                {
                    MessageBox.Show("Mật Khẩu cũ không khớp");
                }
            }
        }

        private void DMK_Load(object sender, EventArgs e)
        {
            txtpasscu.Text = "";
            txtnlaipass.Text = "";
            txtpassmoi.Text = "";
            txtpasscu.PasswordChar = '*';
            txtnlaipass.PasswordChar = '*';
            txtpassmoi.PasswordChar = '*';
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {

                txtpasscu.PasswordChar = '\0';
            }
            else
            {
                txtpasscu.PasswordChar = '*';
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {

                txtpassmoi.PasswordChar = '\0';
            }
            else
            {
                txtpassmoi.PasswordChar = '*';
            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked)
            {

                txtnlaipass.PasswordChar = '\0';
            }
            else
            {
                txtnlaipass.PasswordChar = '*';
            }
        }
    }
}
