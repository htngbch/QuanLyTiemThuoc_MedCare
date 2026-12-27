using QuanLyTiemThuoc_MedCare.BLL;
using QuanLyTiemThuoc_MedCare.DTOs;
using QuanLyTiemThuoc_MedCare.Entities;

namespace QuanLyTiemThuoc_MedCare.Forms;

public partial class FrmThuoc : Form
{
    private readonly ThuocService _thuocService = new();
    private int _selectedMaThuoc = 0;
    private bool _isLoading = false;

    public FrmThuoc()
    {
        InitializeComponent();
    }

    private void TxtTimKiem_TextChanged(object? sender, EventArgs e) => TaiDanhSachThuoc();

    private void CboLocNhom_SelectedIndexChanged(object? sender, EventArgs e) => TaiDanhSachThuoc();

    private void ChkLocKeDon_CheckedChanged(object? sender, EventArgs e) => TaiDanhSachThuoc();

    private void CboSapXep_SelectedIndexChanged(object? sender, EventArgs e) => TaiDanhSachThuoc();

    private void BtnLamMoi_Click(object? sender, EventArgs e) => LamMoiForm();

    private void FrmThuoc_Load(object? sender, EventArgs e)
    {
        _isLoading = true;
        try
        {
            cboDonViTinh.Items.Clear();
            cboDonViTinh.Items.AddRange(new object[] { "Hộp", "Vỉ", "Viên", "Lọ", "Gói", "Tuýp" });
            cboDonViTinh.SelectedIndex = 0;

            cboSapXep.Items.Clear();
            cboSapXep.Items.AddRange(new object[]
            {
                new KeyValuePair<string, string>("TenAsc", "Tên thuốc (A -> Z)"),
                new KeyValuePair<string, string>("GiaAsc", "Giá bán tăng dần"),
                new KeyValuePair<string, string>("GiaDesc", "Giá bán giảm dần"),
                new KeyValuePair<string, string>("TonDesc", "Tồn kho giảm dần")
            });
            cboSapXep.DisplayMember = "Value";
            cboSapXep.ValueMember = "Key";
            cboSapXep.SelectedIndex = 0;

            var dsNhom = _thuocService.LayDanhSachNhomThuoc();

            cboNhomThuoc.DataSource = new List<NhomThuoc>(dsNhom);
            cboNhomThuoc.DisplayMember = "TenNhom";
            cboNhomThuoc.ValueMember = "MaNhom";

            var dsLoc = new List<NhomThuoc> { new() { MaNhom = 0, TenNhom = "-- Tất cả nhóm --" } };
            dsLoc.AddRange(dsNhom);
            cboLocNhom.DataSource = dsLoc;
            cboLocNhom.DisplayMember = "TenNhom";
            cboLocNhom.ValueMember = "MaNhom";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể kết nối CSDL SQL Server:\n{ex.Message}", "Lỗi kết nối",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            _isLoading = false;
            return;
        }

        _isLoading = false;
        TaiDanhSachThuoc();
    }

    private void TaiDanhSachThuoc()
    {
        if (_isLoading) return;
        if (cboLocNhom.SelectedValue is not int maNhom) return;
        string sortKey = cboSapXep.SelectedItem is KeyValuePair<string, string> kv ? kv.Key : "TenAsc";

        try
        {
            var data = _thuocService.TimKiemVaLocThuoc(txtTimKiem.Text, maNhom, chkLocKeDon.Checked, sortKey);
            dgvThuoc.DataSource = data;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi tải danh sách thuốc:\n{ex.Message}", "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DgvThuoc_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvThuoc.Rows[e.RowIndex].DataBoundItem is not ThuocHienThiDTO item) return;

        _selectedMaThuoc = item.MaThuoc;
        txtTenThuoc.Text = item.TenThuoc;
        txtHoatChat.Text = item.HoatChat;
        cboDonViTinh.Text = item.DonViTinh;
        numGiaBan.Value = Math.Clamp(item.GiaBan, numGiaBan.Minimum, numGiaBan.Maximum);
        chkLaThuocKeDon.Checked = item.LaThuocKeDon;

        for (int i = 0; i < cboNhomThuoc.Items.Count; i++)
        {
            if (cboNhomThuoc.Items[i] is NhomThuoc nhom && nhom.TenNhom == item.TenNhom)
            {
                cboNhomThuoc.SelectedIndex = i;
                break;
            }
        }
    }

