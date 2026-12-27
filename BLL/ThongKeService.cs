using Microsoft.EntityFrameworkCore;
using QuanLyTiemThuoc_MedCare.DAL;
using QuanLyTiemThuoc_MedCare.DTOs;

namespace QuanLyTiemThuoc_MedCare.BLL;

public class ThongKeService
{
    public List<DoanhThuNhomDTO> ThongKeDoanhThuTheoNhom(DateTime tuNgay, DateTime denNgay)
    {
        using var db = new PharmacyDbContext();
        var start = tuNgay.Date;
        var end = denNgay.Date.AddDays(1).AddTicks(-1);

        return db.ChiTietHoaDons
            .Include(ct => ct.HoaDon)
            .Include(ct => ct.LoThuoc)
                .ThenInclude(l => l!.Thuoc)
                    .ThenInclude(t => t!.NhomThuoc)
            .Where(ct => ct.HoaDon != null
                      && ct.HoaDon.TrangThai == "DaThanhToan"
                      && ct.HoaDon.NgayLap >= start
                      && ct.HoaDon.NgayLap <= end)
            .GroupBy(ct => ct.LoThuoc!.Thuoc!.NhomThuoc!.TenNhom)
            .Select(g => new DoanhThuNhomDTO
            {
                TenNhomThuoc = g.Key ?? "Khác",
                SoLuongBan = g.Sum(x => x.SoLuong),
                SoHoaDon = g.Select(x => x.MaHD).Distinct().Count(),
                TongDoanhThu = g.Sum(x => x.ThanhTien)
            })
            .OrderByDescending(x => x.TongDoanhThu)
            .ToList();
    }

    public decimal TinhTongDoanhThu(DateTime tuNgay, DateTime denNgay)
    {
        using var db = new PharmacyDbContext();
        var start = tuNgay.Date;
        var end = denNgay.Date.AddDays(1).AddTicks(-1);

        return db.HoaDons
            .Where(h => h.TrangThai == "DaThanhToan" && h.NgayLap >= start && h.NgayLap <= end)
            .Sum(h => (decimal?)h.TongTien) ?? 0;
    }
}