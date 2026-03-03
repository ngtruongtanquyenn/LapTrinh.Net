namespace Lab_04_bt4
{
    public partial class Form1 : Form
    {
        
        public Form1()
        {
            InitializeComponent();
        }

        private void txtNhapSo_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCapnhat_Click(object sender, EventArgs e)
        {// 1. Kiểm tra xem TextBox có trống không
            if (string.IsNullOrWhiteSpace(txtNhapSo.Text))
            {
                MessageBox.Show("Vui lòng không để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNhapSo.Focus();
                return; // Dừng lại luôn, không chạy code phía dưới nữa
            }

            // 2. Kiểm tra xem có phải là số nguyên hay không
            if (int.TryParse(txtNhapSo.Text, out int so))
            {
                // --- TRƯỜNG HỢP NHẬP ĐÚNG LÀ SỐ ---
                lstSo.Items.Add(so);

                // Xóa nội dung để nhập số tiếp theo
                txtNhapSo.Clear();
                txtNhapSo.Focus();
            }
            else
            {
                // --- TRƯỜNG HỢP NHẬP SAI (NHẬP CHỮ) ---
                MessageBox.Show("Bạn đã nhập sai! Vui lòng chỉ nhập số nguyên.", "Lỗi nhập liệu",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Bôi đen chữ sai để người dùng nhập đè lên cho nhanh
                txtNhapSo.SelectAll();
                txtNhapSo.Focus();
            }
        }

        private void btnTang_Click(object sender, EventArgs e)
        {
            // Duyệt từ đầu danh sách (vị trí 0) đến cuối danh sách (Count - 1)
            for (int i = 0; i < lstSo.Items.Count; i++)
            {
                // Lấy giá trị tại vị trí i, ép kiểu từ object về int để tính toán
                int value = (int)lstSo.Items[i];

                // Gán lại giá trị mới (đã cộng thêm 2) vào đúng vị trí i đó
                lstSo.Items[i] = value + 2;
            }
        }

        private void btnChonsoChan_Click(object sender, EventArgs e)
        {
            // Duyệt xuôi từ đầu đến cuối danh sách
            for (int i = 0; i < lstSo.Items.Count; i++)
            {
                // Kiểm tra nếu số tại vị trí i chia hết cho 2 (số chẵn)
                if ((int)lstSo.Items[i] % 2 == 0)
                {
                    // Lệnh 'SelectedIndex' dùng để bôi xanh (chọn) dòng đó trên giao diện
                    lstSo.SelectedIndex = i;
                    return; // Thoát hàm ngay lập tức vì chỉ cần tìm số "đầu tiên"
                }
            }
            // Nếu vòng lặp chạy xong mà không gặp lệnh return nghĩa là không có số chẵn
            MessageBox.Show("Không tìm thấy số chẵn!");
        }

        private void btnSoleCuoi_Click(object sender, EventArgs e)
        {
            // Duyệt ngược từ cuối danh sách (Count - 1) về đầu (0)
            for (int i = lstSo.Items.Count - 1; i >= 0; i--)
            {
                // Kiểm tra nếu số tại vị trí i không chia hết cho 2 (số lẻ)
                if ((int)lstSo.Items[i] % 2 != 0)
                {
                    // Chọn dòng số lẻ đó và thoát hàm
                    lstSo.SelectedIndex = i;
                    return;
                }
            }
            MessageBox.Show("Không tìm thấy số lẻ!");
        }

        private void btnXoaPT_Click(object sender, EventArgs e)
        {
            // SelectedIndex = -1 nghĩa là người dùng chưa bấm chọn dòng nào
            if (lstSo.SelectedIndex != -1)
            {
                // Xóa phần tử tại vị trí đang được bôi xanh
                lstSo.Items.RemoveAt(lstSo.SelectedIndex);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một phần tử để xóa!");
            }
        }

        private void btnXoaDau_Click(object sender, EventArgs e)
        {
            // Kiểm tra danh sách có phần tử nào không (tránh lỗi khi list rỗng)
            if (lstSo.Items.Count > 0)
            {
                // Vị trí đầu tiên luôn luôn là 0
                lstSo.Items.RemoveAt(0);
            }
        }

        private void btnXoaCuoi_Click(object sender, EventArgs e)
        {
            // Kiểm tra danh sách có phần tử nào không
            if (lstSo.Items.Count > 0)
            {
                // Vị trí cuối cùng là tổng số lượng trừ đi 1
                lstSo.Items.RemoveAt(lstSo.Items.Count - 1);
            }
        }

        private void btnKetthuc_Click(object sender, EventArgs e)
        {
            DialogResult dlr = MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình không?",
                                               "Xác nhận thoát",
                                               MessageBoxButtons.YesNo,
                                               MessageBoxIcon.Question);
            if (dlr == DialogResult.Yes)
            {
                this.Close(); // Đóng chương trình
            }
        }
    }
}