    private void DgvThuoc_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvThuoc.Rows[e.RowIndex].DataBoundItem is not ThuocHienThiDTO item) return;

        if (item.TongTonKhaDung == 0)
        {
            dgvThuoc.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
        }
        else if (item.HanSuDungGanNhat.HasValue && (item.HanSuDungGanNhat.Value - DateTime.Today).Days <= 30)
        {
            dgvThuoc.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(254, 249, 195);
        }
        else
        {
            dgvThuoc.Rows[e.RowIndex].DefaultCellStyle.BackColor = dgvThuoc.DefaultCellStyle.BackColor;
        }
    }

    private void BtnThem_Click(object? sender, EventArgs e)
    {
        var thuoc = new Thuoc
        {
            TenThuoc = txtTenThuoc.Text,
            HoatChat = txtHoatChat.Text,
            DonViTinh = cboDonViTinh.Text,
            MaNhom = cboNhomThuoc.SelectedValue is int id ? id : 0,
            GiaBan = numGiaBan.Value,
            LaThuocKeDon = chkLaThuocKeDon.Checked
        };

        var res = _thuocService.ThemThuoc(thuoc);
        MessageBox.Show(res.ThongBao, res.ThanhCong ? "Thành công" : "Cảnh báo",
            MessageBoxButtons.OK, res.ThanhCong ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (res.ThanhCong)
        {
            LamMoiForm();
            TaiDanhSachThuoc();
        }
    }

    private void BtnSua_Click(object? sender, EventArgs e)
    {
        if (_selectedMaThuoc <= 0)
        {
            MessageBox.Show("Vui lòng chọn một thuốc trên bảng để cập nhật.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var thuoc = new Thuoc
        {
            MaThuoc = _selectedMaThuoc,
            TenThuoc = txtTenThuoc.Text,
            HoatChat = txtHoatChat.Text,
            DonViTinh = cboDonViTinh.Text,
            MaNhom = cboNhomThuoc.SelectedValue is int id ? id : 0,
            GiaBan = numGiaBan.Value,
            LaThuocKeDon = chkLaThuocKeDon.Checked
        };

        var res = _thuocService.CapNhatThuoc(thuoc);
        MessageBox.Show(res.ThongBao, res.ThanhCong ? "Thành công" : "Cảnh báo",
            MessageBoxButtons.OK, res.ThanhCong ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (res.ThanhCong)
        {
            LamMoiForm();
            TaiDanhSachThuoc();
        }
    }

    private void BtnXoa_Click(object? sender, EventArgs e)
    {
        if (_selectedMaThuoc <= 0)
        {
            MessageBox.Show("Vui lòng chọn thuốc cần ngừng kinh doanh.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show($"Xác nhận ngừng kinh doanh thuốc '{txtTenThuoc.Text}'?",
            "Xác nhận thao tác", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        var res = _thuocService.NgungKinhDoanhThuoc(_selectedMaThuoc);
        MessageBox.Show(res.ThongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

        if (res.ThanhCong)
        {
            LamMoiForm();
            TaiDanhSachThuoc();
        }
    }

    private void LamMoiForm()
    {
        _selectedMaThuoc = 0;
        txtTenThuoc.Clear();
        txtHoatChat.Clear();
        if (cboDonViTinh.Items.Count > 0) cboDonViTinh.SelectedIndex = 0;
        if (cboNhomThuoc.Items.Count > 0) cboNhomThuoc.SelectedIndex = 0;
        numGiaBan.Value = 10000;
        chkLaThuocKeDon.Checked = false;
        dgvThuoc.ClearSelection();
        txtTenThuoc.Focus();
    }
}