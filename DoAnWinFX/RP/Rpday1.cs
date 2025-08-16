using DoAnWinFX.model;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

namespace DoAnWinFX.RP
{
    public partial class Rpday1 : Form
    {
        DateTime aDate;
        public Rpday1(DateTime selectedValue)
        {
            InitializeComponent();
            aDate = selectedValue;
        }

        private void Rpday1_Load(object sender, EventArgs e)
        {
            Model1 db = new Model1();
            HoaDon h = db.HoaDons.FirstOrDefault(p => p.XUATBILL == aDate.Date);
            Console.WriteLine(h);
            if (h == null)
            {
                MessageBox.Show("Không tìm thấy");
                return;
            }
            var listhd = (
            from hd in db.HoaDons
            where hd.XUATBILL == aDate.Date
            join ban in db.BANs on hd.MABAN equals ban.MABAN
            select new
            {
                TENBAN = ban.TENBAN,
                TONGTIEN = hd.TONGTIEN,
                NHANBILL = hd.NHANBILL,
                XUATBILL = hd.XUATBILL
            }
            ).ToList();
            this.reportViewer1.LocalReport.ReportPath = "Report1.rdlc";

            var reportDataSource = new ReportDataSource("DataSet1", listhd);
            this.reportViewer1.LocalReport.DataSources.Clear();
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource);
            this.reportViewer1.RefreshReport();
        }
    }
}
