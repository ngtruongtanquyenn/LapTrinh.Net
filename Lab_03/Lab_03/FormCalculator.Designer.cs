namespace Lab_03
{
    partial class FormCalculator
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtSoN = new TextBox();
            txtSoM = new TextBox();
            txtKetQua = new TextBox();
            button1 = new Button();
            btnTru = new Button();
            btnNhan = new Button();
            btnChia = new Button();
            btnXoa = new Button();
            btnOut = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(341, 55);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(0, 28);
            label1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Maroon;
            label2.Location = new Point(38, 9);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(708, 81);
            label2.TabIndex = 1;
            label2.Text = "Thực hiện các phép tính";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(51, 137);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(72, 38);
            label3.TabIndex = 2;
            label3.Text = "Số n";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(51, 206);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(80, 38);
            label4.TabIndex = 3;
            label4.Text = "Số m";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(51, 273);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(111, 38);
            label5.TabIndex = 4;
            label5.Text = "Kết quả";
            // 
            // txtSoN
            // 
            txtSoN.Location = new Point(227, 141);
            txtSoN.Margin = new Padding(4);
            txtSoN.Name = "txtSoN";
            txtSoN.Size = new Size(438, 34);
            txtSoN.TabIndex = 5;
            txtSoN.TextAlign = HorizontalAlignment.Right;
            // 
            // txtSoM
            // 
            txtSoM.Location = new Point(227, 209);
            txtSoM.Margin = new Padding(4);
            txtSoM.Name = "txtSoM";
            txtSoM.Size = new Size(438, 34);
            txtSoM.TabIndex = 6;
            txtSoM.TextAlign = HorizontalAlignment.Right;
            txtSoM.TextChanged += txtSoM_TextChanged;
            // 
            // txtKetQua
            // 
            txtKetQua.BackColor = SystemColors.Info;
            txtKetQua.Location = new Point(227, 277);
            txtKetQua.Margin = new Padding(4);
            txtKetQua.Name = "txtKetQua";
            txtKetQua.ReadOnly = true;
            txtKetQua.Size = new Size(438, 34);
            txtKetQua.TabIndex = 7;
            txtKetQua.TextAlign = HorizontalAlignment.Right;
            // 
            // button1
            // 
            button1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            button1.Location = new Point(182, 345);
            button1.Margin = new Padding(4);
            button1.Name = "button1";
            button1.Size = new Size(88, 41);
            button1.TabIndex = 8;
            button1.Text = "+";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnTru
            // 
            btnTru.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            btnTru.Location = new Point(291, 345);
            btnTru.Margin = new Padding(4);
            btnTru.Name = "btnTru";
            btnTru.Size = new Size(81, 41);
            btnTru.TabIndex = 9;
            btnTru.Text = "-";
            btnTru.UseVisualStyleBackColor = true;
            btnTru.Click += btnTru_Click;
            // 
            // btnNhan
            // 
            btnNhan.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            btnNhan.Location = new Point(402, 345);
            btnNhan.Margin = new Padding(4);
            btnNhan.Name = "btnNhan";
            btnNhan.Size = new Size(82, 41);
            btnNhan.TabIndex = 10;
            btnNhan.Text = "*";
            btnNhan.UseVisualStyleBackColor = true;
            btnNhan.Click += btnNhan_Click;
            // 
            // btnChia
            // 
            btnChia.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            btnChia.Location = new Point(512, 345);
            btnChia.Margin = new Padding(4);
            btnChia.Name = "btnChia";
            btnChia.Size = new Size(89, 41);
            btnChia.TabIndex = 11;
            btnChia.Text = "/";
            btnChia.UseVisualStyleBackColor = true;
            btnChia.Click += btnChia_Click;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            btnXoa.Location = new Point(627, 345);
            btnXoa.Margin = new Padding(4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(92, 41);
            btnXoa.TabIndex = 12;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnOut
            // 
            btnOut.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            btnOut.Location = new Point(755, 345);
            btnOut.Margin = new Padding(4);
            btnOut.Name = "btnOut";
            btnOut.Size = new Size(92, 41);
            btnOut.TabIndex = 13;
            btnOut.Text = "Thoát";
            btnOut.UseVisualStyleBackColor = true;
            btnOut.Click += btnOut_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(955, 510);
            Controls.Add(btnOut);
            Controls.Add(btnXoa);
            Controls.Add(btnChia);
            Controls.Add(btnNhan);
            Controls.Add(btnTru);
            Controls.Add(button1);
            Controls.Add(txtKetQua);
            Controls.Add(txtSoM);
            Controls.Add(txtSoN);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtSoN;
        private TextBox txtSoM;
        private TextBox txtKetQua;
        private Button button1;
        private Button btnTru;
        private Button btnNhan;
        private Button btnChia;
        private Button btnXoa;
        private Button btnOut;
    }
}
