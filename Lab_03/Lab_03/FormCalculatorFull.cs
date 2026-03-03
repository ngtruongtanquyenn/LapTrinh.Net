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

namespace Lab_03
{
    public partial class FormCalculatorFull : Form
    {
        double so1 = 0, so2 = 0;
        double ketqua = 0;
        char pt;
        char error = 'E';
        public FormCalculatorFull()
        {
            InitializeComponent();
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            txtNhap.Text += "0";
        }

        private void btnDau_Click(object sender, EventArgs e)
        {
            so1 =double.Parse(txtNhap.Text);
            so1 *= -1;
            txtNhap.Text = so1.ToString();
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            txtNhap.Text = "";
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            txtNhap.Text += "1";
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            txtNhap.Text += "2";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            txtNhap.Text += "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            txtNhap.Text += "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            txtNhap.Text += "5";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            txtNhap.Text += "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            txtNhap.Text += "7";
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            txtNhap.Text += "8";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            txtNhap.Text += "9";
        }

        private void btnCong_Click(object sender, EventArgs e)
        {
            pt = '+';
            so1 = double.Parse(txtNhap.Text);
            txtNhap.Text = " ";
        }

        private void btnTru_Click(object sender, EventArgs e)
        {
            pt = '-';
            so1 = double.Parse(txtNhap.Text);
            txtNhap.Text = " ";
        }

        private void btnNhan_Click(object sender, EventArgs e)
        {
            pt = '*';
            so1 = double.Parse(txtNhap.Text);
            txtNhap.Text = " ";
        }

        private void btnChia_Click(object sender, EventArgs e)
        {
            pt = '/';
            so1 = double.Parse(txtNhap.Text);
            txtNhap.Text = " ";
        }

        public void Tinh(double n1, double n2,double pt)
        {
            switch (pt)
            {
                case '+':
                    ketqua = n1 + n2;
                    break;
                case '-':
                    ketqua = n1 - n2;
                    break;
                case '*':
                    ketqua = n1 * n2;
                    break;
                case '/':
                    if (n2 == 0)
                    {
                        MessageBox.Show("Khong The Thuc hien!!!");
                    }
                    else
                    {
                        ketqua = n1 / n2;
                    }
                    break;
            }
            txtNhap.Text = ketqua.ToString();
        }

        private void btnBang_Click(object sender, EventArgs e)
        {
            so2 = double.Parse(txtNhap.Text);
            Tinh(so1, so2, pt);
        }
    }
}
