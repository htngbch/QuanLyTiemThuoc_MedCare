#nullable disable

namespace QuanLyTiemThuoc_MedCare.Forms
{
    partial class FrmBanThuoc
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.TextBox txtKhachHang;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblMaDonBS;
        private System.Windows.Forms.TextBox txtMaDonBS;
        private System.Windows.Forms.Label lblTenBacSi;
        private System.Windows.Forms.TextBox txtTenBacSi;
        private System.Windows.Forms.Label lblChonThuoc;
        private System.Windows.Forms.ComboBox cboChonThuoc;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.NumericUpDown numSoLuong;
        private System.Windows.Forms.Button btnThemGio;
        private System.Windows.Forms.Button btnXoaKhoiGio;

        private System.Windows.Forms.Panel pnlBottomBar;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Button btnThanhToan;

        private System.Windows.Forms.DataGridView dgvGioHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenThuoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonViTinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanhTien;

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
            grpThongTin = new GroupBox();
            btnXoaKhoiGio = new Button();
            btnThemGio = new Button();
            numSoLuong = new NumericUpDown();
            lblSoLuong = new Label();
            cboChonThuoc = new ComboBox();
            lblChonThuoc = new Label();
            txtTenBacSi = new TextBox();
            lblTenBacSi = new Label();
            txtMaDonBS = new TextBox();
            lblMaDonBS = new Label();
            txtSDT = new TextBox();
            lblSDT = new Label();
            txtKhachHang = new TextBox();
            lblKhachHang = new Label();
            pnlBottomBar = new Panel();
            btnThanhToan = new Button();
            lblTongTien = new Label();
            dgvGioHang = new DataGridView();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            pnlBottomBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGioHang).BeginInit();
            SuspendLayout();
            // 
            // grpThongTin
            // 
            grpThongTin.BackColor = Color.White;
            grpThongTin.Controls.Add(btnXoaKhoiGio);
            grpThongTin.Controls.Add(btnThemGio);
            grpThongTin.Controls.Add(numSoLuong);
            grpThongTin.Controls.Add(lblSoLuong);
            grpThongTin.Controls.Add(cboChonThuoc);
            grpThongTin.Controls.Add(lblChonThuoc);
            grpThongTin.Controls.Add(txtTenBacSi);
            grpThongTin.Controls.Add(lblTenBacSi);
            grpThongTin.Controls.Add(txtMaDonBS);
            grpThongTin.Controls.Add(lblMaDonBS);
            grpThongTin.Controls.Add(txtSDT);
            grpThongTin.Controls.Add(lblSDT);
            grpThongTin.Controls.Add(txtKhachHang);
            grpThongTin.Controls.Add(lblKhachHang);
            grpThongTin.Dock = DockStyle.Top;
            grpThongTin.Location = new Point(0, 0);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Padding = new Padding(12);
            grpThongTin.Size = new Size(1100, 148);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin khách hàng | Đơn thuốc bác sĩ (bắt buộc nếu có thuốc kê đơn Rx)";
            // 
            // btnXoaKhoiGio
            // 
            btnXoaKhoiGio.BackColor = Color.FromArgb(220, 38, 38);
            btnXoaKhoiGio.Cursor = Cursors.Hand;
            btnXoaKhoiGio.FlatStyle = FlatStyle.Flat;
            btnXoaKhoiGio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoaKhoiGio.ForeColor = Color.White;
            btnXoaKhoiGio.Location = new Point(725, 103);
            btnXoaKhoiGio.Name = "btnXoaKhoiGio";
            btnXoaKhoiGio.Size = new Size(125, 30);
            btnXoaKhoiGio.TabIndex = 13;
            btnXoaKhoiGio.Text = "Xóa khỏi đơn";
            btnXoaKhoiGio.UseVisualStyleBackColor = false;
            btnXoaKhoiGio.Click += BtnXoaKhoiGio_Click;
            // 
            // btnThemGio
            // 
            btnThemGio.BackColor = Color.FromArgb(2, 132, 199);
            btnThemGio.Cursor = Cursors.Hand;
            btnThemGio.FlatStyle = FlatStyle.Flat;
            btnThemGio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThemGio.ForeColor = Color.White;
            btnThemGio.Location = new Point(590, 103);
            btnThemGio.Name = "btnThemGio";
            btnThemGio.Size = new Size(125, 30);
            btnThemGio.TabIndex = 12;
            btnThemGio.Text = "Thêm vào đơn";
            btnThemGio.UseVisualStyleBackColor = false;
            btnThemGio.Click += BtnThemGio_Click;
            // 
            // numSoLuong
            // 
            numSoLuong.Location = new Point(496, 105);
            numSoLuong.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(80, 26);
            numSoLuong.TabIndex = 11;
            numSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Location = new Point(430, 108);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(60, 20);
            lblSoLuong.TabIndex = 10;
            lblSoLuong.Text = "SL mua:";
            // 
            // cboChonThuoc
            // 
            cboChonThuoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChonThuoc.FormattingEnabled = true;
            cboChonThuoc.Location = new Point(105, 105);
            cboChonThuoc.Name = "cboChonThuoc";
            cboChonThuoc.Size = new Size(310, 27);
            cboChonThuoc.TabIndex = 9;
            // 
            // lblChonThuoc
            // 
            lblChonThuoc.AutoSize = true;
            lblChonThuoc.Location = new Point(16, 108);
            lblChonThuoc.Name = "lblChonThuoc";
            lblChonThuoc.Size = new Size(87, 20);
            lblChonThuoc.TabIndex = 8;
            lblChonThuoc.Text = "Chọn thuốc:";
            // 
            // txtTenBacSi
            // 
            txtTenBacSi.Location = new Point(395, 65);
            txtTenBacSi.Name = "txtTenBacSi";
            txtTenBacSi.PlaceholderText = "Họ tên BS / Cơ sở khám";
            txtTenBacSi.Size = new Size(240, 26);
            txtTenBacSi.TabIndex = 7;
            // 
            // lblTenBacSi
            // 
            lblTenBacSi.AutoSize = true;
            lblTenBacSi.ForeColor = Color.Firebrick;
            lblTenBacSi.Location = new Point(295, 68);
            lblTenBacSi.Name = "lblTenBacSi";
            lblTenBacSi.Size = new Size(99, 20);
            lblTenBacSi.TabIndex = 6;
            lblTenBacSi.Text = "Bác sĩ kê đơn:";
            // 
            // txtMaDonBS
            // 
            txtMaDonBS.Location = new Point(105, 65);
            txtMaDonBS.Name = "txtMaDonBS";
            txtMaDonBS.PlaceholderText = "VD: RX-2026-01";
            txtMaDonBS.Size = new Size(170, 26);
            txtMaDonBS.TabIndex = 5;
            // 
            // lblMaDonBS
            // 
            lblMaDonBS.AutoSize = true;
            lblMaDonBS.ForeColor = Color.Firebrick;
            lblMaDonBS.Location = new Point(16, 68);
            lblMaDonBS.Name = "lblMaDonBS";
            lblMaDonBS.Size = new Size(84, 20);
            lblMaDonBS.TabIndex = 4;
            lblMaDonBS.Text = "Mã đơn BS:";
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(375, 27);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(140, 26);
            txtSDT.TabIndex = 3;
            // 
            // lblSDT
            // 
            lblSDT.AutoSize = true;
            lblSDT.Location = new Point(335, 30);
            lblSDT.Name = "lblSDT";
            lblSDT.Size = new Size(39, 20);
            lblSDT.TabIndex = 2;
            lblSDT.Text = "SĐT:";
            // 
            // txtKhachHang
            // 
            txtKhachHang.Location = new Point(105, 27);
            txtKhachHang.Name = "txtKhachHang";
            txtKhachHang.PlaceholderText = "Khách lẻ";
            txtKhachHang.Size = new Size(210, 26);
            txtKhachHang.TabIndex = 1;
            // 
            // lblKhachHang
            // 
            lblKhachHang.AutoSize = true;
            lblKhachHang.Location = new Point(16, 30);
            lblKhachHang.Name = "lblKhachHang";
            lblKhachHang.Size = new Size(89, 20);
            lblKhachHang.TabIndex = 0;
            lblKhachHang.Text = "Khách hàng:";
            // 
            // pnlBottomBar
            // 
            pnlBottomBar.BackColor = Color.White;
            pnlBottomBar.Controls.Add(btnThanhToan);
            pnlBottomBar.Controls.Add(lblTongTien);
            pnlBottomBar.Dock = DockStyle.Bottom;
            pnlBottomBar.Location = new Point(0, 624);
            pnlBottomBar.Name = "pnlBottomBar";
            pnlBottomBar.Padding = new Padding(16, 10, 16, 10);
            pnlBottomBar.Size = new Size(1100, 56);
            pnlBottomBar.TabIndex = 1;
            // 
            // btnThanhToan
            // 
            btnThanhToan.BackColor = Color.FromArgb(22, 163, 74);
            btnThanhToan.Cursor = Cursors.Hand;
            btnThanhToan.FlatStyle = FlatStyle.Flat;
            btnThanhToan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThanhToan.ForeColor = Color.White;
            btnThanhToan.Location = new Point(360, 11);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(220, 34);
            btnThanhToan.TabIndex = 1;
            btnThanhToan.Text = "Thanh toán & Xuất kho FEFO";
            btnThanhToan.UseVisualStyleBackColor = false;
            btnThanhToan.Click += BtnThanhToan_Click;
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.FromArgb(220, 38, 38);
            lblTongTien.Location = new Point(16, 16);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(219, 25);
            lblTongTien.TabIndex = 0;
            lblTongTien.Text = "Tổng thanh toán: 0 VNĐ";
            // 
            // dgvGioHang
            // 
            dgvGioHang.AllowUserToAddRows = false;
            dgvGioHang.AllowUserToDeleteRows = false;
            dgvGioHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGioHang.BackgroundColor = Color.White;
            dgvGioHang.BorderStyle = BorderStyle.None;
            dgvGioHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGioHang.Dock = DockStyle.Fill;
            dgvGioHang.Location = new Point(0, 148);
            dgvGioHang.MultiSelect = false;
            dgvGioHang.Name = "dgvGioHang";
            dgvGioHang.ReadOnly = true;
            dgvGioHang.RowHeadersVisible = false;
            dgvGioHang.RowHeadersWidth = 46;
            dgvGioHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGioHang.Size = new Size(1100, 476);
            dgvGioHang.TabIndex = 2;
            // 
            // FrmBanThuoc
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1100, 680);
            Controls.Add(dgvGioHang);
            Controls.Add(pnlBottomBar);
            Controls.Add(grpThongTin);
            Font = new Font("Segoe UI", 9.5F);
            Name = "FrmBanThuoc";
            Text = "Bán thuốc & Kê đơn (FEFO)";
            Load += FrmBanThuoc_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            pnlBottomBar.ResumeLayout(false);
            pnlBottomBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGioHang).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}
