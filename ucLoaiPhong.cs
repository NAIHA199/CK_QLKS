using QuanLyKhachSan_LTUD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CK_QLKS
{
    public partial class ucLoaiPhong : UserControl
    {
        KetNoi kn = new KetNoi(); // Gọi file KetNoi.cs ra để dùng
        public ucLoaiPhong()
        {
            InitializeComponent();
        }
        private void LoadData()
        {
            string sql = "SELECT MaLoaiPhong as 'Mã loại', TenLoaiPhong as 'Tên loại phòng', DonGia as 'Đơn giá' FROM LOAIPHONG";
            dgvLoaiPhong.DataSource = kn.LayDuLieu(sql);
        }

        // HÀM 2: LÀM MỚI CÁC Ô NHẬP LIỆU (Xóa trắng)
        private void LamMoi()
        {
            txtMaLoaiPhong.Text = "";
            txtTenLoaiPhong.Text = "";
            txtDonGia.Text = "";
            txtMaLoaiPhong.Enabled = true; // Mở khóa lại ô Mã phòng để gõ
            txtMaLoaiPhong.Focus(); // Nháy chuột sẵn vào ô Mã
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        private void ucLoaiPhong_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private void btnthem_Click(object sender, EventArgs e)
        {
            string ma = txtMaLoaiPhong.Text.Trim();
            string ten = txtTenLoaiPhong.Text.Trim();
            string gia = txtDonGia.Text.Trim();

            // 1. Kiểm tra rỗng
            if (ma == "" || ten == "" || gia == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Kiểm tra trùng mã
            string checkSql = "SELECT COUNT(*) FROM LOAIPHONG WHERE MaLoaiPhong = '" + ma + "'";
            DataTable dtCheck = kn.LayDuLieu(checkSql);
            if (dtCheck.Rows[0][0].ToString() != "0")
            {
                MessageBox.Show("Mã loại phòng này đã tồn tại. Vui lòng nhập mã khác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. Thực hiện thêm
            string sql = "INSERT INTO LOAIPHONG VALUES('" + ma + "', N'" + ten + "', " + gia + ")";
            if (kn.ThucThi(sql))
            {
                MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData(); // Cập nhật lại bảng
                LamMoi();   // Xóa trắng các ô TextBox
            }
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            string ma = txtMaLoaiPhong.Text.Trim();
            string ten = txtTenLoaiPhong.Text.Trim();
            string gia = txtDonGia.Text.Trim();

            if (ma == "") { MessageBox.Show("Vui lòng chọn loại phòng để sửa!"); return; }

            string sql = "UPDATE LOAIPHONG SET TenLoaiPhong = N'" + ten + "', DonGia = " + gia + " WHERE MaLoaiPhong = '" + ma + "'";
            if (kn.ThucThi(sql))
            {
                MessageBox.Show("Sửa thành công!");
                LoadData(); LamMoi();
            }
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaLoaiPhong.Text.Trim();
            if (ma == "") { MessageBox.Show("Vui lòng chọn loại phòng cần xóa!"); return; }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Xác nhận", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                string sql = "DELETE FROM LOAIPHONG WHERE MaLoaiPhong = '" + ma + "'";
                if (kn.ThucThi(sql))
                {
                    MessageBox.Show("Đã xóa thành công!");
                    LoadData(); LamMoi();
                }
            }
        }

        private void dgvLoaiPhong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvLoaiPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLoaiPhong.Rows[e.RowIndex];
                txtMaLoaiPhong.Text = row.Cells[0].Value?.ToString() ?? "";
                txtTenLoaiPhong.Text = row.Cells[1].Value?.ToString() ?? "";
                txtDonGia.Text = row.Cells[2].Value?.ToString() ?? "";
                txtMaLoaiPhong.Enabled = false;
            }
        }
    }
}
