namespace Lab04_SudungCongCuTreeView
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            treeView1.ImageList = imgListIcon;
            TreeNode goc = treeView1.Nodes.Add("Ky tu dac biet");
            goc.ImageIndex = 2; // dua tren index cua imgList(batdau tu 0)

            TreeNode nodeCong = goc.Nodes.Add("+");
            TreeNode nodeTru = goc.Nodes.Add("-");
            TreeNode nodeNhan = goc.Nodes.Add("*");
            TreeNode nodeChia = goc.Nodes.Add("/");

            nodeCong.ImageIndex = 4;
            nodeTru.ImageIndex = 4;
            nodeNhan.ImageIndex = 4;
            nodeChia.ImageIndex = 4;

            nodeCong.SelectedImageIndex = 3;
            nodeTru.SelectedImageIndex = 3;
            nodeNhan.SelectedImageIndex = 3;
            nodeChia.SelectedImageIndex = 3;

            TreeNode gockytu = treeView1.Nodes.Add("Ky Tu");
            gockytu.ImageIndex = 2;
            gockytu.SelectedImageIndex = 2;
            for (char i ='a'; i<='z'; i++)
            {
                TreeNode kt = gockytu.Nodes.Add(i + " ");
                kt.ImageIndex = 4;
                kt.SelectedImageIndex= 3;
            }

            TreeNode gocdayso = treeView1.Nodes.Add("Day so");
            gockytu.ImageIndex = 2;
            gockytu.SelectedImageIndex = 2;
            for (int i = 0; i <= 9; i++)
            {
                TreeNode kt = gocdayso.Nodes.Add(i.ToString());
                kt.ImageIndex = 4;
                kt.SelectedImageIndex = 3;
            }
        }
    }
}
