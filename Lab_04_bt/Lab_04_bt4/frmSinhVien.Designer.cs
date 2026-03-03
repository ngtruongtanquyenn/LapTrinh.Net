namespace Lab_04_bt4
{
    partial class frmSinhVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnKetthuc = new Button();
            btnCapnhat = new Button();
            txtHoten = new TextBox();
            label1 = new Label();
            label2 = new Label();
            lbLopA = new ListBox();
            lbLopB = new ListBox();
            btnquaPhai = new Button();
            btnQuatrai = new Button();
            btnTatcaquaPhai = new Button();
            btnTatcaquaTrai = new Button();
            btnXoa = new Button();
            SuspendLayout();
            // 
            // btnKetthuc
            // 
            btnKetthuc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKetthuc.Location = new Point(458, 415);
            btnKetthuc.Name = "btnKetthuc";
            btnKetthuc.Size = new Size(123, 29);
            btnKetthuc.TabIndex = 11;
            btnKetthuc.Text = "Kết thúc";
            btnKetthuc.UseVisualStyleBackColor = true;
            btnKetthuc.Click += btnKetthuc_Click;
            // 
            // btnCapnhat
            // 
            btnCapnhat.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCapnhat.Location = new Point(522, 63);
            btnCapnhat.Name = "btnCapnhat";
            btnCapnhat.Size = new Size(94, 29);
            btnCapnhat.TabIndex = 8;
            btnCapnhat.Text = "Cập nhật";
            btnCapnhat.UseVisualStyleBackColor = true;
            btnCapnhat.Click += btnCapnhat_Click;
            // 
            // txtHoten
            // 
            txtHoten.BackColor = Color.DarkGray;
            txtHoten.Location = new Point(157, 63);
            txtHoten.Name = "txtHoten";
            txtHoten.Size = new Size(331, 27);
            txtHoten.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(157, 9);
            label1.Name = "label1";
            label1.Size = new Size(331, 38);
            label1.TabIndex = 6;
            label1.Text = "DANH SÁCH SINH VIÊN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(27, 59);
            label2.Name = "label2";
            label2.Size = new Size(115, 28);
            label2.TabIndex = 12;
            label2.Text = "Họ và tên :";
            // 
            // lbLopA
            // 
            lbLopA.FormattingEnabled = true;
            lbLopA.Location = new Point(27, 112);
            lbLopA.Name = "lbLopA";
            lbLopA.Size = new Size(236, 284);
            lbLopA.TabIndex = 13;
            // 
            // lbLopB
            // 
            lbLopB.FormattingEnabled = true;
            lbLopB.Location = new Point(405, 112);
            lbLopB.Name = "lbLopB";
            lbLopB.Size = new Size(233, 284);
            lbLopB.TabIndex = 14;
            // 
            // btnquaPhai
            // 
            btnquaPhai.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnquaPhai.Location = new Point(277, 239);
            btnquaPhai.Name = "btnquaPhai";
            btnquaPhai.Size = new Size(48, 29);
            btnquaPhai.TabIndex = 15;
            btnquaPhai.Text = ">";
            btnquaPhai.UseVisualStyleBackColor = true;
            btnquaPhai.Click += btnquaPhai_Click;
            // 
            // btnQuatrai
            // 
            btnQuatrai.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnQuatrai.Location = new Point(343, 239);
            btnQuatrai.Name = "btnQuatrai";
            btnQuatrai.Size = new Size(44, 29);
            btnQuatrai.TabIndex = 16;
            btnQuatrai.Text = "<";
            btnQuatrai.UseVisualStyleBackColor = true;
            btnQuatrai.Click += btnQuatrai_Click;
            // 
            // btnTatcaquaPhai
            // 
            btnTatcaquaPhai.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTatcaquaPhai.Location = new Point(277, 294);
            btnTatcaquaPhai.Name = "btnTatcaquaPhai";
            btnTatcaquaPhai.Size = new Size(48, 29);
            btnTatcaquaPhai.TabIndex = 17;
            btnTatcaquaPhai.Text = ">>";
            btnTatcaquaPhai.UseVisualStyleBackColor = true;
            btnTatcaquaPhai.Click += btnTatcaquaPhai_Click;
            // 
            // btnTatcaquaTrai
            // 
            btnTatcaquaTrai.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTatcaquaTrai.Location = new Point(343, 294);
            btnTatcaquaTrai.Name = "btnTatcaquaTrai";
            btnTatcaquaTrai.Size = new Size(44, 29);
            btnTatcaquaTrai.TabIndex = 18;
            btnTatcaquaTrai.Text = "<<";
            btnTatcaquaTrai.UseVisualStyleBackColor = true;
            btnTatcaquaTrai.Click += btnTatcaquaTrai_Click;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoa.Location = new Point(76, 415);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(123, 29);
            btnXoa.TabIndex = 19;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // frmSinhVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 468);
            Controls.Add(btnXoa);
            Controls.Add(btnTatcaquaTrai);
            Controls.Add(btnTatcaquaPhai);
            Controls.Add(btnQuatrai);
            Controls.Add(btnquaPhai);
            Controls.Add(lbLopB);
            Controls.Add(lbLopA);
            Controls.Add(label2);
            Controls.Add(btnKetthuc);
            Controls.Add(btnCapnhat);
            Controls.Add(txtHoten);
            Controls.Add(label1);
            Name = "frmSinhVien";
            Text = "frmSinhVien";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnKetthuc;
        private Button btnCapnhat;
        private TextBox txtHoten;
        private Label label1;
        private Label label2;
        private ListBox lbLopA;
        private ListBox lbLopB;
        private Button btnquaPhai;
        private Button btnQuatrai;
        private Button btnTatcaquaPhai;
        private Button btnTatcaquaTrai;
        private Button btnXoa;
    }
}