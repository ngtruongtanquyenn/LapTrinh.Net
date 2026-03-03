namespace Lab04_SudungCongCuTreeView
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            toolStrip1 = new ToolStrip();
            TSBt1 = new ToolStripButton();
            TSBt2 = new ToolStripButton();
            treeView1 = new TreeView();
            imgListIcon = new ImageList(components);
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { TSBt1, TSBt2 });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(350, 27);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // TSBt1
            // 
            TSBt1.Image = (Image)resources.GetObject("TSBt1.Image");
            TSBt1.ImageTransparentColor = Color.Magenta;
            TSBt1.Name = "TSBt1";
            TSBt1.Size = new Size(94, 24);
            TSBt1.Text = "Mo Rong";
            // 
            // TSBt2
            // 
            TSBt2.Image = (Image)resources.GetObject("TSBt2.Image");
            TSBt2.ImageTransparentColor = Color.Magenta;
            TSBt2.Name = "TSBt2";
            TSBt2.Size = new Size(88, 24);
            TSBt2.Text = "Thu Gon";
            // 
            // treeView1
            // 
            treeView1.ImageIndex = 0;
            treeView1.ImageList = imgListIcon;
            treeView1.Location = new Point(15, 26);
            treeView1.Name = "treeView1";
            treeView1.SelectedImageIndex = 0;
            treeView1.Size = new Size(305, 430);
            treeView1.TabIndex = 1;
            // 
            // imgListIcon
            // 
            imgListIcon.ColorDepth = ColorDepth.Depth32Bit;
            imgListIcon.ImageStream = (ImageListStreamer)resources.GetObject("imgListIcon.ImageStream");
            imgListIcon.TransparentColor = Color.Transparent;
            imgListIcon.Images.SetKeyName(0, "1");
            imgListIcon.Images.SetKeyName(1, "2");
            imgListIcon.Images.SetKeyName(2, "3");
            imgListIcon.Images.SetKeyName(3, "4");
            imgListIcon.Images.SetKeyName(4, "5");
            imgListIcon.Images.SetKeyName(5, "6");
            imgListIcon.Images.SetKeyName(6, "7");
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(350, 467);
            Controls.Add(treeView1);
            Controls.Add(toolStrip1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripButton TSBt1;
        private ToolStripButton TSBt2;
        private TreeView treeView1;
        private ImageList imgListIcon;
    }
}
