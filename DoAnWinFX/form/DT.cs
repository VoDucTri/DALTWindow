using DoAnWinFX.DTOBill;
using DoAnWinFX.model;
using DoAnWinFX.RP;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAnWinFX.form
{
    public partial class DT : Form
    {
        private List<DTODT> CTHDs;
        private Model1 db;
        private DateTime startDate;
        private DateTime endDate;
        public DT()
        {
            InitializeComponent();
            db = new Model1();
        }

        private void Tongtien(List<HoaDon> listHoaDon)
        {

            Double total = 0;
            CultureInfo culture = new CultureInfo("vi-VN");
            Thread.CurrentThread.CurrentCulture = culture;
            foreach (var hoaDon in listHoaDon)
            {
                total += hoaDon.TONGTIEN;
            }
            dgvDoanhThu.Rows.Add("Tổng tiền", total.ToString("c"));

        }
        private void BindGridForBanAndHoaDon(List<BAN> listBan, List<HoaDon> listHoaDon)
        {
            dgvDoanhThu.Rows.Clear();
            CTHDs = new List<DTODT>();
            var joinedData = from ban in listBan
                             join hoaDon in listHoaDon on ban.MABAN equals hoaDon.MABAN
                             select new DTODT
                             {
                                 TENBAN = ban.TENBAN,
                                 TONGTIEN = hoaDon.TONGTIEN,
                                 NHANBILL = hoaDon.NHANBILL,
                                 XUATBILL = (DateTime)hoaDon.XUATBILL
                             };
            CultureInfo culture = new CultureInfo("vi-VN");
            Thread.CurrentThread.CurrentCulture = culture;
            foreach (var hoaDon in joinedData)
            {
                CTHDs.Add(hoaDon);
                int index = dgvDoanhThu.Rows.Add(
                    hoaDon.TENBAN,
                    hoaDon.TONGTIEN.ToString("c"),
                    hoaDon.NHANBILL.ToString("yyyy-MM-dd"),
                    hoaDon.XUATBILL.ToString("yyyy-MM-dd")
                );

            }
            Tongtien(listHoaDon);
        }

        private void DT_Load(object sender, EventArgs e)
        {
            try
            {
                Model1 db = new Model1();
                List<BAN> listBan = db.BANs.ToList();
                List<HoaDon> listHoaDon = db.HoaDons.Where(h => h.XUATBILL != null).ToList();
                BindGridForBanAndHoaDon(listBan, listHoaDon);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btTimKiem_Click(object sender, EventArgs e)
        {
            startDate = dtpNhap.Value.Date;
            endDate = dtpXuat.Value.Date;

            if (startDate > endDate)
            {
                MessageBox.Show("Ngày bắt đầu không thể lớn hơn ngày kết thúc.");
                return;
            }
            else
            {
                List<BAN> listBan = db.BANs.ToList();
                List<HoaDon> listHoaDon = db.HoaDons.Where(h => h.NHANBILL >= startDate && h.XUATBILL <= endDate && h.XUATBILL != null).ToList();
                BindGridForBanAndHoaDon(listBan, listHoaDon);
            }
        }

        private void xuatrp_Click(object sender, EventArgs e)
        {
            DateTime selectedValue = (DateTime)datexuatrp.Value;
            Rpday1 otherForm = new Rpday1(selectedValue);
            otherForm.ShowDialog();
        }
    }
}

