namespace Lab_07_QLNV
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grbTTCT = new GroupBox();
            dtNgaysinh = new DateTimePicker();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtDiachi = new TextBox();
            txtSDT = new TextBox();
            txtHoten = new TextBox();
            grbChucnang = new GroupBox();
            btnThoat = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThem = new Button();
            grbTTC = new GroupBox();
            lvTTC = new ListView();
            clHoTen = new ColumnHeader();
            clNgaySinh = new ColumnHeader();
            clDiachi = new ColumnHeader();
            clSDT = new ColumnHeader();
            label5 = new Label();
            grbTTCT.SuspendLayout();
            grbChucnang.SuspendLayout();
            grbTTC.SuspendLayout();
            SuspendLayout();
            // 
            // grbTTCT
            // 
            grbTTCT.Controls.Add(dtNgaysinh);
            grbTTCT.Controls.Add(label4);
            grbTTCT.Controls.Add(label3);
            grbTTCT.Controls.Add(label2);
            grbTTCT.Controls.Add(label1);
            grbTTCT.Controls.Add(txtDiachi);
            grbTTCT.Controls.Add(txtSDT);
            grbTTCT.Controls.Add(txtHoten);
            grbTTCT.Location = new Point(12, 62);
            grbTTCT.Name = "grbTTCT";
            grbTTCT.Size = new Size(712, 125);
            grbTTCT.TabIndex = 0;
            grbTTCT.TabStop = false;
            grbTTCT.Text = "THÔNG TIN CHI TIẾT";
            // 
            // dtNgaysinh
            // 
            dtNgaysinh.CalendarMonthBackground = SystemColors.InactiveCaption;
            dtNgaysinh.CalendarTrailingForeColor = SystemColors.GradientActiveCaption;
            dtNgaysinh.CustomFormat = "";
            dtNgaysinh.Format = DateTimePickerFormat.Custom;
            dtNgaysinh.Location = new Point(113, 73);
            dtNgaysinh.Name = "dtNgaysinh";
            dtNgaysinh.Size = new Size(146, 27);
            dtNgaysinh.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(359, 33);
            label4.Name = "label4";
            label4.Size = new Size(98, 20);
            label4.TabIndex = 7;
            label4.Text = "ĐIỆN THOẠI :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(359, 76);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 6;
            label3.Text = "ĐỊA CHỈ :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 78);
            label2.Name = "label2";
            label2.Size = new Size(92, 20);
            label2.TabIndex = 5;
            label2.Text = "NGÀY SINH :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 33);
            label1.Name = "label1";
            label1.Size = new Size(91, 20);
            label1.TabIndex = 4;
            label1.Text = "HỌ VÀ TÊN :";
            // 
            // txtDiachi
            // 
            txtDiachi.BackColor = SystemColors.InactiveCaption;
            txtDiachi.Location = new Point(463, 73);
            txtDiachi.Name = "txtDiachi";
            txtDiachi.Size = new Size(229, 27);
            txtDiachi.TabIndex = 3;
            // 
            // txtSDT
            // 
            txtSDT.BackColor = SystemColors.InactiveCaption;
            txtSDT.Location = new Point(463, 30);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(229, 27);
            txtSDT.TabIndex = 2;
            // 
            // txtHoten
            // 
            txtHoten.BackColor = SystemColors.InactiveCaption;
            txtHoten.Location = new Point(113, 26);
            txtHoten.Name = "txtHoten";
            txtHoten.Size = new Size(234, 27);
            txtHoten.TabIndex = 0;
            // 
            // grbChucnang
            // 
            grbChucnang.Controls.Add(btnThoat);
            grbChucnang.Controls.Add(btnSua);
            grbChucnang.Controls.Add(btnXoa);
            grbChucnang.Controls.Add(btnThem);
            grbChucnang.Location = new Point(306, 193);
            grbChucnang.Name = "grbChucnang";
            grbChucnang.Size = new Size(418, 73);
            grbChucnang.TabIndex = 1;
            grbChucnang.TabStop = false;
            grbChucnang.Text = " ";
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(318, 24);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 3;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(218, 24);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 2;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(118, 24);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 1;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(18, 24);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // grbTTC
            // 
            grbTTC.Controls.Add(lvTTC);
            grbTTC.Location = new Point(12, 272);
            grbTTC.Name = "grbTTC";
            grbTTC.Size = new Size(712, 226);
            grbTTC.TabIndex = 2;
            grbTTC.TabStop = false;
            grbTTC.Text = "THÔNG TIN CHUNG";
            // 
            // lvTTC
            // 
            lvTTC.Columns.AddRange(new ColumnHeader[] { clHoTen, clNgaySinh, clDiachi, clSDT });
            lvTTC.FullRowSelect = true;
            lvTTC.GridLines = true;
            lvTTC.Location = new Point(0, 26);
            lvTTC.Name = "lvTTC";
            lvTTC.RightToLeft = RightToLeft.Yes;
            lvTTC.Size = new Size(712, 194);
            lvTTC.TabIndex = 0;
            lvTTC.UseCompatibleStateImageBehavior = false;
            lvTTC.View = View.Details;
            lvTTC.SelectedIndexChanged += chooseOne;
            // 
            // clHoTen
            // 
            clHoTen.Text = "HỌ TÊN";
            clHoTen.Width = 200;
            // 
            // clNgaySinh
            // 
            clNgaySinh.Text = "NGÀY SINH";
            clNgaySinh.TextAlign = HorizontalAlignment.Right;
            clNgaySinh.Width = 100;
            // 
            // clDiachi
            // 
            clDiachi.Text = "ĐỊA CHỈ";
            clDiachi.TextAlign = HorizontalAlignment.Right;
            clDiachi.Width = 200;
            // 
            // clSDT
            // 
            clSDT.Text = "SỐ ĐIỆN THOẠI";
            clSDT.TextAlign = HorizontalAlignment.Right;
            clSDT.Width = 100;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.ActiveCaption;
            label5.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(157, 9);
            label5.Name = "label5";
            label5.Size = new Size(457, 50);
            label5.TabIndex = 8;
            label5.Text = "DANH SÁCH NHÂN VIÊN";
            label5.TextAlign = ContentAlignment.BottomLeft;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(735, 521);
            Controls.Add(label5);
            Controls.Add(grbTTC);
            Controls.Add(grbChucnang);
            Controls.Add(grbTTCT);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QLNV";
            Load += Form1_Load;
            grbTTCT.ResumeLayout(false);
            grbTTCT.PerformLayout();
            grbChucnang.ResumeLayout(false);
            grbTTC.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grbTTCT;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtDiachi;
        private TextBox txtSDT;
        private TextBox txtHoten;
        private GroupBox grbChucnang;
        private Button btnThoat;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThem;
        private GroupBox grbTTC;
        private Label label5;
        private DateTimePicker dtNgaysinh;
        private ListView lvTTC;
        private ColumnHeader clHoTen;
        private ColumnHeader clNgaySinh;
        private ColumnHeader clDiachi;
        private ColumnHeader clSDT;
    }
}
