using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_03
{
    public partial class FormUocBoi : Form
    {
        public FormUocBoi()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private int timUSCLN(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (a != b)
            {
                if (a > b)
                    a -= b;
                else
                    b -= a;
            }
            return a;
        }

        private int timBSCNN(int a, int b)
        {
            return (a * b) / timUSCLN(a, b);
        }


        private void btnTim_Click(object sender, EventArgs e)
        {
            int a = int.Parse(txtA.Text);
            int b = int.Parse(txtB.Text);
            if (rdUSCNL.Checked)
            {
                txtKetQua.Text = timUSCLN(a, b).ToString();
            }
            else if (rdBscnn.Checked)
            {
                txtKetQua.Text = timBSCNN(a, b).ToString();
            }
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            txtA.Text = " ";
            txtB.Text = " ";
            txtKetQua.Text = " ";
            rdBscnn.Checked = false;
            rdUSCNL.Checked = false;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Ban co muon thoat khong", "Thong Bao", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
