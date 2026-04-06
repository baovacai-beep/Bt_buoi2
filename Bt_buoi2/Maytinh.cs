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
    public partial class Maytinh : Form
    {
        double resultValue = 0;      // Lưu giá trị số thứ nhất
        string operationPerformed = ""; // Lưu phép tính đang chọn (+, -, *, /)
        bool isOperationPerformed = false; 
        double memoryValue = 0;      
        int mrcClickCount = 0;       

        public Maytinh()
        {
            InitializeComponent();
        }

        private void Maytinh_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button_num_clicks(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (txtDisplay.Text == "0" || isOperationPerformed)
            {
                txtDisplay.Clear();
            }
            isOperationPerformed = false;

            if (btn.Text == ".")
            {
                if (!txtDisplay.Text.Contains("."))
                {
                    txtDisplay.Text = txtDisplay.Text + btn.Text;
                }
            }
            else
            {
                if (txtDisplay.Text.Length < 12)
                {
                    txtDisplay.Text = txtDisplay.Text + btn.Text;
                }
            }
            mrcClickCount = 0; 
        }

        private void pheptinh_clicks(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            if (resultValue != 0)
            {
                btnbang.PerformClick();
                operationPerformed = button.Text;
                isOperationPerformed = true;
            }
            else
            {
                operationPerformed = button.Text;
                resultValue = double.Parse(txtDisplay.Text);
                isOperationPerformed = true;
            }
        }

        private void btnbang_Click(object sender, EventArgs e)
        {
            double secondValue = double.Parse(txtDisplay.Text);

            switch (operationPerformed)
            {
                case "+":
                    txtDisplay.Text = (resultValue + secondValue).ToString();
                    break;
                case "-":
                    txtDisplay.Text = (resultValue - secondValue).ToString();
                    break;
                case "×": 
                    txtDisplay.Text = (resultValue * secondValue).ToString();
                    break;
                case "÷":
                    if (secondValue != 0)
                        txtDisplay.Text = (resultValue / secondValue).ToString();
                    else
                        MessageBox.Show("Không thể chia cho 0 đâu nhé ~");
                    break;
                default:
                    break;
            }
            resultValue = double.Parse(txtDisplay.Text);
            operationPerformed = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            resultValue = 0;
            operationPerformed = "";
        }

        private void btnc_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
        }

        private void btnMcong_Click(object sender, EventArgs e)
        {
            memoryValue += double.Parse(txtDisplay.Text);
            lblMemoryStatus.Visible = true; 
            isOperationPerformed = true;
        }

        private void btnMtru_Click(object sender, EventArgs e)
        {
            memoryValue -= double.Parse(txtDisplay.Text);
            isOperationPerformed = true;
        }

        private void btnMC_Click(object sender, EventArgs e)
        {
            memoryValue = 0;
            lblMemoryStatus.Visible = false;
        }

        private void btnMR_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = memoryValue.ToString();
            isOperationPerformed = true;

        }
    }
    
}
