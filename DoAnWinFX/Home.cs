using DoAnWinFX.form;
using DoAnWinFX.RP;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DoAnWinFX
{
    public partial class Home : Form
    {
        String tensv = " ";
        String tkn = " ";
        String id = " ";
        public Home(Boolean value,String tensv,String tk,string idname)
        {
            InitializeComponent();
            ql(value);
            lblten.Text = tensv;
            tkn = tk;
         
            
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
        }
        private void OpenChildForm(Form childForm, object sender)
        {
            if (ActiveMdiChild != null)
            {
                ActiveMdiChild.Close();
            }

            var form = childForm as Form;
            if (form != null)
            {
                
                form.TopLevel = false; // Đặt vị trí bắt đầu ở giữa form cha
                form.FormBorderStyle = FormBorderStyle.None;
                form.Dock = DockStyle.Fill;
                Controls.Add(form);
                Tag = form;
                form.BringToFront();
                form.Show();             
            }
        }
        private void ql(Boolean value)
        {
            if (value)
            {
                lblcv.Text = "ADMIN";
            }
            if (!value)
            {
                lblcv.Text = "Nhân Viên";
            }
            btnqlma.Visible = value;
            btnqlnv.Visible = value;
           
           
            btndoanhthu.Visible = value;
            
        }

        private void btnqlnv_Click(object sender, EventArgs e)
        {
            OpenChildForm(new form.QLNV(), sender);
        }

        private void btnhome_Click(object sender, EventArgs e)
        {
          
            
        }

        private void btnqlma_Click(object sender, EventArgs e)
        {
            OpenChildForm(new form.QLMA(), sender);
        }

        private void btngoimon_Click(object sender, EventArgs e)
        {
            OpenChildForm(new form.Order(tkn), sender);
        }

        private void btndoanhthu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new form.DT(), sender);
        }

        private void btndoimatkhau_Click(object sender, EventArgs e)
        {
            DMK dmkForm = new DMK(tkn);
            OpenChildForm(dmkForm, sender);
        }

        private void btndangxuat_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            From1 otherForm = new From1();
            otherForm.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
   
}
