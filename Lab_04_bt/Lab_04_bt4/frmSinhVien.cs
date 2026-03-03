using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_04_bt4
{
    public partial class frmSinhVien : Form
    {
        public frmSinhVien()
        {
            InitializeComponent();
        }

        private void btnCapnhat_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoten.Text.Trim(); // Lấy tên và loại bỏ khoảng trắng thừa

            // 1. Kiểm tra trống
            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng không để trống họ tên!", "Thông báo");
                txtHoten.Focus();
                return;
            }

            // 2. Kiểm tra xem có chứa số hoặc ký tự đặc biệt không
            // Duyệt qua từng ký tự trong chuỗi
            foreach (char c in hoTen)
            {
                // Nếu ký tự không phải là chữ (IsLetter) và không phải khoảng trắng (IsWhiteSpace)
                if (!char.IsLetter(c) && !char.IsWhiteSpace(c))
                {
                    MessageBox.Show("Họ tên không được chứa số hoặc ký tự đặc biệt! Vui lòng nhập lại.",
                                    "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtHoten.SelectAll();
                    txtHoten.Focus();
                    return; // Dừng hàm ngay lập tức nếu phát hiện lỗi
                }
            }

            // 3. Nếu mọi thứ hợp lệ thì thêm vào ListBox
            lbLopA.Items.Add(hoTen);
            txtHoten.Clear();
            txtHoten.Focus();
        }

        private void btnquaPhai_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có đang chọn sinh viên nào ở lớp A không
            if (lbLopA.SelectedIndex != -1)
            {
                // 1. Thêm mục đang chọn của A vào B
                lbLopB.Items.Add(lbLopA.SelectedItem);
                // 2. Xóa mục đó khỏi A
                lbLopA.Items.RemoveAt(lbLopA.SelectedIndex);
            }
        }

        private void btnQuatrai_Click(object sender, EventArgs e)
        {
            if (lbLopB.SelectedIndex != -1)
            {
                lbLopA.Items.Add(lbLopB.SelectedItem);
                lbLopB.Items.RemoveAt(lbLopB.SelectedIndex);
            }
        }

        private void btnTatcaquaPhai_Click(object sender, EventArgs e)
        {
            // Thêm toàn bộ danh sách lớp A vào lớp B
            lbLopB.Items.AddRange(lbLopA.Items);
            // Xóa sạch danh sách lớp A
            lbLopA.Items.Clear();
        }

        private void btnTatcaquaTrai_Click(object sender, EventArgs e)
        {
            lbLopA.Items.AddRange(lbLopB.Items);
            lbLopB.Items.Clear();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Nếu chọn bên A thì xóa bên A
            if (lbLopA.SelectedIndex != -1)
            {
                lbLopA.Items.RemoveAt(lbLopA.SelectedIndex);
            }
            // Nếu chọn bên B thì xóa bên B
            else if (lbLopB.SelectedIndex != -1)
            {
                lbLopB.Items.RemoveAt(lbLopB.SelectedIndex);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!");
            }
        }

        private void btnKetthuc_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn thoát không?", "Xác nhận",
                                          MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
