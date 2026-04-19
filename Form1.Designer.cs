namespace CK_QLKS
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
            pnlSidebar = new Panel();
            button2 = new Button();
            button1 = new Button();
            btnMenuLoaiPhong = new Button();
            pnlHeader = new Panel();
            pnlContainer = new Panel();
            pnlSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = SystemColors.ControlLight;
            pnlSidebar.Controls.Add(button2);
            pnlSidebar.Controls.Add(button1);
            pnlSidebar.Controls.Add(btnMenuLoaiPhong);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(250, 419);
            pnlSidebar.TabIndex = 0;
            // 
            // button2
            // 
            button2.BackColor = Color.White;
            button2.Dock = DockStyle.Top;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(0, 120);
            button2.Name = "button2";
            button2.Size = new Size(250, 60);
            button2.TabIndex = 2;
            button2.Text = "Quản lý Dịch Vụ";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.Dock = DockStyle.Top;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(0, 60);
            button1.Name = "button1";
            button1.Size = new Size(250, 60);
            button1.TabIndex = 1;
            button1.Text = "Quản lý Khách Hàng";
            button1.UseVisualStyleBackColor = false;
            // 
            // btnMenuLoaiPhong
            // 
            btnMenuLoaiPhong.BackColor = Color.White;
            btnMenuLoaiPhong.Dock = DockStyle.Top;
            btnMenuLoaiPhong.FlatAppearance.BorderSize = 0;
            btnMenuLoaiPhong.FlatStyle = FlatStyle.Flat;
            btnMenuLoaiPhong.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuLoaiPhong.Location = new Point(0, 0);
            btnMenuLoaiPhong.Name = "btnMenuLoaiPhong";
            btnMenuLoaiPhong.Size = new Size(250, 60);
            btnMenuLoaiPhong.TabIndex = 0;
            btnMenuLoaiPhong.Text = "Quản lý Loại Phòng";
            btnMenuLoaiPhong.UseVisualStyleBackColor = false;
            btnMenuLoaiPhong.Click += btnMenuLoaiPhong_Click;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = SystemColors.ActiveBorder;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(250, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(670, 60);
            pnlHeader.TabIndex = 1;
            // 
            // pnlContainer
            // 
            pnlContainer.BackColor = Color.White;
            pnlContainer.Dock = DockStyle.Fill;
            pnlContainer.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            pnlContainer.Location = new Point(250, 60);
            pnlContainer.Name = "pnlContainer";
            pnlContainer.Size = new Size(670, 359);
            pnlContainer.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 419);
            Controls.Add(pnlContainer);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Phần mềm Quản lý Khách sạn";
            pnlSidebar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Panel pnlHeader;
        private Panel pnlContainer;
        private Button btnMenuLoaiPhong;
        private Button button2;
        private Button button1;
    }
}
