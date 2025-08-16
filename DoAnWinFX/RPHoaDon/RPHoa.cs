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

namespace DoAnWinFX.RPHoaDon
{
    public partial class RPHoa : Form
    {
        int mhd = 0;
        public RPHoa(int mahoadon)
        {
            InitializeComponent();
            mhd = mahoadon;
        }

        private void RPHoa_Load(object sender, EventArgs e)
        {


            Model1 db = new Model1();
            var listcthd = (
            from cthd in db.CTHDs
            where cthd.MAHOADON == mhd
            join ma in db.MONANs on cthd.MAMONAN equals ma.MAMONAN
            select new
            {
                TENMONAN = ma.TENMONAN,
                SOLUONG = cthd.SOLUONG,
                GIA = ma.GIA,
            }
            ).ToList();
            this.reportViewer1.LocalReport.ReportPath = "RPHD.rdlc";
            var reportDataSource = new ReportDataSource("DataSet1", listcthd);
            this.reportViewer1.LocalReport.SetParameters(new ReportParameter[] { new ReportParameter("pDate", DateTime.Now.ToString()) });
            this.reportViewer1.LocalReport.DataSources.Clear();
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource);
            this.reportViewer1.RefreshReport();
        }
    }
}
