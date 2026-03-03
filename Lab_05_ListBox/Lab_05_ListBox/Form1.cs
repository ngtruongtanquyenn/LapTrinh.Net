namespace Lab_05_ListBox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Close();
            }


        }

        private void GetPay()
        {
            //kiem tra ten khac hang
            if (string.IsNullOrWhiteSpace(txtKhachHang.Text))
            {
                MessageBox.Show("Vui Long Nhap ten khach hang", "Thong bao");
                return;
            }

            double total = 0;
            if (ckbCaoVoi.Checked) total += 100000;
            if (ckbTayTrang.Checked) total += 500000;
            if (ckbChupHinh.Checked) total += 250000;

            total += ((int)numericUpDown1.Value * 80000);
            txtTongTien.Text = total.ToString();
        }

        private void btnTinhTien_Click(object sender, EventArgs e)
        {
            GetPay();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string info = txtKhachHang.Text + " - " + txtTongTien.Text;
            ListBoxCustomer.Items.Add(info);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (ListBoxCustomer.SelectedIndex != -1)
            {
                // Hiển thị hộp thoại xác nhận trước khi xóa
                DialogResult dr = MessageBox.Show("Bạn có muốn xóa khách hàng đã chọn hay không?", "Xác nhận xóa",
                                       MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    // Xóa mục tại vị trí đang chọn
                    ListBoxCustomer.Items.RemoveAt(ListBoxCustomer.SelectedIndex);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một khách hàng từ danh sách để xóa!", "Thông báo");
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Khởi tạo hộp thoại lưu file
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"; // Chỉ lọc file văn bản 
                saveFileDialog.Title = "Chọn nơi lưu danh sách khách hàng";
                saveFileDialog.DefaultExt = "txt";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string FileName = saveFileDialog.FileName;
                    // Khởi tạo StreamWriter để ghi vào tệp "database.txt"
                    // Tệp này sẽ nằm cùng thư mục với file chạy (.exe) của bạn
                    using (StreamWriter writer = new StreamWriter(FileName))
                    {
                        foreach (var item in ListBoxCustomer.Items)
                        {
                            writer.WriteLine(item.ToString());
                        }
                    }
                    MessageBox.Show("Đã lưu danh sách vào tệp thành công!", "Thông báo");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu tệp: " + ex.Message);
            }
        }
    }
}
