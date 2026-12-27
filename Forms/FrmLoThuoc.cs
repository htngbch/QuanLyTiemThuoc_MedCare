using QuanLyTiemThuoc_MedCare.BLL;
using QuanLyTiemThuoc_MedCare.DTOs;
using QuanLyTiemThuoc_MedCare.Entities;

namespace QuanLyTiemThuoc_MedCare.Forms;

public partial class FrmLoThuoc : Form
{
    private readonly LoThuocService _loService = new();
    private readonly ThuocService _thuocService = new();
    private bool _isLoading = false;

    public FrmLoThuoc()
    {
        InitializeComponent();
    }

    private void ChkChiCanhBao_CheckedChanged(object? sender, EventArgs e) => TaiDanhSachLo();

    private void NumNgayCanDate_ValueChanged(object? sender, EventArgs e) => TaiDanhSachLo();

    private void FrmLoThuoc_Load(object? sender, EventArgs e)
    {
        _isLoading = true;
        try
        {
            dtpNgaySX.Value = DateTime.Today.AddMonths(-2);
            dtpHanSD.Value = DateTime.Today.AddMonths(12);

            var dsThuoc = _thuocService.TimKiemVaLocThuoc(null, null, false);
            cboThuoc.DataSource = dsThuoc;
            cboThuoc.DisplayMember = "TenThuoc";
            cboThuoc.ValueMember = "MaThuoc";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải dữ liệu lô thuốc:\n{ex.Message}", "Lỗi kết nối",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            _isLoading = false;
            return;
        }

        _isLoading = false;
        TaiDanhSachLo();
    }

    private void TaiDanhSachLo()
    {
        if (_isLoading) return;
        try
        {
            int nguong = (int)numNgayCanDate.Value;
            dgvLo.DataSource = _loService.LayDanhSachLoVaCanhBao(nguong, chkChiCanhBao.Checked);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi tải danh sách lô thuốc:\n{ex.Message}", "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DgvLo_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvLo.Rows[e.RowIndex].DataBoundItem is not LoThuocCanhBaoDTO item) return;

        if (item.SoNgayConLai <= 0)
            dgvLo.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
        else if (item.SoNgayConLai <= (int)numNgayCanDate.Value)
            dgvLo.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(254, 249, 195);
        else
            dgvLo.Rows[e.RowIndex].DefaultCellStyle.BackColor = dgvLo.DefaultCellStyle.BackColor;
    }

    private void BtnNhapLo_Click(object? sender, EventArgs e)
    {
        var lo = new LoThuoc
        {
            MaThuoc = cboThuoc.SelectedValue is int id ? id : 0,
            SoLo = txtSoLo.Text,
            NgaySanXuat = dtpNgaySX.Value,
            HanSuDung = dtpHanSD.Value,
            GiaNhap = numGiaNhap.Value,
            SoLuongNhap = (int)numSoLuongNhap.Value
        };

        var res = _loService.NhapLoMoi(lo);
        MessageBox.Show(res.ThongBao, res.ThanhCong ? "Thành công" : "Cảnh báo",
            MessageBoxButtons.OK, res.ThanhCong ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (res.ThanhCong)
        {
            txtSoLo.Clear();
            TaiDanhSachLo();
        }
    }

    private void BtnXuatHuy_Click(object? sender, EventArgs e)
    {
        if (dgvLo.CurrentRow?.DataBoundItem is not LoThuocCanhBaoDTO item)
        {
            MessageBox.Show("Vui lòng chọn lô thuốc cần xuất hủy.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            $"Xác nhận xuất hủy lô '{item.SoLo}' của thuốc '{item.TenThuoc}' (Tồn: {item.SoLuongTon})?",
            "Xác nhận xuất hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes) return;

        var res = _loService.XuatHuyLoHetHan(item.MaLo);
        MessageBox.Show(res.ThongBao, res.ThanhCong ? "Thành công" : "Cảnh báo",
            MessageBoxButtons.OK, res.ThanhCong ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (res.ThanhCong) TaiDanhSachLo();
    }
}
