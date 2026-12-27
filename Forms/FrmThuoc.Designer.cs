#nullable disable

namespace QuanLyTiemThuoc_MedCare.Forms
{
    partial class FrmThuoc
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblLocNhom;
        private System.Windows.Forms.ComboBox cboLocNhom;
        private System.Windows.Forms.CheckBox chkLocKeDon;
        private System.Windows.Forms.Label lblSapXep;
        private System.Windows.Forms.ComboBox cboSapXep;

        private System.Windows.Forms.GroupBox pnlInput;
        private System.Windows.Forms.Label lblTenThuoc;
        private System.Windows.Forms.TextBox txtTenThuoc;
        private System.Windows.Forms.Label lblHoatChat;
        private System.Windows.Forms.TextBox txtHoatChat;
        private System.Windows.Forms.Label lblDonViTinh;
        private System.Windows.Forms.ComboBox cboDonViTinh;
        private System.Windows.Forms.Label lblNhomThuoc;
        private System.Windows.Forms.ComboBox cboNhomThuoc;
        private System.Windows.Forms.Label lblGiaBan;
        private System.Windows.Forms.NumericUpDown numGiaBan;
        private System.Windows.Forms.CheckBox chkLaThuocKeDon;

        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;

        private System.Windows.Forms.DataGridView dgvThuoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaThuoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenThuoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoatChat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenNhom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonViTinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGiaBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoaiThuoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTongTon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHanSuDung;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlFilter = new Panel();
            cboSapXep = new ComboBox();
            lblSapXep = new Label();
            chkLocKeDon = new CheckBox();
            cboLocNhom = new ComboBox();
            lblLocNhom = new Label();
            txtTimKiem = new TextBox();
            lblTimKiem = new Label();
            pnlInput = new GroupBox();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            chkLaThuocKeDon = new CheckBox();
            numGiaBan = new NumericUpDown();
            lblGiaBan = new Label();
            cboNhomThuoc = new ComboBox();
            lblNhomThuoc = new Label();
            cboDonViTinh = new ComboBox();
            lblDonViTinh = new Label();
            txtHoatChat = new TextBox();
            lblHoatChat = new Label();
            txtTenThuoc = new TextBox();
            lblTenThuoc = new Label();
            dgvThuoc = new DataGridView();
            pnlFilter.SuspendLayout();
            pnlInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numGiaBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvThuoc).BeginInit();
            SuspendLayout();
            // 
            // pnlFilter
            // 
            pnlFilter.BackColor = Color.White;
            pnlFilter.Controls.Add(cboSapXep);
            pnlFilter.Controls.Add(lblSapXep);
            pnlFilter.Controls.Add(chkLocKeDon);
            pnlFilter.Controls.Add(cboLocNhom);
            pnlFilter.Controls.Add(lblLocNhom);
            pnlFilter.Controls.Add(txtTimKiem);
            pnlFilter.Controls.Add(lblTimKiem);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Location = new Point(0, 0);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Padding = new Padding(12, 12, 12, 10);
            pnlFilter.Size = new Size(1100, 58);
            pnlFilter.TabIndex = 0;
            // 
            // cboSapXep
            // 
            cboSapXep.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSapXep.FormattingEnabled = true;
            cboSapXep.Location = new Point(770, 16);
            cboSapXep.Name = "cboSapXep";
            cboSapXep.Size = new Size(185, 27);
            cboSapXep.TabIndex = 6;
            cboSapXep.SelectedIndexChanged += CboSapXep_SelectedIndexChanged;
            // 
            // lblSapXep
            // 
            lblSapXep.AutoSize = true;
            lblSapXep.Location = new Point(705, 19);
            lblSapXep.Name = "lblSapXep";
            lblSapXep.Size = new Size(65, 20);
            lblSapXep.TabIndex = 5;
            lblSapXep.Text = "Sắp xếp:";
            // 
            // chkLocKeDon
            // 
            chkLocKeDon.AutoSize = true;
            chkLocKeDon.Location = new Point(534, 18);
            chkLocKeDon.Name = "chkLocKeDon";
            chkLocKeDon.Size = new Size(169, 24);
            chkLocKeDon.TabIndex = 4;
            chkLocKeDon.Text = "Chỉ thuốc kê đơn (Rx)";
            chkLocKeDon.UseVisualStyleBackColor = true;
            chkLocKeDon.CheckedChanged += ChkLocKeDon_CheckedChanged;
            // 
            // cboLocNhom
            // 
            cboLocNhom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocNhom.FormattingEnabled = true;
            cboLocNhom.Location = new Point(349, 16);
            cboLocNhom.Name = "cboLocNhom";
            cboLocNhom.Size = new Size(175, 27);
            cboLocNhom.TabIndex = 3;
            cboLocNhom.SelectedIndexChanged += CboLocNhom_SelectedIndexChanged;
            // 
            // lblLocNhom
            // 
            lblLocNhom.AutoSize = true;
            lblLocNhom.Location = new Point(296, 19);
            lblLocNhom.Name = "lblLocNhom";
            lblLocNhom.Size = new Size(53, 20);
            lblLocNhom.TabIndex = 2;
            lblLocNhom.Text = "Nhóm:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(87, 16);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Tên thuốc hoặc hoạt chất...";
            txtTimKiem.Size = new Size(200, 26);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.TextChanged += TxtTimKiem_TextChanged;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(14, 19);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(73, 20);
            lblTimKiem.TabIndex = 0;
            lblTimKiem.Text = "Tìm kiếm:";
            // 
            // pnlInput
            // 
            pnlInput.BackColor = Color.White;
            pnlInput.Controls.Add(btnLamMoi);
            pnlInput.Controls.Add(btnXoa);
            pnlInput.Controls.Add(btnSua);
            pnlInput.Controls.Add(btnThem);
            pnlInput.Controls.Add(chkLaThuocKeDon);
            pnlInput.Controls.Add(numGiaBan);
            pnlInput.Controls.Add(lblGiaBan);
            pnlInput.Controls.Add(cboNhomThuoc);
            pnlInput.Controls.Add(lblNhomThuoc);
            pnlInput.Controls.Add(cboDonViTinh);
            pnlInput.Controls.Add(lblDonViTinh);
            pnlInput.Controls.Add(txtHoatChat);
            pnlInput.Controls.Add(lblHoatChat);
            pnlInput.Controls.Add(txtTenThuoc);
            pnlInput.Controls.Add(lblTenThuoc);
            pnlInput.Dock = DockStyle.Top;
            pnlInput.Location = new Point(0, 58);
            pnlInput.Name = "pnlInput";
            pnlInput.Padding = new Padding(12);
            pnlInput.Size = new Size(1100, 148);
            pnlInput.TabIndex = 1;
            pnlInput.TabStop = false;
            pnlInput.Text = "Thông tin chi tiết thuốc";
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(100, 116, 139);
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(530, 104);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(125, 32);
            btnLamMoi.TabIndex = 14;
            btnLamMoi.Text = "Làm mới form";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += BtnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(220, 38, 38);
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(365, 104);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(155, 32);
            btnXoa.TabIndex = 13;
            btnXoa.Text = "Ngừng kinh doanh";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += BtnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(2, 132, 199);
            btnSua.Cursor = Cursors.Hand;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(240, 104);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(115, 32);
            btnSua.TabIndex = 12;
            btnSua.Text = "Cập nhật";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += BtnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(22, 163, 74);
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(115, 104);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(115, 32);
            btnThem.TabIndex = 11;
            btnThem.Text = "Thêm thuốc";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += BtnThem_Click;
            // 
            // chkLaThuocKeDon
            // 
            chkLaThuocKeDon.AutoSize = true;
            chkLaThuocKeDon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkLaThuocKeDon.ForeColor = Color.Firebrick;
            chkLaThuocKeDon.Location = new Point(645, 67);
            chkLaThuocKeDon.Name = "chkLaThuocKeDon";
            chkLaThuocKeDon.Size = new Size(199, 24);
            chkLaThuocKeDon.TabIndex = 10;
            chkLaThuocKeDon.Text = "Thuốc kê đơn bác sĩ (Rx)";
            chkLaThuocKeDon.UseVisualStyleBackColor = true;
            // 
            // numGiaBan
            // 
            numGiaBan.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            numGiaBan.Location = new Point(475, 65);
            numGiaBan.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numGiaBan.Name = "numGiaBan";
            numGiaBan.Size = new Size(160, 26);
            numGiaBan.TabIndex = 9;
            numGiaBan.ThousandsSeparator = true;
            numGiaBan.Value = new decimal(new int[] { 10000, 0, 0, 0 });
            // 
            // lblGiaBan
            // 
            lblGiaBan.AutoSize = true;
            lblGiaBan.Location = new Point(365, 68);
            lblGiaBan.Name = "lblGiaBan";
            lblGiaBan.Size = new Size(108, 20);
            lblGiaBan.TabIndex = 8;
            lblGiaBan.Text = "Giá bán (VNĐ):";
            // 
            // cboNhomThuoc
            // 
            cboNhomThuoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhomThuoc.FormattingEnabled = true;
            cboNhomThuoc.Location = new Point(115, 65);
            cboNhomThuoc.Name = "cboNhomThuoc";
            cboNhomThuoc.Size = new Size(230, 27);
            cboNhomThuoc.TabIndex = 7;
            // 
            // lblNhomThuoc
            // 
            lblNhomThuoc.AutoSize = true;
            lblNhomThuoc.Location = new Point(16, 68);
            lblNhomThuoc.Name = "lblNhomThuoc";
            lblNhomThuoc.Size = new Size(94, 20);
            lblNhomThuoc.TabIndex = 6;
            lblNhomThuoc.Text = "Nhóm thuốc:";
            // 
            // cboDonViTinh
            // 
            cboDonViTinh.FormattingEnabled = true;
            cboDonViTinh.Location = new Point(804, 27);
            cboDonViTinh.Name = "cboDonViTinh";
            cboDonViTinh.Size = new Size(130, 27);
            cboDonViTinh.TabIndex = 5;
            // 
            // lblDonViTinh
            // 
            lblDonViTinh.AutoSize = true;
            lblDonViTinh.Location = new Point(718, 30);
            lblDonViTinh.Name = "lblDonViTinh";
            lblDonViTinh.Size = new Size(84, 20);
            lblDonViTinh.TabIndex = 4;
            lblDonViTinh.Text = "Đơn vị tính:";
            // 
            // txtHoatChat
            // 
            txtHoatChat.Location = new Point(464, 27);
            txtHoatChat.Name = "txtHoatChat";
            txtHoatChat.Size = new Size(240, 26);
            txtHoatChat.TabIndex = 3;
            // 
            // lblHoatChat
            // 
            lblHoatChat.AutoSize = true;
            lblHoatChat.Location = new Point(365, 30);
            lblHoatChat.Name = "lblHoatChat";
            lblHoatChat.Size = new Size(97, 20);
            lblHoatChat.TabIndex = 2;
            lblHoatChat.Text = "Hoạt chất (*):";
            // 
            // txtTenThuoc
            // 
            txtTenThuoc.Location = new Point(115, 27);
            txtTenThuoc.Name = "txtTenThuoc";
            txtTenThuoc.Size = new Size(230, 26);
            txtTenThuoc.TabIndex = 1;
            // 
            // lblTenThuoc
            // 
            lblTenThuoc.AutoSize = true;
            lblTenThuoc.Location = new Point(16, 30);
            lblTenThuoc.Name = "lblTenThuoc";
            lblTenThuoc.Size = new Size(96, 20);
            lblTenThuoc.TabIndex = 0;
            lblTenThuoc.Text = "Tên thuốc (*):";
            // 
            // dgvThuoc
            // 
            dgvThuoc.AllowUserToAddRows = false;
            dgvThuoc.AllowUserToDeleteRows = false;
            dgvThuoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThuoc.BackgroundColor = Color.White;
            dgvThuoc.BorderStyle = BorderStyle.None;
            dgvThuoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvThuoc.Dock = DockStyle.Fill;
            dgvThuoc.Location = new Point(0, 206);
            dgvThuoc.MultiSelect = false;
            dgvThuoc.Name = "dgvThuoc";
            dgvThuoc.ReadOnly = true;
            dgvThuoc.RowHeadersVisible = false;
            dgvThuoc.RowHeadersWidth = 46;
            dgvThuoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThuoc.Size = new Size(1100, 474);
            dgvThuoc.TabIndex = 2;
            dgvThuoc.CellClick += DgvThuoc_CellClick;
            // 
            // FrmThuoc
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1100, 680);
            Controls.Add(dgvThuoc);
            Controls.Add(pnlInput);
            Controls.Add(pnlFilter);
            Font = new Font("Segoe UI", 9.5F);
            Name = "FrmThuoc";
            Text = "Quản lý Danh mục Thuốc";
            Load += FrmThuoc_Load;
            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            pnlInput.ResumeLayout(false);
            pnlInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numGiaBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvThuoc).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}
