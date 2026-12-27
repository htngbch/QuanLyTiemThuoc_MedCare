using Microsoft.EntityFrameworkCore;
using QuanLyTiemThuoc_MedCare.DAL;
using QuanLyTiemThuoc_MedCare.DTOs;
using QuanLyTiemThuoc_MedCare.Entities;

namespace QuanLyTiemThuoc_MedCare.BLL;

public class HoaDonService
{
    public (bool ThanhCong, string ThongBao, int MaHoaDon) LapHoaDonBanThuoc(
        int maNV,
        string? tenKhachHang,
        string? soDienThoai,
        string? maDonBacSi,
        string? tenBacSi,
        List<ChiTietGioHangDTO> gioHang)
    {
        if (gioHang == null || gioHang.Count == 0)
            return (false, "Giỏ hàng đang trống, vui lòng chọn ít nhất 1 loại thuốc.", 0);

        // Ràng buộc thuốc kê đơn (Rx)
        bool coThuocKeDon = gioHang.Any(item => item.LaThuocKeDon);
        if (coThuocKeDon)
        {
            if (string.IsNullOrWhiteSpace(tenKhachHang) || string.IsNullOrWhiteSpace(soDienThoai))
            {
                return (false, "Đơn hàng có thuốc kê đơn (Rx): bắt buộc nhập Tên khách hàng và Số điện thoại.", 0);
            }

            if (string.IsNullOrWhiteSpace(maDonBacSi) || string.IsNullOrWhiteSpace(tenBacSi))
            {
                return (false, "Đơn hàng có thuốc kê đơn (Rx): bắt buộc nhập Mã đơn bác sĩ và Tên bác sĩ.", 0);
            }
        }

        if (gioHang.Any(item => item.SoLuong <= 0))
            return (false, "Số lượng mua của mỗi thuốc phải lớn hơn 0.", 0);

        using var db = new PharmacyDbContext();
        using var transaction = db.Database.BeginTransaction();

        try
        {
            var today = DateTime.Today;
            var chiTietEntities = new List<ChiTietHoaDon>();
            decimal tongTien = 0;

            foreach (var item in gioHang)
            {
                // Lấy các lô còn hạn, còn tồn, sắp xếp theo HSD tăng dần (FEFO)
                var cacLoKhaDung = db.LoThuocs
                    .Where(l => l.MaThuoc == item.MaThuoc && l.HanSuDung > today && l.SoLuongTon > 0)
                    .OrderBy(l => l.HanSuDung)
                    .ThenBy(l => l.MaLo)
                    .ToList();

                int tongTon = cacLoKhaDung.Sum(l => l.SoLuongTon);
                if (tongTon < item.SoLuong)
                {
                    transaction.Rollback();
                    return (false,
                        $"Thuốc '{item.TenThuoc}' không đủ tồn kho còn hạn (Còn: {tongTon}, Cần: {item.SoLuong}).",
                        0);
                }

                int canXuat = item.SoLuong;
                foreach (var lo in cacLoKhaDung)
                {
                    if (canXuat <= 0) break;

                    int soLuongXuatLo = Math.Min(lo.SoLuongTon, canXuat);
                    lo.SoLuongTon -= soLuongXuatLo;
                    canXuat -= soLuongXuatLo;

                    decimal thanhTienDong = soLuongXuatLo * item.DonGia;
                    tongTien += thanhTienDong;

                    chiTietEntities.Add(new ChiTietHoaDon
                    {
                        MaLo = lo.MaLo,
                        SoLuong = soLuongXuatLo,
                        DonGia = item.DonGia,
                        ThanhTien = thanhTienDong
                    });
                }
            }

            var hoaDon = new HoaDon
            {
                MaNV = maNV,
                NgayLap = DateTime.Now,
                TenKhachHang = string.IsNullOrWhiteSpace(tenKhachHang) ? "Khách lẻ" : tenKhachHang.Trim(),
                SoDienThoai = string.IsNullOrWhiteSpace(soDienThoai) ? null : soDienThoai.Trim(),
                MaDonBacSi = coThuocKeDon ? maDonBacSi!.Trim() : null,
                TenBacSi = coThuocKeDon ? tenBacSi!.Trim() : null,
                TongTien = tongTien,
                TrangThai = "DaThanhToan",
                ChiTietHoaDons = chiTietEntities
            };

            db.HoaDons.Add(hoaDon);
            db.SaveChanges();
            transaction.Commit();

            return (true, $"Lập hóa đơn #{hoaDon.MaHD} thành công. Tổng tiền: {tongTien:N0} VNĐ.", hoaDon.MaHD);
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            return (false, $"Giao dịch thất bại, đã hoàn tác tồn kho. Chi tiết: {ex.Message}", 0);
        }
    }
}