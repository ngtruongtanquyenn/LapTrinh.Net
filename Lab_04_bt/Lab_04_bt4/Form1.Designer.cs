namespace Lab_04_bt4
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
            label1 = new Label();
            txtNhapSo = new TextBox();
            btnCapnhat = new Button();
            grbChucNang = new GroupBox();
            btnXoaCuoi = new Button();
            btnXoaDau = new Button();
            btnXoaPT = new Button();
            btnSoleCuoi = new Button();
            btnChonsoChan = new Button();
            btnTang = new Button();
            lstSo = new ListBox();
            btnKetthuc = new Button();
            grbChucNang.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 24);
            label1.Name = "label1";
            label1.Size = new Size(128, 20);
            label1.TabIndex = 0;
            label1.Text = "Nhập số nguyên:";
            // 
            // txtNhapSo
            // 
            txtNhapSo.BackColor = Color.DarkGray;
            txtNhapSo.Location = new Point(156, 21);
            txtNhapSo.Name = "txtNhapSo";
            txtNhapSo.Size = new Size(278, 27);
            txtNhapSo.TabIndex = 1;
            txtNhapSo.TextChanged += txtNhapSo_TextChanged;
            // 
            // btnCapnhat
            // 
            btnCapnhat.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCapnhat.Location = new Point(460, 21);
            btnCapnhat.Name = "btnCapnhat";
            btnCapnhat.Size = new Size(94, 29);
            btnCapnhat.TabIndex = 2;
            btnCapnhat.Text = "Cập nhật";
            btnCapnhat.UseVisualStyleBackColor = true;
            btnCapnhat.Click += btnCapnhat_Click;
            // 
            // grbChucNang
            // 
            grbChucNang.Controls.Add(btnXoaCuoi);
            grbChucNang.Controls.Add(btnXoaDau);
            grbChucNang.Controls.Add(btnXoaPT);
            grbChucNang.Controls.Add(btnSoleCuoi);
            grbChucNang.Controls.Add(btnChonsoChan);
            grbChucNang.Controls.Add(btnTang);
            grbChucNang.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grbChucNang.Location = new Point(304, 77);
            grbChucNang.Name = "grbChucNang";
            grbChucNang.Size = new Size(250, 370);
            grbChucNang.TabIndex = 3;
            grbChucNang.TabStop = false;
            grbChucNang.Text = "Chức Năng";
            // 
            // btnXoaCuoi
            // 
            btnXoaCuoi.Location = new Point(6, 308);
            btnXoaCuoi.Name = "btnXoaCuoi";
            btnXoaCuoi.Size = new Size(238, 29);
            btnXoaCuoi.TabIndex = 9;
            btnXoaCuoi.Text = "Xóa phần tử cuối";
            btnXoaCuoi.UseVisualStyleBackColor = true;
            btnXoaCuoi.Click += btnXoaCuoi_Click;
            // 
            // btnXoaDau
            // 
            btnXoaDau.Location = new Point(6, 255);
            btnXoaDau.Name = "btnXoaDau";
            btnXoaDau.Size = new Size(238, 29);
            btnXoaDau.TabIndex = 8;
            btnXoaDau.Text = "Xóa phần tử đầu";
            btnXoaDau.UseVisualStyleBackColor = true;
            btnXoaDau.Click += btnXoaDau_Click;
            // 
            // btnXoaPT
            // 
            btnXoaPT.Location = new Point(6, 202);
            btnXoaPT.Name = "btnXoaPT";
            btnXoaPT.Size = new Size(238, 29);
            btnXoaPT.TabIndex = 7;
            btnXoaPT.Text = "Xóa phần tử đang chọn";
            btnXoaPT.UseVisualStyleBackColor = true;
            btnXoaPT.Click += btnXoaPT_Click;
            // 
            // btnSoleCuoi
            // 
            btnSoleCuoi.Location = new Point(6, 149);
            btnSoleCuoi.Name = "btnSoleCuoi";
            btnSoleCuoi.Size = new Size(238, 29);
            btnSoleCuoi.TabIndex = 6;
            btnSoleCuoi.Text = "Chọn số lẻ cuối";
            btnSoleCuoi.UseVisualStyleBackColor = true;
            btnSoleCuoi.Click += btnSoleCuoi_Click;
            // 
            // btnChonsoChan
            // 
            btnChonsoChan.Location = new Point(6, 96);
            btnChonsoChan.Name = "btnChonsoChan";
            btnChonsoChan.Size = new Size(238, 29);
            btnChonsoChan.TabIndex = 5;
            btnChonsoChan.Text = "Chọn số chẵn đầu";
            btnChonsoChan.UseVisualStyleBackColor = true;
            btnChonsoChan.Click += btnChonsoChan_Click;
            // 
            // btnTang
            // 
            btnTang.Location = new Point(6, 43);
            btnTang.Name = "btnTang";
            btnTang.Size = new Size(238, 29);
            btnTang.TabIndex = 4;
            btnTang.Text = "Tăng mỗi phần tử lên 2";
            btnTang.UseVisualStyleBackColor = true;
            btnTang.Click += btnTang_Click;
            // 
            // lstSo
            // 
            lstSo.BackColor = SystemColors.Menu;
            lstSo.FormattingEnabled = true;
            lstSo.Location = new Point(28, 83);
            lstSo.Name = "lstSo";
            lstSo.Size = new Size(249, 364);
            lstSo.TabIndex = 4;
            // 
            // btnKetthuc
            // 
            btnKetthuc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKetthuc.Location = new Point(28, 464);
            btnKetthuc.Name = "btnKetthuc";
            btnKetthuc.Size = new Size(526, 29);
            btnKetthuc.TabIndex = 5;
            btnKetthuc.Text = "Kết thúc";
            btnKetthuc.UseVisualStyleBackColor = true;
            btnKetthuc.Click += btnKetthuc_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(590, 505);
            Controls.Add(btnKetthuc);
            Controls.Add(lstSo);
            Controls.Add(grbChucNang);
            Controls.Add(btnCapnhat);
            Controls.Add(txtNhapSo);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            grbChucNang.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNhapSo;
        private Button btnCapnhat;
        private GroupBox grbChucNang;
        private Button btnXoaCuoi;
        private Button btnXoaDau;
        private Button btnXoaPT;
        private Button btnSoleCuoi;
        private Button btnChonsoChan;
        private Button btnTang;
        private ListBox lstSo;
        private Button btnKetthuc;
    }
}
