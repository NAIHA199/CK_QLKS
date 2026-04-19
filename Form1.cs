namespace CK_QLKS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnMenuLoaiPhong_Click(object sender, EventArgs e)
        {
            // 1. Xóa hết những gì đang hiển thị ở giữa màn hình đi
            pnlContainer.Controls.Clear();

            // 2. Gọi cái màn hình Loại phòng ra
            ucLoaiPhong uc = new ucLoaiPhong();
            uc.Dock = DockStyle.Fill; // Cho nó lấp đầy khoảng trống

            // 3. Nhét nó vào cái Panel ở giữa form chính
            pnlContainer.Controls.Add(uc);
        }
    }
}
