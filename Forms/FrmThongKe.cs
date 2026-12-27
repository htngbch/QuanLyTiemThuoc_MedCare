using System.Drawing.Drawing2D;
using QuanLyTiemThuoc_MedCare.BLL;
using QuanLyTiemThuoc_MedCare.DTOs;

namespace QuanLyTiemThuoc_MedCare.Forms;

public partial class FrmThongKe : Form
{
    private readonly ThongKeService _thongKeService = new();
    private List<DoanhThuNhomDTO> _duLieuThongKe = new();

    public FrmThongKe()
    {
        InitializeComponent();
    }

    private void BtnThongKe_Click(object? sender, EventArgs e) => TaiThongKe();

    private void BtnHomNay_Click(object? sender, EventArgs e) => ChonNhanhNgay(DateTime.Today, DateTime.Today);

    private void Btn7Ngay_Click(object? sender, EventArgs e) => ChonNhanhNgay(DateTime.Today.AddDays(-7), DateTime.Today);

    private void BtnThangNay_Click(object? sender, EventArgs e) => ChonNhanhNgay(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), DateTime.Today);

    private void FrmThongKe_Load(object? sender, EventArgs e)
    {
        dtpTuNgay.Value = DateTime.Today.AddDays(-7);
        dtpDenNgay.Value = DateTime.Today;
        TaiThongKe();
    }

    private void ChonNhanhNgay(DateTime tuNgay, DateTime denNgay)
    {
        dtpTuNgay.Value = tuNgay;
        dtpDenNgay.Value = denNgay;
        TaiThongKe();
    }

    private void TaiThongKe()
    {
        if (dtpDenNgay.Value.Date < dtpTuNgay.Value.Date)
        {
            MessageBox.Show("Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu.", "Cảnh báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _duLieuThongKe = _thongKeService.ThongKeDoanhThuTheoNhom(dtpTuNgay.Value, dtpDenNgay.Value);
            dgvThongKe.DataSource = _duLieuThongKe;

            decimal tongDoanhThu = _thongKeService.TinhTongDoanhThu(dtpTuNgay.Value, dtpDenNgay.Value);
            int tongSoLuong = _duLieuThongKe.Sum(x => x.SoLuongBan);
            int tongHoaDon = _duLieuThongKe.Sum(x => x.SoHoaDon);
            string nhomDanDau = _duLieuThongKe.FirstOrDefault()?.TenNhomThuoc ?? "Chưa có";

            lblTongDoanhThu.Text = $"{tongDoanhThu:N0} VNĐ";
            lblTongHoaDon.Text = $"{tongHoaDon} lượt";
            lblTongSoLuong.Text = $"{tongSoLuong:N0} sp";
            lblTopNhom.Text = nhomDanDau;

            pnlChart.Invalidate();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi tải thống kê doanh thu:\n{ex.Message}", "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PnlChart_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        if (_duLieuThongKe.Count == 0)
        {
            using var emptyFont = new Font("Segoe UI", 10F, FontStyle.Italic);
            using var emptyBrush = new SolidBrush(Color.Gray);
            g.DrawString("Chưa có dữ liệu doanh thu trong khoảng ngày này.", emptyFont, emptyBrush, 16, 65);
            return;
        }

        decimal maxVal = _duLieuThongKe.Max(x => x.TongDoanhThu);
        if (maxVal <= 0) maxVal = 1;

        Color[] palette =
        {
            Color.FromArgb(2, 132, 199),
            Color.FromArgb(22, 163, 74),
            Color.FromArgb(124, 58, 237),
            Color.FromArgb(234, 88, 12),
            Color.FromArgb(219, 39, 119),
            Color.FromArgb(13, 148, 136)
        };

        int y = 58;
        int barMaxWidth = Math.Max(100, pnlChart.Width - 40);
        using var nameFont = new Font("Segoe UI", 9F, FontStyle.Bold);
        using var valFont = new Font("Segoe UI", 8.5F);
        using var textBrush = new SolidBrush(Color.FromArgb(30, 41, 59));
        using var bgBrush = new SolidBrush(Color.FromArgb(241, 245, 249));

        for (int i = 0; i < _duLieuThongKe.Count && y + 48 < pnlChart.Height; i++)
        {
            var item = _duLieuThongKe[i];
            int barWidth = (int)Math.Round((double)(item.TongDoanhThu / maxVal) * barMaxWidth);
            if (barWidth < 6) barWidth = 6;

            g.DrawString(item.TenNhomThuoc, nameFont, textBrush, 16, y);
            string valText = $"{item.TongDoanhThu:N0} đ";
            var valSize = g.MeasureString(valText, valFont);
            g.DrawString(valText, valFont, textBrush, pnlChart.Width - valSize.Width - 18, y);

            g.FillRectangle(bgBrush, 16, y + 22, barMaxWidth, 14);
            using var barBrush = new SolidBrush(palette[i % palette.Length]);
            g.FillRectangle(barBrush, 16, y + 22, barWidth, 14);

            y += 50;
        }
    }
}
