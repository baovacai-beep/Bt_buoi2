using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bt_buoi2
{
    public partial class Formbt4 : Form
    {
        public Formbt4()
        {
            InitializeComponent();
            this.btninloigioithieu.Click += new EventHandler(this.btninloigioithieu_Click);
            this.btnHolot.Click += new EventHandler(this.btnHolot_Click);
            this.btnten.Click += new EventHandler(this.btnten_Click);
            this.btndemtu.Click += new EventHandler(this.btndemtu_Click);
            this.btnhoadautu.Click += new EventHandler(this.btnhoadautu_Click);
            this.btnxoa.Click += new EventHandler(this.btnxoa_Click);
            this.btndung.Click += new EventHandler(this.btndung_Click);
        }
        private XuLyHoTen TaoDoiTuong()
        {
            return new XuLyHoTen(txthoten.Text);
        }

        private void btninloigioithieu_Click(object sender, EventArgs e)
        {
            XuLyHoTen obj = TaoDoiTuong();
            lblkq.Text = obj.InLoiGioiThieu();
        }

        private void btnHolot_Click(object sender, EventArgs e)
        {
            XuLyHoTen obj = TaoDoiTuong();
            lblkq.Text = "Họ lót là: " + obj.LayHoLot();
        }

        private void btnten_Click(object sender, EventArgs e)
        {
            XuLyHoTen obj = TaoDoiTuong();
            lblkq.Text = "Tên là: " + obj.LayTen();
        }

        private void btndemtu_Click(object sender, EventArgs e)
        {
            XuLyHoTen obj = TaoDoiTuong();
            lblkq.Text = "Số lượng từ: " + obj.DemTu().ToString();
        }

        private void btnhoadautu_Click(object sender, EventArgs e)
        {
            XuLyHoTen obj = TaoDoiTuong();
            string chuoiChuanHoa = obj.HoaDauTu();

            txthoten.Text = chuoiChuanHoa; // Ghi ngược lại ô nhập cho đẹp
            lblkq.Text = "Đã chuẩn hóa thành: " + chuoiChuanHoa;
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            txthoten.Clear();
            lblkq.Text = " ";
            txthoten.Focus();
        }

        private void btndung_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("Bạn có muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblkq_Click(object sender, EventArgs e)
        {

        }
    }
}
