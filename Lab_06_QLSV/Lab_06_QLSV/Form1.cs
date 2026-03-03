using System.Windows.Forms;

namespace Lab_06_QLSV
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        bool kiemTraMSSV(string ma)
        {
            for (int i = 0; i < lvDSSV.Items.Count; i++)
            {
                if (lvDSSV.Items[i].SubItems[1].Text == ma)
                {
                    return false;
                }
            }
            for (int i = 0; i < lvDSDC.Items.Count; i++)
            {
                if (lvDSSV.Items[i].SubItems[1].Text == ma)
                {
                    return false;
                }
            }
            return true;
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (txtMssv.Text.Trim() == " " || txtHoten.Text.Trim() == " ")
            {
                MessageBox.Show("Bạn chưa nhập đủ thông tin!!!", "Thông báo");
            }
            else if (kiemTraMSSV(txtMssv.Text.Trim()) == false)
            {
                MessageBox.Show("Mã số SV của bạn đã tồn tại, vui lòng nhập lại", "Thông báo");
                txtMssv.SelectAll();
                txtMssv.Focus();
            }
            else
            {
                int stt = lvDSSV.Items.Count + 1;

                ListViewItem li = new ListViewItem(stt.ToString());
                li.SubItems.Add(txtMssv.Text.Trim());
                li.SubItems.Add(txtHoten.Text.Trim());

                lvDSSV.Items.Add(li);

                txtMssv.Text = " ";
                txtHoten.Text = " ";
                txtMssv.Focus();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int i = 0;
            while (i < lvDSSV.Items.Count)
            {
                if (lvDSSV.Items[i].Selected == true)
                {
                    lvDSSV.Items.RemoveAt(i);
                }
                else
                {
                    i++;
                }
                danhSoThuTu(lvDSSV);
            }
        }

        private void danhSoThuTu(ListView lvDSSV)
        {
            for (int i = 0; i < lvDSSV.Items.Count; i++)
            {
                lvDSSV.Items[i].Text = (i + 1).ToString();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình không?",
                                                  "Xác nhận thoát",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

            // Nếu người dùng chọn Yes thì mới thoát
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 1; i < 5; i++)
            {
                ListViewItem li = new ListViewItem(i.ToString());
                li.SubItems.Add("SV" + i);
                li.SubItems.Add("Nguyễn Trương Tấn " + i);

                lvDSSV.Items.Add(li);
            }
        }

        private void Tim(ListView lvDSSV, string text)
        {
            for (int i = 0; i < lvDSSV.Items.Count; i++)
            {
                string maSV = lvDSSV.Items[i].SubItems[1].Text.ToUpper();
                string hoTen = lvDSSV.Items[i].SubItems[2].Text.ToUpper();

                if (maSV.Contains(text) || hoTen.Contains(text))
                {
                    lvDSSV.Items[i].Selected = true;
                    lvDSSV.Items[i].EnsureVisible();
                    lvDSSV.Items[i].Focused = true;
                }
                else
                {
                    lvDSSV.Items[i].Selected = false;
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            thucHienTim();
        }

        private void thucHienTim()
        {
            Tim(lvDSSV, txtTimKiem.Text);
            txtTimKiem.SelectAll();
            txtTimKiem.Focus();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTimKiem_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((Keys)e.KeyChar == Keys.Enter)
            {
                thucHienTim();
            }
        }

        private void btnPhai_Click(object sender, EventArgs e)
        {

            int i = 0;
            while (i < lvDSSV.Items.Count)
            {
                if (lvDSSV.Items[i].Selected)
                {
                    ListViewItem li = (ListViewItem)lvDSSV.Items[i].Clone();

                    lvDSDC.Items.Add(li);
                    lvDSSV.Items.RemoveAt(i);
                    // KHÔNG i++ vì item đã bị xóa
                }
                else
                {
                    i++;
                }
            }

            // Đánh lại STT SAU khi di chuyển xong
            danhSoThuTu(lvDSSV);
            danhSoThuTu(lvDSDC);

        }

        private void btnTrai_Click(object sender, EventArgs e)
        {
            int i = 0;
            while (i < lvDSDC.Items.Count)
            {
                if (lvDSDC.Items[i].Selected)
                {
                    ListViewItem li = (ListViewItem)lvDSDC.Items[i].Clone();

                    lvDSSV.Items.Add(li);
                    lvDSDC.Items.RemoveAt(i);
                    // không i++ vì đã remove
                }
                else
                {
                    i++;
                }
            }

            // Đánh lại STT sau khi xử lý xong
            danhSoThuTu(lvDSDC);
            danhSoThuTu(lvDSSV);
        }

        private void btnAllRight_Click(object sender, EventArgs e)
        {
            int i = 0;
            while (lvDSSV.Items.Count > 0)
            {
                ListViewItem li = lvDSSV.Items[0];
                lvDSSV.Items.RemoveAt(i);
                lvDSDC.Items.Add(li);
            }
        }

        private void btnAllLeft_Click(object sender, EventArgs e)
        {
            int i = 0;
            while (lvDSDC.Items.Count > 0)
            {
                ListViewItem li = lvDSDC.Items[0];
                lvDSDC.Items.RemoveAt(i);
                lvDSSV.Items.Add(li);
            }
        }

        void UpdateSTT(ListView lv)
        {
            for (int i = 0; i < lv.Items.Count; i++)
            {
                lv.Items[i].SubItems[0].Text = (i + 1).ToString();
            }
        }
    }
}
