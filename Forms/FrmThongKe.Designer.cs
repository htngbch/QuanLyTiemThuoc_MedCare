#nullable disable

namespace QuanLyTiemThuoc_MedCare.Forms
{
    partial class FrmThongKe
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Button btnHomNay;
        private System.Windows.Forms.Button btn7Ngay;
        private System.Windows.Forms.Button btnThangNay;

        private System.Windows.Forms.Panel pnlKpi;
        private System.Windows.Forms.Panel cardDoanhThu;
        private System.Windows.Forms.Label lblTitleDoanhThu;
        private System.Windows.Forms.Label lblTongDoanhThu;
        private System.Windows.Forms.Panel cardHoaDon;
        private System.Windows.Forms.Label lblTitleHoaDon;
        private System.Windows.Forms.Label lblTongHoaDon;
        private System.Windows.Forms.Panel cardSoLuong;
        private System.Windows.Forms.Label lblTitleSoLuong;
        private System.Windows.Forms.Label lblTongSoLuong;
        private System.Windows.Forms.Panel cardTopNhom;
        private System.Windows.Forms.Label lblTitleTopNhom;
        private System.Windows.Forms.Label lblTopNhom;

        private System.Windows.Forms.Panel pnlChart;
        private System.Windows.Forms.Label lblChartTitle;

