namespace Lab_03
{
    partial class FormUocBoi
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
            groupBox1 = new GroupBox();
            txtB = new TextBox();
            txtA = new TextBox();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            rdBscnn = new RadioButton();
            rdUSCNL = new RadioButton();
            groupBox3 = new GroupBox();
            btnThoat = new Button();
            btnBoQua = new Button();
            btnTim = new Button();
            txtKetQua = new TextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtB);
            groupBox1.Controls.Add(txtA);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 21);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(447, 148);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Nhập";
            // 
            // txtB
            // 
            txtB.Location = new Point(53, 83);
            txtB.Name = "txtB";
            txtB.Size = new Size(370, 27);
            txtB.TabIndex = 4;
            txtB.TextAlign = HorizontalAlignment.Center;
            // 
            // txtA
            // 
            txtA.Location = new Point(53, 43);
            txtA.Name = "txtA";
            txtA.Size = new Size(370, 27);
            txtA.TabIndex = 3;
            txtA.TextAlign = HorizontalAlignment.Center;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(7, 90);
            label2.Name = "label2";
            label2.Size = new Size(25, 20);
            label2.TabIndex = 2;
            label2.Text = "B :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 50);
            label1.Name = "label1";
            label1.Size = new Size(26, 20);
            label1.TabIndex = 1;
            label1.Text = "A :";
            label1.Click += label1_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(rdBscnn);
            groupBox2.Controls.Add(rdUSCNL);
            groupBox2.Location = new Point(478, 21);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(145, 148);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Chon, tìm";
            // 
            // rdBscnn
            // 
            rdBscnn.AutoSize = true;
            rdBscnn.Location = new Point(22, 83);
            rdBscnn.Name = "rdBscnn";
            rdBscnn.Size = new Size(78, 24);
            rdBscnn.TabIndex = 1;
            rdBscnn.TabStop = true;
            rdBscnn.Text = "BSCNN";
            rdBscnn.UseVisualStyleBackColor = true;
            // 
            // rdUSCNL
            // 
            rdUSCNL.AutoSize = true;
            rdUSCNL.Location = new Point(22, 43);
            rdUSCNL.Name = "rdUSCNL";
            rdUSCNL.Size = new Size(75, 24);
            rdUSCNL.TabIndex = 0;
            rdUSCNL.TabStop = true;
            rdUSCNL.Text = "USCLN";
            rdUSCNL.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnThoat);
            groupBox3.Controls.Add(btnBoQua);
            groupBox3.Controls.Add(btnTim);
            groupBox3.Controls.Add(txtKetQua);
            groupBox3.Location = new Point(12, 196);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(611, 159);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Kết Quả";
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(402, 85);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 50);
            btnThoat.TabIndex = 8;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnBoQua
            // 
            btnBoQua.Location = new Point(282, 85);
            btnBoQua.Name = "btnBoQua";
            btnBoQua.Size = new Size(94, 50);
            btnBoQua.TabIndex = 7;
            btnBoQua.Text = "Bỏ Qua";
            btnBoQua.UseVisualStyleBackColor = true;
            btnBoQua.Click += btnBoQua_Click;
            // 
            // btnTim
            // 
            btnTim.Location = new Point(160, 85);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(94, 50);
            btnTim.TabIndex = 6;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // 
            // txtKetQua
            // 
            txtKetQua.BackColor = Color.Silver;
            txtKetQua.ForeColor = SystemColors.WindowFrame;
            txtKetQua.Location = new Point(91, 26);
            txtKetQua.Name = "txtKetQua";
            txtKetQua.ReadOnly = true;
            txtKetQua.Size = new Size(485, 27);
            txtKetQua.TabIndex = 5;
            txtKetQua.TextAlign = HorizontalAlignment.Center;
            // 
            // FormUocBoi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(643, 380);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "FormUocBoi";
            Text = "FormUocBoi";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private TextBox txtB;
        private TextBox txtA;
        private Label label2;
        private GroupBox groupBox2;
        private RadioButton rdBscnn;
        private RadioButton rdUSCNL;
        private GroupBox groupBox3;
        private Button btnThoat;
        private Button btnBoQua;
        private Button btnTim;
        private TextBox txtKetQua;
    }
}