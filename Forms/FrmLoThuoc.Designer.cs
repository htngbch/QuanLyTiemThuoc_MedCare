#nullable disable

namespace QuanLyTiemThuoc_MedCare.Forms
{
    partial class FrmLoThuoc
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.CheckBox chkChiCanhBao;
        private System.Windows.Forms.Label lblNgayCanDate;
        private System.Windows.Forms.NumericUpDown numNgayCanDate;

        private System.Windows.Forms.GroupBox grpNhap;
        private System.Windows.Forms.Label lblChonThuoc;
        private System.Windows.Forms.ComboBox cboThuoc;
        private System.Windows.Forms.Label lblSoLo;
        private System.Windows.Forms.TextBox txtSoLo;
        private System.Windows.Forms.Label lblNgaySX;
        private System.Windows.Forms.DateTimePicker dtpNgaySX;
        private System.Windows.Forms.Label lblHanSD;
        private System.Windows.Forms.DateTimePicker dtpHanSD;
        private System.Windows.Forms.Label lblGiaNhap;
        private System.Windows.Forms.NumericUpDown numGiaNhap;
        private System.Windows.Forms.Label lblSoLuongNhap;
        private System.Windows.Forms.NumericUpDown numSoLuongNhap;
        private System.Windows.Forms.Button btnNhapLo;
        private System.Windows.Forms.Button btnXuatHuy;