        private System.Windows.Forms.DataGridView dgvThongKe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenNhomThuoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuongBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoHoaDon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTongDoanhThu;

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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle doanhThuStyle = new System.Windows.Forms.DataGridViewCellStyle();
            pnlTop = new Panel();
            btnThangNay = new Button();
            btn7Ngay = new Button();
            btnHomNay = new Button();
            btnThongKe = new Button();
            dtpDenNgay = new DateTimePicker();
            lblDenNgay = new Label();
            dtpTuNgay = new DateTimePicker();
            lblTuNgay = new Label();
            pnlKpi = new Panel();
            cardTopNhom = new Panel();
            lblTopNhom = new Label();
            lblTitleTopNhom = new Label();
            cardSoLuong = new Panel();
            lblTongSoLuong = new Label();
            lblTitleSoLuong = new Label();
            cardHoaDon = new Panel();
            lblTongHoaDon = new Label();
            lblTitleHoaDon = new Label();
            cardDoanhThu = new Panel();
            lblTongDoanhThu = new Label();
            lblTitleDoanhThu = new Label();
            pnlChart = new Panel();
            lblChartTitle = new Label();
            dgvThongKe = new DataGridView();
            colTenNhomThuoc = new DataGridViewTextBoxColumn();
            colSoLuongBan = new DataGridViewTextBoxColumn();
            colSoHoaDon = new DataGridViewTextBoxColumn();
            colTongDoanhThu = new DataGridViewTextBoxColumn();
            pnlTop.SuspendLayout();
            pnlKpi.SuspendLayout();
            cardTopNhom.SuspendLayout();
            cardSoLuong.SuspendLayout();
            cardHoaDon.SuspendLayout();
            cardDoanhThu.SuspendLayout();
            pnlChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThongKe).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.White;
            pnlTop.Controls.Add(btnThangNay);
            pnlTop.Controls.Add(btn7Ngay);
            pnlTop.Controls.Add(btnHomNay);
            pnlTop.Controls.Add(btnThongKe);
            pnlTop.Controls.Add(dtpDenNgay);
            pnlTop.Controls.Add(lblDenNgay);
            pnlTop.Controls.Add(dtpTuNgay);
            pnlTop.Controls.Add(lblTuNgay);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(12, 14, 12, 10);
            pnlTop.Size = new Size(1100, 60);
            pnlTop.TabIndex = 0;
            // 
            // lblTuNgay
            // 
            lblTuNgay.AutoSize = true;
            lblTuNgay.Location = new Point(16, 20);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Size = new Size(58, 17);
            lblTuNgay.TabIndex = 0;
            lblTuNgay.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Format = DateTimePickerFormat.Short;
            dtpTuNgay.Location = new Point(80, 17);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(125, 24);
            dtpTuNgay.TabIndex = 1;
            // 
            // lblDenNgay
            // 
            lblDenNgay.AutoSize = true;
            lblDenNgay.Location = new Point(218, 20);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Size = new Size(66, 17);
            lblDenNgay.TabIndex = 2;
            lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Format = DateTimePickerFormat.Short;
            dtpDenNgay.Location = new Point(290, 17);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(125, 24);
            dtpDenNgay.TabIndex = 3;
            // 
            // btnThongKe
            // 
            btnThongKe.BackColor = Color.FromArgb(2, 132, 199);
            btnThongKe.Cursor = Cursors.Hand;
            btnThongKe.FlatStyle = FlatStyle.Flat;
            btnThongKe.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThongKe.ForeColor = Color.White;
            btnThongKe.Location = new Point(432, 14);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(115, 30);
            btnThongKe.TabIndex = 4;
            btnThongKe.Text = "Thống kê";
            btnThongKe.UseVisualStyleBackColor = false;
            btnThongKe.Click += BtnThongKe_Click;
            // 
            // btnHomNay
            // 
            btnHomNay.BackColor = Color.FromArgb(241, 245, 249);
            btnHomNay.Cursor = Cursors.Hand;
            btnHomNay.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnHomNay.FlatStyle = FlatStyle.Flat;
            btnHomNay.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnHomNay.ForeColor = Color.FromArgb(51, 65, 85);
            btnHomNay.Location = new Point(570, 15);
            btnHomNay.Name = "btnHomNay";
            btnHomNay.Size = new Size(85, 28);
            btnHomNay.TabIndex = 5;
            btnHomNay.Text = "Hôm nay";
            btnHomNay.UseVisualStyleBackColor = false;
            btnHomNay.Click += BtnHomNay_Click;
            // 
            // btn7Ngay
            // 
            btn7Ngay.BackColor = Color.FromArgb(241, 245, 249);
            btn7Ngay.Cursor = Cursors.Hand;
            btn7Ngay.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btn7Ngay.FlatStyle = FlatStyle.Flat;
            btn7Ngay.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btn7Ngay.ForeColor = Color.FromArgb(51, 65, 85);
            btn7Ngay.Location = new Point(663, 15);
            btn7Ngay.Name = "btn7Ngay";
            btn7Ngay.Size = new Size(85, 28);
            btn7Ngay.TabIndex = 6;
            btn7Ngay.Text = "7 ngày";
            btn7Ngay.UseVisualStyleBackColor = false;
            btn7Ngay.Click += Btn7Ngay_Click;
            // 
            // btnThangNay
            // 
            btnThangNay.BackColor = Color.FromArgb(241, 245, 249);
            btnThangNay.Cursor = Cursors.Hand;
            btnThangNay.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnThangNay.FlatStyle = FlatStyle.Flat;
            btnThangNay.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnThangNay.ForeColor = Color.FromArgb(51, 65, 85);
            btnThangNay.Location = new Point(756, 15);
            btnThangNay.Name = "btnThangNay";
            btnThangNay.Size = new Size(92, 28);
            btnThangNay.TabIndex = 7;
            btnThangNay.Text = "Tháng này";
            btnThangNay.UseVisualStyleBackColor = false;
            btnThangNay.Click += BtnThangNay_Click;
            // 
            // pnlKpi
            // 
            pnlKpi.BackColor = Color.FromArgb(244, 246, 249);
            pnlKpi.Controls.Add(cardTopNhom);
            pnlKpi.Controls.Add(cardSoLuong);
            pnlKpi.Controls.Add(cardHoaDon);
            pnlKpi.Controls.Add(cardDoanhThu);
            pnlKpi.Dock = DockStyle.Top;
            pnlKpi.Location = new Point(0, 60);
            pnlKpi.Name = "pnlKpi";
            pnlKpi.Padding = new Padding(12, 12, 12, 12);
            pnlKpi.Size = new Size(1100, 108);
            pnlKpi.TabIndex = 1;
            // 
            // cardDoanhThu
            // 
            cardDoanhThu.BackColor = Color.FromArgb(22, 163, 74);
            cardDoanhThu.Controls.Add(lblTongDoanhThu);
            cardDoanhThu.Controls.Add(lblTitleDoanhThu);
            cardDoanhThu.Location = new Point(16, 14);
            cardDoanhThu.Name = "cardDoanhThu";
            cardDoanhThu.Padding = new Padding(14, 10, 14, 10);
            cardDoanhThu.Size = new Size(255, 80);
            cardDoanhThu.TabIndex = 0;
            // 
            // lblTitleDoanhThu
            // 
            lblTitleDoanhThu.AutoSize = true;
            lblTitleDoanhThu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTitleDoanhThu.ForeColor = Color.FromArgb(220, 252, 231);
            lblTitleDoanhThu.Location = new Point(14, 12);
            lblTitleDoanhThu.Name = "lblTitleDoanhThu";
            lblTitleDoanhThu.Size = new Size(110, 15);
            lblTitleDoanhThu.TabIndex = 0;
            lblTitleDoanhThu.Text = "TỔNG DOANH THU";
            // 
            // lblTongDoanhThu
            // 
            lblTongDoanhThu.AutoSize = true;
            lblTongDoanhThu.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTongDoanhThu.ForeColor = Color.White;
            lblTongDoanhThu.Location = new Point(14, 38);
            lblTongDoanhThu.Name = "lblTongDoanhThu";
            lblTongDoanhThu.Size = new Size(73, 25);
            lblTongDoanhThu.TabIndex = 1;
            lblTongDoanhThu.Text = "0 VNĐ";
            // 
            // cardHoaDon
            // 
            cardHoaDon.BackColor = Color.FromArgb(2, 132, 199);
            cardHoaDon.Controls.Add(lblTongHoaDon);
            cardHoaDon.Controls.Add(lblTitleHoaDon);
            cardHoaDon.Location = new Point(287, 14);
            cardHoaDon.Name = "cardHoaDon";
            cardHoaDon.Padding = new Padding(14, 10, 14, 10);
            cardHoaDon.Size = new Size(255, 80);
            cardHoaDon.TabIndex = 1;
            // 
            // lblTitleHoaDon
            // 
            lblTitleHoaDon.AutoSize = true;
            lblTitleHoaDon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTitleHoaDon.ForeColor = Color.FromArgb(224, 242, 254);
            lblTitleHoaDon.Location = new Point(14, 12);
            lblTitleHoaDon.Name = "lblTitleHoaDon";
            lblTitleHoaDon.Size = new Size(95, 15);
            lblTitleHoaDon.TabIndex = 0;
            lblTitleHoaDon.Text = "TỔNG HÓA ĐƠN";
            // 
            // lblTongHoaDon
            // 
            lblTongHoaDon.AutoSize = true;
            lblTongHoaDon.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTongHoaDon.ForeColor = Color.White;
            lblTongHoaDon.Location = new Point(14, 38);
            lblTongHoaDon.Name = "lblTongHoaDon";
            lblTongHoaDon.Size = new Size(62, 25);
            lblTongHoaDon.TabIndex = 1;
            lblTongHoaDon.Text = "0 đơn";
            // 
            // cardSoLuong
            // 
            cardSoLuong.BackColor = Color.FromArgb(124, 58, 237);
            cardSoLuong.Controls.Add(lblTongSoLuong);
            cardSoLuong.Controls.Add(lblTitleSoLuong);
            cardSoLuong.Location = new Point(558, 14);
            cardSoLuong.Name = "cardSoLuong";
            cardSoLuong.Padding = new Padding(14, 10, 14, 10);
            cardSoLuong.Size = new Size(255, 80);
            cardSoLuong.TabIndex = 2;
            // 
            // lblTitleSoLuong
            // 
            lblTitleSoLuong.AutoSize = true;
            lblTitleSoLuong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTitleSoLuong.ForeColor = Color.FromArgb(237, 233, 254);
            lblTitleSoLuong.Location = new Point(14, 12);
            lblTitleSoLuong.Name = "lblTitleSoLuong";
            lblTitleSoLuong.Size = new Size(116, 15);
            lblTitleSoLuong.TabIndex = 0;
            lblTitleSoLuong.Text = "SỐ LƯỢNG ĐÃ BÁN";
            // 
            // lblTongSoLuong
            // 
            lblTongSoLuong.AutoSize = true;
            lblTongSoLuong.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTongSoLuong.ForeColor = Color.White;
            lblTongSoLuong.Location = new Point(14, 38);
            lblTongSoLuong.Name = "lblTongSoLuong";
            lblTongSoLuong.Size = new Size(105, 25);
            lblTongSoLuong.TabIndex = 1;
            lblTongSoLuong.Text = "0 sản phẩm";
            // 
            // cardTopNhom
            // 
            cardTopNhom.BackColor = Color.FromArgb(234, 88, 12);
            cardTopNhom.Controls.Add(lblTopNhom);
            cardTopNhom.Controls.Add(lblTitleTopNhom);
            cardTopNhom.Location = new Point(829, 14);
            cardTopNhom.Name = "cardTopNhom";
            cardTopNhom.Padding = new Padding(14, 10, 14, 10);
            cardTopNhom.Size = new Size(255, 80);
            cardTopNhom.TabIndex = 3;
            // 
            // lblTitleTopNhom
            // 
            lblTitleTopNhom.AutoSize = true;
            lblTitleTopNhom.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTitleTopNhom.ForeColor = Color.FromArgb(255, 237, 213);
            lblTitleTopNhom.Location = new Point(14, 12);
            lblTitleTopNhom.Name = "lblTitleTopNhom";
            lblTitleTopNhom.Size = new Size(109, 15);
            lblTitleTopNhom.TabIndex = 0;
            lblTitleTopNhom.Text = "NHÓM DẪN ĐẦU";
            // 
            // lblTopNhom
            // 
            lblTopNhom.AutoSize = true;
            lblTopNhom.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTopNhom.ForeColor = Color.White;
            lblTopNhom.Location = new Point(14, 40);
            lblTopNhom.Name = "lblTopNhom";
            lblTopNhom.Size = new Size(88, 21);
            lblTopNhom.TabIndex = 1;
            lblTopNhom.Text = "Chưa có";
            // 
            // pnlChart
            // 
            pnlChart.BackColor = Color.White;
            pnlChart.Controls.Add(lblChartTitle);
            pnlChart.Dock = DockStyle.Right;
            pnlChart.Location = new Point(660, 168);
            pnlChart.Name = "pnlChart";
            pnlChart.Padding = new Padding(14);
            pnlChart.Size = new Size(440, 512);
            pnlChart.TabIndex = 2;
            pnlChart.Paint += PnlChart_Paint;
            // 
            // lblChartTitle
            // 
            lblChartTitle.Dock = DockStyle.Top;
            lblChartTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblChartTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblChartTitle.Location = new Point(14, 14);
            lblChartTitle.Name = "lblChartTitle";
            lblChartTitle.Size = new Size(412, 32);
            lblChartTitle.TabIndex = 0;
            lblChartTitle.Text = "Tỷ trọng doanh thu theo nhóm";
            // 
            // dgvThongKe
            // 
            dgvThongKe.AllowUserToAddRows = false;
            dgvThongKe.AllowUserToDeleteRows = false;
            altRowStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvThongKe.AlternatingRowsDefaultCellStyle = altRowStyle;
            dgvThongKe.AutoGenerateColumns = false;
            dgvThongKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThongKe.BackgroundColor = Color.White;
            dgvThongKe.BorderStyle = BorderStyle.None;
            dgvThongKe.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(30, 41, 59);
            headerStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            headerStyle.ForeColor = Color.White;
            dgvThongKe.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvThongKe.ColumnHeadersHeight = 36;
            dgvThongKe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvThongKe.Columns.AddRange(new DataGridViewColumn[] {
            colTenNhomThuoc,
            colSoLuongBan,
            colSoHoaDon,
            colTongDoanhThu});
            dgvThongKe.Dock = DockStyle.Fill;
            dgvThongKe.EnableHeadersVisualStyles = false;
            dgvThongKe.GridColor = Color.FromArgb(226, 232, 240);
            dgvThongKe.Location = new Point(0, 168);
            dgvThongKe.Name = "dgvThongKe";
            dgvThongKe.ReadOnly = true;
            dgvThongKe.RowHeadersVisible = false;
            dgvThongKe.RowTemplate.Height = 32;
            dgvThongKe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThongKe.Size = new Size(660, 512);
            dgvThongKe.TabIndex = 3;
            // 
            // colTenNhomThuoc
            // 
            colTenNhomThuoc.DataPropertyName = "TenNhomThuoc";
            colTenNhomThuoc.FillWeight = 180F;
            colTenNhomThuoc.HeaderText = "Nhóm thuốc";
            colTenNhomThuoc.Name = "colTenNhomThuoc";
            colTenNhomThuoc.ReadOnly = true;
            // 
            // colSoLuongBan
            // 
            colSoLuongBan.DataPropertyName = "SoLuongBan";
            colSoLuongBan.FillWeight = 90F;
            colSoLuongBan.HeaderText = "Tổng SL bán";
            colSoLuongBan.Name = "colSoLuongBan";
            colSoLuongBan.ReadOnly = true;
            // 
            // colSoHoaDon
            // 
            colSoHoaDon.DataPropertyName = "SoHoaDon";
            colSoHoaDon.FillWeight = 90F;
            colSoHoaDon.HeaderText = "Số hóa đơn";
            colSoHoaDon.Name = "colSoHoaDon";
            colSoHoaDon.ReadOnly = true;
            // 
            // colTongDoanhThu
            // 
            colTongDoanhThu.DataPropertyName = "TongDoanhThu";
            doanhThuStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            doanhThuStyle.Format = "N0";
            colTongDoanhThu.DefaultCellStyle = doanhThuStyle;
            colTongDoanhThu.FillWeight = 140F;
            colTongDoanhThu.HeaderText = "Doanh thu (VNĐ)";
            colTongDoanhThu.Name = "colTongDoanhThu";
            colTongDoanhThu.ReadOnly = true;
            // 
            // FrmThongKe
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1100, 680);
            Controls.Add(dgvThongKe);
            Controls.Add(pnlChart);
            Controls.Add(pnlKpi);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 9.5F);
            Name = "FrmThongKe";
            Text = "Thống kê Doanh thu theo Nhóm thuốc";
            Load += FrmThongKe_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlKpi.ResumeLayout(false);
            cardTopNhom.ResumeLayout(false);
            cardTopNhom.PerformLayout();
            cardSoLuong.ResumeLayout(false);
            cardSoLuong.PerformLayout();
            cardHoaDon.ResumeLayout(false);
            cardHoaDon.PerformLayout();
            cardDoanhThu.ResumeLayout(false);
            cardDoanhThu.PerformLayout();
            pnlChart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvThongKe).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}
