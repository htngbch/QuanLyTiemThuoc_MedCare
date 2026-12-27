#nullable disable

namespace QuanLyTiemThuoc_MedCare.Forms
{
    partial class FrmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnThuoc;
        private System.Windows.Forms.Button btnLo;
        private System.Windows.Forms.Button btnBan;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Button btnDangXuat;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            pnlSidebar = new Panel();
            btnDangXuat = new Button();
            btnThongKe = new Button();
            btnBan = new Button();
            btnLo = new Button();
            btnThuoc = new Button();
            lblBrand = new Label();
            pnlBottom = new Panel();
            lblStatus = new Label();
            pnlContent = new Panel();
            pnlSidebar.SuspendLayout();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(30, 41, 59);
            pnlSidebar.Controls.Add(btnDangXuat);
            pnlSidebar.Controls.Add(btnThongKe);
            pnlSidebar.Controls.Add(btnBan);
            pnlSidebar.Controls.Add(btnLo);
            pnlSidebar.Controls.Add(btnThuoc);
            pnlSidebar.Controls.Add(lblBrand);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(235, 728);
            pnlSidebar.TabIndex = 0;
            // 
            // btnDangXuat
            // 
            btnDangXuat.BackColor = Color.FromArgb(127, 29, 29);
            btnDangXuat.Cursor = Cursors.Hand;
            btnDangXuat.Dock = DockStyle.Bottom;
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDangXuat.ForeColor = Color.White;
            btnDangXuat.Location = new Point(0, 680);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(235, 48);
            btnDangXuat.TabIndex = 5;
            btnDangXuat.Text = "   Đăng xuất";
            btnDangXuat.TextAlign = ContentAlignment.MiddleLeft;
            btnDangXuat.UseVisualStyleBackColor = false;
            btnDangXuat.Click += BtnDangXuat_Click;
            // 
            // btnThongKe
            // 
            btnThongKe.Cursor = Cursors.Hand;
            btnThongKe.Dock = DockStyle.Top;
            btnThongKe.FlatAppearance.BorderSize = 0;
            btnThongKe.FlatStyle = FlatStyle.Flat;
            btnThongKe.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThongKe.ForeColor = Color.White;
            btnThongKe.Location = new Point(0, 229);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(235, 48);
            btnThongKe.TabIndex = 4;
            btnThongKe.Text = "   4. Thống kê | Doanh thu";
            btnThongKe.TextAlign = ContentAlignment.MiddleLeft;
            btnThongKe.UseVisualStyleBackColor = true;
            btnThongKe.Click += BtnThongKe_Click;
            // 
            // btnBan
            // 
            btnBan.Cursor = Cursors.Hand;
            btnBan.Dock = DockStyle.Top;
            btnBan.FlatAppearance.BorderSize = 0;
            btnBan.FlatStyle = FlatStyle.Flat;
            btnBan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBan.ForeColor = Color.White;
            btnBan.Location = new Point(0, 181);
            btnBan.Name = "btnBan";
            btnBan.Size = new Size(235, 48);
            btnBan.TabIndex = 3;
            btnBan.Text = "   3. Bán thuốc | Kê đơn";
            btnBan.TextAlign = ContentAlignment.MiddleLeft;
            btnBan.UseVisualStyleBackColor = true;
            btnBan.Click += BtnBan_Click;
            // 
            // btnLo
            // 
            btnLo.Cursor = Cursors.Hand;
            btnLo.Dock = DockStyle.Top;
            btnLo.FlatAppearance.BorderSize = 0;
            btnLo.FlatStyle = FlatStyle.Flat;
            btnLo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLo.ForeColor = Color.White;
            btnLo.Location = new Point(0, 133);
            btnLo.Name = "btnLo";
            btnLo.Size = new Size(235, 48);
            btnLo.TabIndex = 2;
            btnLo.Text = "   2. Quản lý Lô | HSD";
            btnLo.TextAlign = ContentAlignment.MiddleLeft;
            btnLo.UseVisualStyleBackColor = true;
            btnLo.Click += BtnLo_Click;
            // 
            // btnThuoc
            // 
            btnThuoc.Cursor = Cursors.Hand;
            btnThuoc.Dock = DockStyle.Top;
            btnThuoc.FlatAppearance.BorderSize = 0;
            btnThuoc.FlatStyle = FlatStyle.Flat;
            btnThuoc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThuoc.ForeColor = Color.White;
            btnThuoc.Location = new Point(0, 85);
            btnThuoc.Name = "btnThuoc";
            btnThuoc.Size = new Size(235, 48);
            btnThuoc.TabIndex = 1;
            btnThuoc.Text = "   1. Danh mục | Thuốc";
            btnThuoc.TextAlign = ContentAlignment.MiddleLeft;
            btnThuoc.UseVisualStyleBackColor = true;
            btnThuoc.Click += BtnThuoc_Click;
            // 
            // lblBrand
            // 
            lblBrand.BackColor = Color.FromArgb(15, 23, 42);
            lblBrand.Dock = DockStyle.Top;
            lblBrand.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(0, 0);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(235, 85);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "MEDCARE\nPHARMACY";
            lblBrand.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlBottom
            // 
            pnlBottom.BackColor = Color.FromArgb(226, 232, 240);
            pnlBottom.Controls.Add(lblStatus);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 728);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(1280, 32);
            pnlBottom.TabIndex = 1;
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.ForeColor = Color.FromArgb(30, 41, 59);
            lblStatus.Location = new Point(0, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Padding = new Padding(12, 0, 0, 0);
            lblStatus.Size = new Size(1280, 32);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Đang khởi tạo hệ thống...";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(244, 246, 249);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(235, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1045, 728);
            pnlContent.TabIndex = 2;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 760);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlBottom);
            Font = new Font("Segoe UI", 9.5F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PHẦN MỀM QUẢN LÝ TIỆM THUỐC TÂY - MEDCARE";
            WindowState = FormWindowState.Maximized;
            Load += FrmMain_Load;
            pnlSidebar.ResumeLayout(false);
            pnlBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}