        private System.Windows.Forms.DataGridView dgvLo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaLo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenThuoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenNhom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHanSuDung;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoNgayConLai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuongTon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGiaNhap;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThaiHSD;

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
            pnlFilter = new Panel();
            numNgayCanDate = new NumericUpDown();
            lblNgayCanDate = new Label();
            chkChiCanhBao = new CheckBox();
            grpNhap = new GroupBox();
            btnXuatHuy = new Button();
            btnNhapLo = new Button();
            numSoLuongNhap = new NumericUpDown();
            lblSoLuongNhap = new Label();
            numGiaNhap = new NumericUpDown();
            lblGiaNhap = new Label();
            dtpHanSD = new DateTimePicker();
            lblHanSD = new Label();
            dtpNgaySX = new DateTimePicker();
            lblNgaySX = new Label();
            txtSoLo = new TextBox();
            lblSoLo = new Label();
            cboThuoc = new ComboBox();
            lblChonThuoc = new Label();
            dgvLo = new DataGridView();
            pnlFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numNgayCanDate).BeginInit();
            grpNhap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuongNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGiaNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLo).BeginInit();
            SuspendLayout();
            // 
            // pnlFilter
            // 
            pnlFilter.BackColor = Color.White;
            pnlFilter.Controls.Add(numNgayCanDate);
            pnlFilter.Controls.Add(lblNgayCanDate);
            pnlFilter.Controls.Add(chkChiCanhBao);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Location = new Point(0, 0);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Padding = new Padding(12, 12, 12, 8);
            pnlFilter.Size = new Size(1100, 54);
            pnlFilter.TabIndex = 0;
            // 
            // numNgayCanDate
            // 
            numNgayCanDate.Location = new Point(435, 17);
            numNgayCanDate.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            numNgayCanDate.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numNgayCanDate.Name = "numNgayCanDate";
            numNgayCanDate.Size = new Size(75, 26);
            numNgayCanDate.TabIndex = 2;
            numNgayCanDate.Value = new decimal(new int[] { 30, 0, 0, 0 });
            numNgayCanDate.ValueChanged += NumNgayCanDate_ValueChanged;
            // 
            // lblNgayCanDate
            // 
            lblNgayCanDate.AutoSize = true;
            lblNgayCanDate.Location = new Point(255, 18);
            lblNgayCanDate.Name = "lblNgayCanDate";
            lblNgayCanDate.Size = new Size(174, 20);
            lblNgayCanDate.TabIndex = 1;
            lblNgayCanDate.Text = "Ngưỡng cận date (ngày):";
            // 
            // chkChiCanhBao
            // 
            chkChiCanhBao.AutoSize = true;
            chkChiCanhBao.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkChiCanhBao.ForeColor = Color.FromArgb(180, 83, 9);
            chkChiCanhBao.Location = new Point(16, 16);
            chkChiCanhBao.Name = "chkChiCanhBao";
            chkChiCanhBao.Size = new Size(232, 24);
            chkChiCanhBao.TabIndex = 0;
            chkChiCanhBao.Text = "Chỉ xem lô hết hạn / cận date";
            chkChiCanhBao.UseVisualStyleBackColor = true;
            chkChiCanhBao.CheckedChanged += ChkChiCanhBao_CheckedChanged;
            // 
            // grpNhap
            // 
            grpNhap.BackColor = Color.White;
            grpNhap.Controls.Add(btnXuatHuy);
            grpNhap.Controls.Add(btnNhapLo);
            grpNhap.Controls.Add(numSoLuongNhap);
            grpNhap.Controls.Add(lblSoLuongNhap);
            grpNhap.Controls.Add(numGiaNhap);
            grpNhap.Controls.Add(lblGiaNhap);
            grpNhap.Controls.Add(dtpHanSD);
            grpNhap.Controls.Add(lblHanSD);
            grpNhap.Controls.Add(dtpNgaySX);
            grpNhap.Controls.Add(lblNgaySX);
            grpNhap.Controls.Add(txtSoLo);
            grpNhap.Controls.Add(lblSoLo);
            grpNhap.Controls.Add(cboThuoc);
            grpNhap.Controls.Add(lblChonThuoc);
            grpNhap.Dock = DockStyle.Top;
            grpNhap.Location = new Point(0, 54);
            grpNhap.Name = "grpNhap";
            grpNhap.Padding = new Padding(12);
            grpNhap.Size = new Size(1100, 148);
            grpNhap.TabIndex = 1;
            grpNhap.TabStop = false;
            grpNhap.Text = "Nhập lô thuốc mới và thao tác lô";
            // 
            // btnXuatHuy
            // 
            btnXuatHuy.BackColor = Color.FromArgb(220, 38, 38);
            btnXuatHuy.Cursor = Cursors.Hand;
            btnXuatHuy.FlatStyle = FlatStyle.Flat;
            btnXuatHuy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXuatHuy.ForeColor = Color.White;
            btnXuatHuy.Location = new Point(260, 104);
            btnXuatHuy.Name = "btnXuatHuy";
            btnXuatHuy.Size = new Size(175, 32);
            btnXuatHuy.TabIndex = 13;
            btnXuatHuy.Text = "Xuất hủy lô đã hết hạn";
            btnXuatHuy.UseVisualStyleBackColor = false;
            btnXuatHuy.Click += BtnXuatHuy_Click;
            // 
            // btnNhapLo
            // 
            btnNhapLo.BackColor = Color.FromArgb(22, 163, 74);
            btnNhapLo.Cursor = Cursors.Hand;
            btnNhapLo.FlatStyle = FlatStyle.Flat;
            btnNhapLo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNhapLo.ForeColor = Color.White;
            btnNhapLo.Location = new Point(115, 104);
            btnNhapLo.Name = "btnNhapLo";
            btnNhapLo.Size = new Size(130, 32);
            btnNhapLo.TabIndex = 12;
            btnNhapLo.Text = "Nhập lô mới";
            btnNhapLo.UseVisualStyleBackColor = false;
            btnNhapLo.Click += BtnNhapLo_Click;
            // 
            // numSoLuongNhap
            // 
            numSoLuongNhap.Location = new Point(375, 66);
            numSoLuongNhap.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numSoLuongNhap.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoLuongNhap.Name = "numSoLuongNhap";
            numSoLuongNhap.Size = new Size(110, 26);
            numSoLuongNhap.TabIndex = 11;
            numSoLuongNhap.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // lblSoLuongNhap
            // 
            lblSoLuongNhap.AutoSize = true;
            lblSoLuongNhap.Location = new Point(285, 68);
            lblSoLuongNhap.Name = "lblSoLuongNhap";
            lblSoLuongNhap.Size = new Size(84, 20);
            lblSoLuongNhap.TabIndex = 10;
            lblSoLuongNhap.Text = "SL nhập (*):";
            // 
            // numGiaNhap
            // 
            numGiaNhap.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            numGiaNhap.Location = new Point(93, 66);
            numGiaNhap.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numGiaNhap.Name = "numGiaNhap";
            numGiaNhap.Size = new Size(155, 26);
            numGiaNhap.TabIndex = 9;
            numGiaNhap.ThousandsSeparator = true;
            numGiaNhap.Value = new decimal(new int[] { 20000, 0, 0, 0 });
            // 
            // lblGiaNhap
            // 
            lblGiaNhap.AutoSize = true;
            lblGiaNhap.Location = new Point(16, 68);
            lblGiaNhap.Name = "lblGiaNhap";
            lblGiaNhap.Size = new Size(71, 20);
            lblGiaNhap.TabIndex = 8;
            lblGiaNhap.Text = "Giá nhập:";
            // 
            // dtpHanSD
            // 
            dtpHanSD.Format = DateTimePickerFormat.Short;
            dtpHanSD.Location = new Point(910, 28);
            dtpHanSD.Name = "dtpHanSD";
            dtpHanSD.Size = new Size(125, 26);
            dtpHanSD.TabIndex = 7;
            // 
            // lblHanSD
            // 
            lblHanSD.AutoSize = true;
            lblHanSD.Location = new Point(822, 30);
            lblHanSD.Name = "lblHanSD";
            lblHanSD.Size = new Size(82, 20);
            lblHanSD.TabIndex = 6;
            lblHanSD.Text = "Hạn SD (*):";
            // 
            // dtpNgaySX
            // 
            dtpNgaySX.Format = DateTimePickerFormat.Short;
            dtpNgaySX.Location = new Point(689, 27);
            dtpNgaySX.Name = "dtpNgaySX";
            dtpNgaySX.Size = new Size(125, 26);
            dtpNgaySX.TabIndex = 5;
            // 
            // lblNgaySX
            // 
            lblNgaySX.AutoSize = true;
            lblNgaySX.Location = new Point(615, 30);
            lblNgaySX.Name = "lblNgaySX";
            lblNgaySX.Size = new Size(68, 20);
            lblNgaySX.TabIndex = 4;
            lblNgaySX.Text = "Ngày SX:";
            // 
            // txtSoLo
            // 
            txtSoLo.Location = new Point(447, 28);
            txtSoLo.Name = "txtSoLo";
            txtSoLo.PlaceholderText = "VD: LOT-1411";
            txtSoLo.Size = new Size(150, 26);
            txtSoLo.TabIndex = 3;
            // 
            // lblSoLo
            // 
            lblSoLo.AutoSize = true;
            lblSoLo.Location = new Point(375, 30);
            lblSoLo.Name = "lblSoLo";
            lblSoLo.Size = new Size(66, 20);
            lblSoLo.TabIndex = 2;
            lblSoLo.Text = "Số lô (*):";
            // 
            // cboThuoc
            // 
            cboThuoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboThuoc.FormattingEnabled = true;
            cboThuoc.Location = new Point(129, 27);
            cboThuoc.Name = "cboThuoc";
            cboThuoc.Size = new Size(240, 27);
            cboThuoc.TabIndex = 1;
            // 
            // lblChonThuoc
            // 
            lblChonThuoc.AutoSize = true;
            lblChonThuoc.Location = new Point(16, 30);
            lblChonThuoc.Name = "lblChonThuoc";
            lblChonThuoc.Size = new Size(107, 20);
            lblChonThuoc.TabIndex = 0;
            lblChonThuoc.Text = "Chọn thuốc (*):";
            // 
            // dgvLo
            // 
            dgvLo.AllowUserToAddRows = false;
            dgvLo.AllowUserToDeleteRows = false;
            dgvLo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLo.BackgroundColor = Color.White;
            dgvLo.BorderStyle = BorderStyle.None;
            dgvLo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLo.Dock = DockStyle.Fill;
            dgvLo.Location = new Point(0, 202);
            dgvLo.MultiSelect = false;
            dgvLo.Name = "dgvLo";
            dgvLo.ReadOnly = true;
            dgvLo.RowHeadersVisible = false;
            dgvLo.RowHeadersWidth = 46;
            dgvLo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLo.Size = new Size(1100, 478);
            dgvLo.TabIndex = 2;
            dgvLo.CellFormatting += DgvLo_CellFormatting;
            // 
            // FrmLoThuoc
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1100, 680);
            Controls.Add(dgvLo);
            Controls.Add(grpNhap);
            Controls.Add(pnlFilter);
            Font = new Font("Segoe UI", 9.5F);
            Name = "FrmLoThuoc";
            Text = "Quản lý Lô thuốc & Hạn sử dụng";
            Load += FrmLoThuoc_Load;
            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numNgayCanDate).EndInit();
            grpNhap.ResumeLayout(false);
            grpNhap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuongNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGiaNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLo).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}
