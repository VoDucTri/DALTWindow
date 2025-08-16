using DoAnWinFX.DTOBill;
using DoAnWinFX.model;
using DoAnWinFX.RPHoaDon;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAnWinFX.form
{
    public partial class Order : Form
    {
        
        public static int banwith = 80;
        public static int banH = 80;
        String id = " ";
        private Model1 db;
        private List<DTO> hoaDonDTOs;
        public Order(String tk)
        {
            InitializeComponent();
            db = new Model1();
            id = tk;    
            updown.Minimum = -100;
            loadtable();
            loadloai();
            shownv();
            loadbanchuyen();
            cbbloai.SelectedIndexChanged += cbbloai_SelectedIndexChanged;
        }

        #region xuatbillshowbillshownv
        void showbill(String id)
        {
            listView1.Items.Clear();
            listView1.Controls.Clear();
            hoaDonDTOs = new List<DTO>();
            double tong = 0;
            var hoaDonQuery = from h in db.HoaDons
                              join c in db.CTHDs on h.MAHOADON equals c.MAHOADON
                              join m in db.MONANs on c.MAMONAN equals m.MAMONAN
                              join l in db.LOAIs on m.MALOAI equals l.MALOAI
                              where h.MABAN == id && h.STATUS == 0
                              select new DTO
                              {
                                  TENMONAN = m.TENMONAN,
                                  SOLUONG = c.SOLUONG,
                                  GIA = m.GIA,
                                  TONGTIEN = (double)c.SOLUONG * m.GIA,

                              };

            hoaDonDTOs = hoaDonQuery.ToList();

            if (hoaDonDTOs.Count > 0)
            {
                CultureInfo culture = new CultureInfo("vi-VN");
                Thread.CurrentThread.CurrentCulture = culture;
                foreach (var ITA in hoaDonDTOs)
                {

                    ListViewItem item = new ListViewItem(ITA.TENMONAN);
                    item.SubItems.Add(ITA.SOLUONG.ToString());
                    item.SubItems.Add(ITA.GIA.ToString("C"));
                    item.SubItems.Add(ITA.TONGTIEN.ToString("C")); // Hiển thị tổng tiền dựa trên số lượng và giá

                    tong += ITA.TONGTIEN;
                    listView1.Items.Add(item);
                }


                txttong.Text = tong.ToString("C");
            }
            else
            {
                txttong.Text = tong.ToString("C");
            }
        }
        private void Order_Load(object sender, EventArgs e)
        {

        }
        void shownv()
        {
            List<PHANQUYEN> listpq = new List<PHANQUYEN>();
            var query = from pq in db.PHANQUYENs
                        where pq.MANHANVIEN == id
                        select pq;
            listpq = query.ToList();


            PHANQUYEN selectedPhanquyen = listpq.FirstOrDefault();

            if (selectedPhanquyen != null)
            {
                txtten.Text = selectedPhanquyen.TENNHANVIEN;
            }
            else
            {
                txtten.Text = "";
                txtten.Tag = null;
            }
        }


        void xuatbill(String id)
        {
            var xuatbillquery = db.HoaDons.Where(h => h.MABAN == id && h.STATUS == 0).FirstOrDefault();

            if (xuatbillquery != null)
            {
                xuatbillquery.STATUS = 1;
                xuatbillquery.XUATBILL = DateTime.Now;
                db.SaveChanges();
            }
            else
            {
                MessageBox.Show("Không tìm thấy hóa đơn để xuất.");
            }
        }
        #endregion
        #region Ban

        private void UpdateTableStatus(string maBan, string Status)
        {
            var tableToUpdate = db.BANs.FirstOrDefault(b => b.MABAN == maBan);
            if (tableToUpdate != null)
            {
                tableToUpdate.SLOT = Status;
                db.SaveChanges();
            }
        }
        public List<BAN> Loadbanlist()
        {
            Model1 db = new Model1();
            List<BAN> banlist = new List<BAN>();
            var query = from ban in db.BANs
                        select ban;
            return query.ToList();
        }
        void loadtable()
        {
            flw1.Controls.Clear();
            List<BAN> banlist = Loadbanlist();
            listView1.View = View.Details;
            listView1.Columns.Clear();
            listView1.Columns.Add("Tên Món Ăn", 100);
            listView1.Columns.Add("Số Lượng", 100);
            listView1.Columns.Add("Gía", 100);
            listView1.Columns.Add("Thành Tiền", 150);
            // Đặt các thông tin bàn vào từng nút
            foreach (var ban in banlist)
            {
                Button button = new Button() { Width = banwith, Height = banH };
                button.Text = ban.TENBAN + "\n" + ban.SLOT;
                button.Tag = ban;
                button.Click += TableButton_Click; // Đặt sự kiện Click cho nút
                flw1.Controls.Add(button);
                switch (ban.SLOT)
                {
                    case "Trống":
                        button.BackColor = Color.Aqua;
                        break;
                    default:
                        button.BackColor = Color.LightGreen;
                        break;

                }
            }


            void TableButton_Click(object sender, EventArgs e)
            {
                Button button = (Button)sender;
                BAN selectedBan = (BAN)button.Tag;
                String idban = selectedBan.MABAN;
                listView1.Tag = selectedBan;
                showbill(idban);
            }

        }
        void loadbanchuyen()
        {
            List<BAN> listbanchuyen = new List<BAN>();
            var query = from c in db.BANs
                        where c.SLOT == "Trống"
                        select c;
            listbanchuyen = query.ToList();
            ccbcb.DisplayMember = "TENBAN";
            ccbcb.ValueMember = "MABAN";
            ccbcb.DataSource = listbanchuyen;

        }
        #endregion
        #region comboxmonan
        void loadloai()
        {
            List<LOAI> listloai = new List<LOAI>();
            var query = from loai in db.LOAIs
                        select loai;
            listloai = query.ToList();
            cbbloai.DisplayMember = "TenLoai";
            cbbloai.ValueMember = "MALOAI";
            cbbloai.DataSource = listloai;
        }
        void loadmonanloaiid(String id)
        {
            List<MONAN> listmonan = new List<MONAN>();
            var query = from monan in db.MONANs
                        where monan.MALOAI == id
                        select monan;
            listmonan = query.ToList();
            cbbmonan.DisplayMember = "TenMonan";
            cbbmonan.ValueMember = "MAMONAN";
            cbbmonan.DataSource = listmonan;

        }
        private void cbbloai_SelectedIndexChanged(object sender, EventArgs e)
        {
            String id = "";
            ComboBox cb = sender as ComboBox;
            if (cb.SelectedItem != null)
            {
                LOAI selectedLoai = cb.SelectedItem as LOAI;
                string loaiId = selectedLoai.MALOAI;
                loadmonanloaiid(loaiId);
            }
        }
        #endregion
        #region btn
        private void btnthemmon_Click(object sender, EventArgs e)
        {
            BAN table = listView1.Tag as BAN;
            if (table != null)
            {
                MONAN selectedMonAn = cbbmonan.SelectedItem as MONAN;
                int sl = (int)updown.Value;
                double giaMonAn = selectedMonAn.GIA;
                double tongTienChiTiet = giaMonAn * sl;

                if (selectedMonAn == null)
                {
                    MessageBox.Show("Chọn Món Ăn");
                    return;
                }

                // Kiểm tra xem bàn đã có hóa đơn chưa
                var h = db.HoaDons.FirstOrDefault(hd => hd.MABAN == table.MABAN && hd.STATUS == 0);
                if (h != null)
                {
                    // Hóa đơn đã tồn tại thì update
                    var existingOrderDetail = db.CTHDs.FirstOrDefault(c => c.MAHOADON == h.MAHOADON && c.MAMONAN == selectedMonAn.MAMONAN);
                    var existingOrderDetail1 = db.HoaDons.FirstOrDefault(c => c.MAHOADON == h.MAHOADON);
                    if (existingOrderDetail != null)
                    {
                        existingOrderDetail.SOLUONG += sl;
                        h.TONGTIEN += tongTienChiTiet;
                        if (existingOrderDetail.SOLUONG == 0)
                        {
                            db.CTHDs.Remove(existingOrderDetail);
                            db.HoaDons.Remove(existingOrderDetail1);
                            UpdateTableStatus(table.MABAN, "Trống");
                            db.SaveChanges();

                        }
                    }
                    else
                    {
                        if (sl <= 0)
                        {
                            MessageBox.Show("Nhập số lượng");
                        }
                        else
                        {
                            var newOrderDetail = new CTHD
                            {
                                MAMONAN = selectedMonAn.MAMONAN,
                                SOLUONG = sl,
                            };

                            h.CTHDs.Add(newOrderDetail);
                            h.TONGTIEN += tongTienChiTiet;
                            UpdateTableStatus(table.MABAN, "Có Người");

                        }
                    }
                    db.SaveChanges();
                    loadtable();
                }
                else
                {
                    // Hóa đơn chưa tồn tại, tạo mới hóa đơn và chi tiết
                    if (sl <= 0)
                    {
                        MessageBox.Show("Chọn Số Lượng cần gọi");
                        return;
                    }
                    var newOrder = new HoaDon
                    {
                        NHANBILL = DateTime.Now,
                        XUATBILL = null,
                        MABAN = table.MABAN,
                        STATUS = 0,
                        TONGTIEN = tongTienChiTiet,
                    };
                    var newOrderDetail = new CTHD
                    {
                        MAMONAN = selectedMonAn.MAMONAN,
                        SOLUONG = sl,
                        MANHANVIEN = id,
                    };

                    newOrder.CTHDs.Add(newOrderDetail);
                    db.HoaDons.Add(newOrder);
                    UpdateTableStatus(table.MABAN, "Có Người");
                    db.SaveChanges();
                    loadtable();
                }

                showbill(table.MABAN);
            }
            else
            {
                MessageBox.Show("Chọn Bàn để đặt món");
            }

        }
        private void btnthanhtoan_Click(object sender, EventArgs e)
        {
            BAN table = listView1.Tag as BAN;
            var h = db.HoaDons.FirstOrDefault(hd => hd.MABAN == table.MABAN && hd.STATUS == 0);
            if (h != null)
            {
                DialogResult result = MessageBox.Show("Bạn Có Muốn In Hóa Đơn Cho Bàn Này : " + table.TENBAN, "Thông báo", MessageBoxButtons.OKCancel);
                if (result == DialogResult.Cancel)
                {
                    UpdateTableStatus(table.MABAN, "Trống");
                    db.SaveChanges();

                    loadtable();
                    xuatbill(h.MABAN);
                    showbill(table.MABAN);
                }
                if (result == DialogResult.OK)
                {
                    UpdateTableStatus(table.MABAN, "Trống");
                    db.SaveChanges();
                    loadtable();
                    xuatbill(h.MABAN);
                    showbill(table.MABAN);
                    RPHoa otherForm = new RPHoa(h.MAHOADON);
                    otherForm.ShowDialog();
                }
            }
        }
        private void btnchuyen_Click(object sender, EventArgs e)
        {
            BAN ban = listView1.Tag as BAN;
            BAN ccbban = ccbcb.SelectedItem as BAN;

            if (ban != null && ccbban != null)
            {
                var sourceTableHoaDon = db.HoaDons.FirstOrDefault(hd => hd.MABAN == ban.MABAN && hd.STATUS == 0);
                if (sourceTableHoaDon != null)
                {

                    UpdateTableStatus(ban.MABAN, "Trống");

                    UpdateTableStatus(ccbban.MABAN, "Có Người");

                    sourceTableHoaDon.MABAN = ccbban.MABAN;
                    db.SaveChanges();
                    loadbanchuyen();
                    loadtable();
                    showbill(ccbban.MABAN);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy hóa đơn để chuyển.");
                }
            }
            else
            {
                MessageBox.Show("Chọn bàn nguồn và bàn đích để chuyển.");
            }
        }

        private void btnthemban_Click(object sender, EventArgs e)
        {
            AddBan otherform = new AddBan();
            otherform.ShowDialog();
        }

        #endregion
    }
}
