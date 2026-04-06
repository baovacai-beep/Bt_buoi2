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
    public partial class Formbt2 : Form
    {
        public Formbt2()
        {
            InitializeComponent();
            this.btnkq.Click += new System.EventHandler(this.btnkq_Click);
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtHoten.Clear();        // Xóa ô nhập
            txtketqua.Clear();      // Xóa ô kết quả
            radchuthuong.Checked = false; // Bỏ chọn radio button
            radchuhoa.Checked = false;
            txtHoten.Focus();       // Đưa con trỏ về ô nhập liệu
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnkq_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoten.Text;

            if (string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show("Vui lòng nhập họ và tên!", "Thông báo");
                return;
            }

            if (radchuthuong.Checked)
            {
                // Chuyển sang chữ thường
                txtketqua.Text = hoTen.ToLower();
            }
            else if (radchuhoa.Checked)
            {
                // Chuyển sang CHỮ IN HOA
                txtketqua.Text = hoTen.ToUpper();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn kiểu chữ muốn đổi!", "Nhắc nhở");
            }
        }
    }
}
