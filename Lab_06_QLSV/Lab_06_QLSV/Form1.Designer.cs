namespace Lab_06_QLSV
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
            txtMssv = new TextBox();
            txtHoten = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btnCapNhat = new Button();
            btnXoa = new Button();
            btnThoat = new Button();
            label3 = new Label();
            btnTimKiem = new Button();
            txtTimKiem = new TextBox();
            label4 = new Label();
            btnPhai = new Button();
            btnTrai = new Button();
            btnAllRight = new Button();
            btnAllLeft = new Button();
            lvDSSV = new ListView();
            clSTT = new ColumnHeader();
            clMSSV = new ColumnHeader();
            clHoVaTen = new ColumnHeader();
            lvDSDC = new ListView();
            clSTT1 = new ColumnHeader();
            clMSSV2 = new ColumnHeader();
            clHovaten2 = new ColumnHeader();
            SuspendLayout();
            // 
            // txtMssv
            // 
            txtMssv.BackColor = SystemColors.InactiveCaption;
            txtMssv.Location = new Point(12, 41);
            txtMssv.Name = "txtMssv";
            txtMssv.Size = new Size(147, 27);
            txtMssv.TabIndex = 0;
            // 
            // txtHoten
            // 
            txtHoten.BackColor = SystemColors.InactiveCaption;
            txtHoten.Location = new Point(184, 41);
            txtHoten.Name = "txtHoten";
            txtHoten.Size = new Size(224, 27);
            txtHoten.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            label1.Location = new Point(12, 13);
            label1.Name = "label1";
            label1.Size = new Size(66, 25);
            label1.TabIndex = 2;
            label1.Text = "MSSV :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            label2.Location = new Point(184, 13);
            label2.Name = "label2";
            label2.Size = new Size(98, 25);
            label2.TabIndex = 3;
            label2.Text = "Họ và tên :";
            // 
            // btnCapNhat
            // 
            btnCapNhat.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            btnCapNhat.Location = new Point(435, 41);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(98, 27);
            btnCapNhat.TabIndex = 4;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            btnXoa.Location = new Point(550, 41);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(98, 27);
            btnXoa.TabIndex = 5;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            btnThoat.Location = new Point(663, 41);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(98, 27);
            btnThoat.TabIndex = 6;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(11, 95);
            label3.Name = "label3";
            label3.Size = new Size(181, 25);
            label3.TabIndex = 7;
            label3.Text = "Danh sách sinh viên :";
            // 
            // btnTimKiem
            // 
            btnTimKiem.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnTimKiem.Location = new Point(198, 95);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(115, 27);
            btnTimKiem.TabIndex = 8;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.BackColor = SystemColors.InactiveCaption;
            txtTimKiem.Location = new Point(319, 95);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(246, 27);
            txtTimKiem.TabIndex = 9;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            txtTimKiem.KeyPress += txtTimKiem_KeyPress;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(588, 95);
            label4.Name = "label4";
            label4.Size = new Size(173, 25);
            label4.TabIndex = 10;
            label4.Text = "Danh sách đã chọn :";
            // 
            // btnPhai
            // 
            btnPhai.Font = new Font("Segoe UI Black", 10.2F, FontStyle.Bold);
            btnPhai.Location = new Point(351, 186);
            btnPhai.Name = "btnPhai";
            btnPhai.Size = new Size(68, 29);
            btnPhai.TabIndex = 13;
            btnPhai.Text = ">";
            btnPhai.UseVisualStyleBackColor = true;
            btnPhai.Click += btnPhai_Click;
            // 
            // btnTrai
            // 
            btnTrai.Font = new Font("Segoe UI Black", 10.2F, FontStyle.Bold);
            btnTrai.Location = new Point(351, 240);
            btnTrai.Name = "btnTrai";
            btnTrai.Size = new Size(68, 29);
            btnTrai.TabIndex = 14;
            btnTrai.Text = "<";
            btnTrai.UseVisualStyleBackColor = true;
            btnTrai.Click += btnTrai_Click;
            // 
            // btnAllRight
            // 
            btnAllRight.Font = new Font("Segoe UI Black", 10.2F, FontStyle.Bold);
            btnAllRight.Location = new Point(351, 297);
            btnAllRight.Name = "btnAllRight";
            btnAllRight.Size = new Size(68, 29);
            btnAllRight.TabIndex = 15;
            btnAllRight.Text = ">>";
            btnAllRight.UseVisualStyleBackColor = true;
            btnAllRight.Click += btnAllRight_Click;
            // 
            // btnAllLeft
            // 
            btnAllLeft.Font = new Font("Segoe UI Black", 10.2F, FontStyle.Bold);
            btnAllLeft.Location = new Point(351, 352);
            btnAllLeft.Name = "btnAllLeft";
            btnAllLeft.Size = new Size(68, 29);
            btnAllLeft.TabIndex = 16;
            btnAllLeft.Text = "<<";
            btnAllLeft.UseVisualStyleBackColor = true;
            btnAllLeft.Click += btnAllLeft_Click;
            // 
            // lvDSSV
            // 
            lvDSSV.Columns.AddRange(new ColumnHeader[] { clSTT, clMSSV, clHoVaTen });
            lvDSSV.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lvDSSV.Location = new Point(11, 142);
            lvDSSV.Name = "lvDSSV";
            lvDSSV.Size = new Size(333, 286);
            lvDSSV.TabIndex = 17;
            lvDSSV.UseCompatibleStateImageBehavior = false;
            lvDSSV.View = View.Details;
            // 
            // clSTT
            // 
            clSTT.Text = "STT";
            // 
            // clMSSV
            // 
            clMSSV.Text = "MSSV";
            // 
            // clHoVaTen
            // 
            clHoVaTen.Text = "Họ và tên";
            clHoVaTen.Width = 100;
            // 
            // lvDSDC
            // 
            lvDSDC.Columns.AddRange(new ColumnHeader[] { clSTT1, clMSSV2, clHovaten2 });
            lvDSDC.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lvDSDC.Location = new Point(428, 142);
            lvDSDC.Name = "lvDSDC";
            lvDSDC.Size = new Size(333, 286);
            lvDSDC.TabIndex = 18;
            lvDSDC.UseCompatibleStateImageBehavior = false;
            lvDSDC.View = View.Details;
            // 
            // clSTT1
            // 
            clSTT1.Text = "STT";
            // 
            // clMSSV2
            // 
            clMSSV2.Text = "MSSV";
            // 
            // clHovaten2
            // 
            clHovaten2.Text = "Họ và tên";
            clHovaten2.Width = 100;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 450);
            Controls.Add(lvDSDC);
            Controls.Add(lvDSSV);
            Controls.Add(btnAllLeft);
            Controls.Add(btnAllRight);
            Controls.Add(btnTrai);
            Controls.Add(btnPhai);
            Controls.Add(label4);
            Controls.Add(txtTimKiem);
            Controls.Add(btnTimKiem);
            Controls.Add(label3);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(btnCapNhat);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtHoten);
            Controls.Add(txtMssv);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QLSV";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMssv;
        private TextBox txtHoten;
        private Label label1;
        private Label label2;
        private Button btnCapNhat;
        private Button btnXoa;
        private Button btnThoat;
        private Label label3;
        private Button btnTimKiem;
        private TextBox txtTimKiem;
        private Label label4;
        private ListBox lbDSSV;
        private ListBox lbDSDC;
        private Button btnPhai;
        private Button btnTrai;
        private Button btnAllRight;
        private Button btnAllLeft;
        private ListView lvDSSV;
        private ColumnHeader clSTT;
        private ColumnHeader clMSSV;
        private ColumnHeader clHoVaTen;
        private ListView lvDSDC;
        private ColumnHeader clSTT1;
        private ColumnHeader clMSSV2;
        private ColumnHeader clHovaten2;
    }
}
