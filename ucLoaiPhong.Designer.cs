namespace CK_QLKS
{
    partial class ucLoaiPhong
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            btnxoa = new Button();
            btnsua = new Button();
            btnthem = new Button();
            txtDonGia = new TextBox();
            txtTenLoaiPhong = new TextBox();
            txtMaLoaiPhong = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dgvLoaiPhong = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiPhong).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnxoa);
            groupBox1.Controls.Add(btnsua);
            groupBox1.Controls.Add(btnthem);
            groupBox1.Controls.Add(txtDonGia);
            groupBox1.Controls.Add(txtTenLoaiPhong);
            groupBox1.Controls.Add(txtMaLoaiPhong);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(900, 271);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin loại phòng";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // btnxoa
            // 
            btnxoa.Location = new Point(435, 180);
            btnxoa.Name = "btnxoa";
            btnxoa.Size = new Size(79, 41);
            btnxoa.TabIndex = 9;
            btnxoa.Text = "Xóa";
            btnxoa.UseVisualStyleBackColor = true;
            btnxoa.Click += btnxoa_Click;
            // 
            // btnsua
            // 
            btnsua.Location = new Point(435, 117);
            btnsua.Name = "btnsua";
            btnsua.Size = new Size(79, 41);
            btnsua.TabIndex = 8;
            btnsua.Text = "Sửa";
            btnsua.UseVisualStyleBackColor = true;
            btnsua.Click += btnsua_Click;
            // 
            // btnthem
            // 
            btnthem.Location = new Point(435, 51);
            btnthem.Name = "btnthem";
            btnthem.Size = new Size(79, 41);
            btnthem.TabIndex = 7;
            btnthem.Text = "Thêm";
            btnthem.UseVisualStyleBackColor = true;
            btnthem.Click += btnthem_Click;
            // 
            // txtDonGia
            // 
            txtDonGia.Location = new Point(217, 180);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(125, 27);
            txtDonGia.TabIndex = 6;
            // 
            // txtTenLoaiPhong
            // 
            txtTenLoaiPhong.Location = new Point(217, 124);
            txtTenLoaiPhong.Name = "txtTenLoaiPhong";
            txtTenLoaiPhong.Size = new Size(125, 27);
            txtTenLoaiPhong.TabIndex = 5;
            // 
            // txtMaLoaiPhong
            // 
            txtMaLoaiPhong.Location = new Point(217, 65);
            txtMaLoaiPhong.Name = "txtMaLoaiPhong";
            txtMaLoaiPhong.Size = new Size(125, 27);
            txtMaLoaiPhong.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(51, 187);
            label3.Name = "label3";
            label3.Size = new Size(65, 20);
            label3.TabIndex = 3;
            label3.Text = "Đơn giá:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(51, 127);
            label2.Name = "label2";
            label2.Size = new Size(111, 20);
            label2.TabIndex = 2;
            label2.Text = "Tên loại phòng:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(51, 72);
            label1.Name = "label1";
            label1.Size = new Size(109, 20);
            label1.TabIndex = 1;
            label1.Text = "Mã loại phòng:";
            // 
            // dgvLoaiPhong
            // 
            dgvLoaiPhong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoaiPhong.Dock = DockStyle.Fill;
            dgvLoaiPhong.Location = new Point(0, 271);
            dgvLoaiPhong.Name = "dgvLoaiPhong";
            dgvLoaiPhong.RowHeadersWidth = 51;
            dgvLoaiPhong.Size = new Size(900, 329);
            dgvLoaiPhong.TabIndex = 1;
            dgvLoaiPhong.CellClick += dgvLoaiPhong_CellClick;
            dgvLoaiPhong.CellContentClick += dgvLoaiPhong_CellContentClick;
            // 
            // ucLoaiPhong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvLoaiPhong);
            Controls.Add(groupBox1);
            Name = "ucLoaiPhong";
            Size = new Size(900, 600);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiPhong).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private TextBox txtDonGia;
        private TextBox txtTenLoaiPhong;
        private TextBox txtMaLoaiPhong;
        private Label label3;
        private Label label2;
        private Button btnxoa;
        private Button btnsua;
        private Button btnthem;
        private DataGridView dgvLoaiPhong;
    }
}
