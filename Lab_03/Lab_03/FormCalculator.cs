namespace Lab_03
{
    public partial class FormCalculator : Form
    {
        public FormCalculator()
        {
            InitializeComponent();
        }

        private void txtSoM_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double n = double.Parse(txtSoN.Text);
            double m = double.Parse(txtSoM.Text);
            double Tong = n + m;
            txtKetQua.Text = Tong.ToString();
        }

        private void btnTru_Click(object sender, EventArgs e)
        {
            double n = double.Parse(txtSoN.Text);
            double m = double.Parse(txtSoM.Text);
            double Tong = n - m;
            txtKetQua.Text = Tong.ToString();
        }

        private void btnNhan_Click(object sender, EventArgs e)
        {
            double n = double.Parse(txtSoN.Text);
            double m = double.Parse(txtSoM.Text);
            double Tong = n * m;
            txtKetQua.Text = Tong.ToString();
        }

        private void btnChia_Click(object sender, EventArgs e)
        {
            double n = double.Parse(txtSoN.Text);
            double m = double.Parse(txtSoM.Text);
            if( m != 0)
            {
                double Tong = n / m;
                txtKetQua.Text= Tong.ToString();
            }
            else
            {
                txtKetQua.Text = "Khong the thuc hien";
            }
            
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtSoN.Text = " ";
            txtSoM.Text = " ";
            txtKetQua.Text = " ";
        }

        private void btnOut_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
