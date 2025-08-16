using DoAnWinFX.model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DoAnWinFX
{
    public partial class From1 : Form
    {
        public From1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            login();
        }
        private void login()
        {
            try
            {
                String uid = txtusername.Text;
                String pwd = txtpass.Text;

                if (uid == "" && pwd == "")
                {
                    MessageBox.Show("vui lòng nhập đủ thông tin");
                }
                else if (uid == "")
                {
                    MessageBox.Show("Tai khoan ko dc de trong");
                }
                else if (pwd == "")
                {
                    MessageBox.Show("mat khau ko dc de trong");
                }
                Model1 db = new Model1();
                PHANQUYEN user = db.PHANQUYENs.Where(u => u.TAIKHOAN == uid && u.MATKHAU == pwd).FirstOrDefault();
                if (rb() == false)
                {
                    return;
                }
                if (user != null)
                {
                    string employeeName = user.TENNHANVIEN;
                    string idname = user.MANHANVIEN;
                    String tk = user.TAIKHOAN;
                    Boolean bitValue = user.ROLE;
                    Home form2 = new Home(bitValue, employeeName, idname, tk);
                    this.Visible = false;
                    form2.ShowDialog();

                }else if (user == null)
                {
                    MessageBox.Show("Sai thong tin");
                }
            }
            catch (Exception ex) { 
            }
        }
        private bool rb()
        {
            String uid = txtusername.Text;
            String pwd = txtpass.Text;
            if (uid == "" || pwd == "")
            {
                MessageBox.Show("nhap day du thong tin");
                return false;
            }
            Model1 db = new Model1();
            PHANQUYEN tk = db.PHANQUYENs.FirstOrDefault(u => u.TAIKHOAN == uid);
            if (tk == null)
            {
                MessageBox.Show("Tài Khoản Sai");
                return false;
            }
            PHANQUYEN mk = db.PHANQUYENs.FirstOrDefault(u => u.MATKHAU == pwd);
            if (mk == null)
            {
                MessageBox.Show("Mật Khẩu Sai");
                return false;
            }
            return true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtpass.Text = "";
            txtpass.PasswordChar = '*';
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {

                txtpass.PasswordChar = '\0';
            }
            else
            {
                txtpass.PasswordChar = '*';
            }
        }

        private void txtpass_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtusername_TextChanged(object sender, EventArgs e)
        {

        }
    }

    }


