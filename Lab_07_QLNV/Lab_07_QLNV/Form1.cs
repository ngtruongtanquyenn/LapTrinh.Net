namespace Lab_07_QLNV
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 1; i < 5; i++)
            {
                ListViewItem li = new ListViewItem();
                li.Text = ("Nguyễn Trương Tấn " + i.ToString());
                li.SubItems.Add("01/01/200" + i.ToString());
                li.SubItems.Add("Địa chỉ " + i.ToString());
                li.SubItems.Add("012345678" + i.ToString());
                lvTTC.Items.Add(li);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtHoten.Text.Trim().Length > 0)
            {
                ListViewItem li = new ListViewItem();
                li.Text = txtHoten.Text;
                li.SubItems.Add(dtNgaysinh.Value.ToShortDateString());
                li.SubItems.Add(txtDiachi.Text);
                li.SubItems.Add(txtSDT.Text);
                lvTTC.Items.Add(li);
            }
            else
            {
                MessageBox.Show("Vui lòng nhập họ và tên!!!", "Thông báo");
            }
        }

        private void chooseOne(object sender, EventArgs e)
        {
            if (lvTTC.SelectedItems.Count > 0)
            {
                txtHoten.Text = lvTTC.SelectedItems[0].SubItems[0].Text;
                dtNgaysinh.Text = lvTTC.SelectedItems[0].SubItems[1].Text;
                txtDiachi.Text = lvTTC.SelectedItems[0].SubItems[2].Text;
                txtSDT.Text = lvTTC.SelectedItems[0].SubItems[3].Text;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            chooseOne(sender, e);

            // Kiểm tra xem có mục nào đang được chọn hay không
            if (lvTTC.SelectedItems.Count > 0)
            {
                // Hiển thị dialog xác nhận
                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa nhân viên này?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                // Nếu người dùng nhấn "Yes" mới xóa
                if (result == DialogResult.Yes)
                {
                    // Xóa mục đang được chọn đầu tiên trong danh sách SelectedItems
                    lvTTC.Items.Remove(lvTTC.SelectedItems[0]);
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một nhân viên để xóa", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (lvTTC.SelectedItems.Count > 0)
            {
                // Thực hiện gán lại giá trị mới cho các SubItems
                lvTTC.SelectedItems[0].SubItems[0].Text = txtHoten.Text;
                lvTTC.SelectedItems[0].SubItems[1].Text = dtNgaysinh.Value.ToShortDateString();
                lvTTC.SelectedItems[0].SubItems[2].Text = txtDiachi.Text;
                lvTTC.SelectedItems[0].SubItems[3].Text = txtSDT.Text;

                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo");
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một nhân viên để sửa", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            // Hiển thị hộp thoại xác nhận thoát
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            // Nếu người dùng chọn Yes thì đóng ứng dụng
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
