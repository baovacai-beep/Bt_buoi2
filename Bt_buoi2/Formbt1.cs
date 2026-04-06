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
    public partial class Formbt1 : Form
    {
        public Formbt1()
        {
            InitializeComponent();
        }
        private int TimUSCLN(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            if (a == 0 || b == 0) return a + b;
            while (a != b)
            {
                if (a > b) a = a - b;
                else b = b - a;
            }
            return a;
        }
        private void btnthuchien_Click(object sender, EventArgs e)
        {
            lstKetQua.Items.Clear();

            // Kiểm tra dữ liệu đầu vào có phải là số nguyên không
            if (!int.TryParse(txtso1.Text, out int n1) || !int.TryParse(txtso2.Text, out int n2))
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ vào 2 ô!", "Thông báo");
                return;
            }

            // Xử lý theo lựa chọn của người dùng
            if (radUSCLN.Checked)
            {
                int kq = TimUSCLN(n1, n2);
                lstKetQua.Items.Add($"USCLN của {n1} và {n2} là: {kq}");
            }
            else if (radTatCaUSC.Checked)
            {
                int uscln = TimUSCLN(n1, n2);
                lstKetQua.Items.Add($"Các ước số chung của {n1} và {n2} là:");

                // Duyệt từ 1 đến USCLN để tìm tất cả các ước chung
                for (int i = 1; i <= uscln; i++)
                {
                    if (n1 % i == 0 && n2 % i == 0)
                    {
                        lstKetQua.Items.Add(i);
                    }
                }
            }
            else
            {
                MessageBox.Show("Bạn chưa chọn phương thức tìm kiếm (USCLN hay Tất cả USC)!", "Nhắc nhở");
            }
        }
    }
}
