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
    public partial class Formbt3 : Form
    {
        public Formbt3()
        {
            InitializeComponent();
            this.btnCompare.Click += new System.EventHandler(this.btnCompare_Click);
            this.btnCOMPARE2.Click += new System.EventHandler(this.btnCOMPARE2_Click);
            this.btnConcat.Click += new System.EventHandler(this.btnConcat_Click);
            this.btnIndexOf.Click += new System.EventHandler(this.btnIndexOf_Click);
            this.btnInsert.Click += new System.EventHandler(this.btnInsert_Click);
            this.btnSubstring.Click += new System.EventHandler(this.btnSubstring_Click);
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            this.btnDung.Click += new System.EventHandler(this.btnDung_Click);
        }

        private void Formbt3_Load(object sender, EventArgs e)
        {

        }
        private void btnCompare_Click(object sender, EventArgs e)
        {
            int kq = string.Compare(txtS1.Text, txtS2.Text, false);
            if (kq == 0)
            {
                lblKQ.Text = "Kết quả Compare (có phân biệt): Bằng nhau";
            }
            else
            {
                lblKQ.Text = "Kết quả Compare (có phân biệt): Khác nhau";
            }
        }

        private void btnCOMPARE2_Click(object sender, EventArgs e)
        {
            int kq = string.Compare(txtS1.Text, txtS2.Text, true);
            if (kq == 0)
            {
                lblKQ.Text = "Kết quả COMPARE (không phân biệt): Bằng nhau";
            }
            else
            {
                lblKQ.Text = "Kết quả COMPARE (không phân biệt): Khác nhau";
            }
        }

        private void btnConcat_Click(object sender, EventArgs e)
        {
            lblKQ.Text = "Kết quả nối chuỗi: " + string.Concat(txtS1.Text, txtS2.Text);
        }

        private void btnIndexOf_Click(object sender, EventArgs e)
        {
            int pos = txtS1.Text.IndexOf(txtS2.Text);
            if (pos != -1)
            {
                string chuoiMoi = txtS1.Text.Replace(txtS2.Text, "CHỖ NÀY");
                lblKQ.Text = $"Vị trí xuất hiện S2: {pos}\nChuỗi sau khi thay thế: {chuoiMoi}";
            }
            else
            {
                lblKQ.Text = "Không tìm thấy chuỗi S2 trong S1";
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            string s1 = txtS1.Text.Trim();
            string s2 = txtS2.Text;

            int firstSpace = s1.IndexOf(" ");
            int lastSpace = s1.LastIndexOf(" ");

            if (firstSpace != -1 && lastSpace != -1)
            {
                string temp = s1.Insert(firstSpace + 1, s2 + " ");

                int newLastSpace = temp.LastIndexOf(" ");
                string finalKq = temp.Insert(newLastSpace + 1, s2 + " ");

                lblKQ.Text = "Kết quả chèn: " + finalKq;
            }
            else
            {
                lblKQ.Text = "S1 cần ít nhất 2 từ (1 khoảng trắng) để thực hiện chèn.";
            }
        }

        private void btnSubstring_Click(object sender, EventArgs e)
        {
            string target = "TRÌNH XỬ LÍ"; // Khớp với chữ "LÍ" (i ngắn) trong Designer của bạn
            int pos = lblTieuDe.Text.IndexOf(target);

            if (pos != -1)
            {
                lblTieuDe.Text = lblTieuDe.Text.Remove(pos, target.Length);
                lblKQ.Text = $"Đã tìm thấy '{target}' tại vị trí {pos} và tiến hành xóa.";
            }
            else
            {
                lblKQ.Text = "Không tìm thấy cụm từ 'TRÌNH XỬ LÍ' trong tiêu đề.";
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtS1.Clear();
            txtS2.Clear();
            lblKQ.Text = "Kết quả:";
            txtS1.Focus();
        }

        private void btnDung_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}

