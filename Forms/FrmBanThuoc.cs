using QuanLyTiemThuoc_MedCare.BLL;
using QuanLyTiemThuoc_MedCare.DTOs;

namespace QuanLyTiemThuoc_MedCare.Forms;

public partial class FrmBanThuoc : Form
{
    private readonly ThuocService _thuocService = new();
    private readonly HoaDonService _hoaDonService = new();
    private readonly List<ChiTietGioHangDTO> _gioHang = new();

    public FrmBanThuoc()
    {
        InitializeComponent();
    }

    private void FrmBanThuoc_Load(object? sender, EventArgs e)
    {
        TaiDanhSachThuocKhaDung();
    }

    private void TaiDanhSachThuocKhaDung()
    {
        try
        {
            var ds = _thuocService.TimKiemVaLocThuoc(null, null, false)
                .Where(x => x.TongTonKhaDung > 0)
                .ToList();

            cboChonThuoc.DataSource = ds;
            cboChonThuoc.DisplayMember = "TenThuoc";
            cboChonThuoc.ValueMember = "MaThuoc";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải danh sách thuốc khả dụng:\n{ex.Message}", "Lỗi kết nối",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnThemGio_Click(object? sender, EventArgs e)
    {
        if (cboChonThuoc.SelectedItem is not ThuocHienThiDTO thuoc)
        {
            MessageBox.Show("Hiện không có thuốc nào còn tồn kho khả dụng.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        int slMua = (int)numSoLuong.Value;
        var existing = _gioHang.FirstOrDefault(x => x.MaThuoc == thuoc.MaThuoc);
        int tongSlSauThem = (existing?.SoLuong ?? 0) + slMua;

        if (tongSlSauThem > thuoc.TongTonKhaDung)
        {
            MessageBox.Show($"Thuốc '{thuoc.TenThuoc}' chỉ còn {thuoc.TongTonKhaDung} {thuoc.DonViTinh} hạn sử dụng hợp lệ.",
                "Không đủ tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (existing != null)
        {
            existing.SoLuong = tongSlSauThem;
        }
        else
        {
            _gioHang.Add(new ChiTietGioHangDTO
            {
                MaThuoc = thuoc.MaThuoc,
                TenThuoc = thuoc.TenThuoc,
                DonViTinh = thuoc.DonViTinh,
                LaThuocKeDon = thuoc.LaThuocKeDon,
                DonGia = thuoc.GiaBan,
                SoLuong = slMua
            });
        }

        numSoLuong.Value = 1;
        CapNhatLuoiGioHang();
    }

    private void BtnXoaKhoiGio_Click(object? sender, EventArgs e)
    {
        if (dgvGioHang.CurrentRow?.DataBoundItem is not ChiTietGioHangDTO item)
        {
            MessageBox.Show("Vui lòng chọn thuốc trong đơn cần xóa.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _gioHang.RemoveAll(x => x.MaThuoc == item.MaThuoc);
        CapNhatLuoiGioHang();
    }

    private void CapNhatLuoiGioHang()
    {
        dgvGioHang.DataSource = null;
        dgvGioHang.DataSource = _gioHang.ToList();
        decimal tong = _gioHang.Sum(x => x.ThanhTien);
        lblTongTien.Text = $"Tổng thanh toán: {tong:N0} VNĐ";
    }

    private void BtnThanhToan_Click(object? sender, EventArgs e)
    {
        int maNV = AuthService.NguoiDungHienTai?.MaNV ?? 2;
        var res = _hoaDonService.LapHoaDonBanThuoc(
            maNV: maNV,
            tenKhachHang: txtKhachHang.Text,
            soDienThoai: txtSDT.Text,
            maDonBacSi: txtMaDonBS.Text,
            tenBacSi: txtTenBacSi.Text,
            gioHang: _gioHang);

        MessageBox.Show(res.ThongBao, res.ThanhCong ? "Thành công" : "Cảnh báo",
            MessageBoxButtons.OK, res.ThanhCong ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (res.ThanhCong)
        {
            _gioHang.Clear();
            txtKhachHang.Clear();
            txtSDT.Clear();
            txtMaDonBS.Clear();
            txtTenBacSi.Clear();
            numSoLuong.Value = 1;
            CapNhatLuoiGioHang();
            TaiDanhSachThuocKhaDung();
        }
    }
}
