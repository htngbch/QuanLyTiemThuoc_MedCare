using Microsoft.EntityFrameworkCore;
using QuanLyTiemThuoc_MedCare.DAL;
using QuanLyTiemThuoc_MedCare.DTOs;
using QuanLyTiemThuoc_MedCare.Entities;

namespace QuanLyTiemThuoc_MedCare.BLL;

public class LoThuocService
{
    public List<LoThuocCanhBaoDTO> LayDanhSachLoVaCanhBao(int soNgayCanDate = 30, bool chiCanhBao = false)
    {
        using var db = new PharmacyDbContext();
        var today = DateTime.Today;

        var rawList = db.LoThuocs
            .Include(l => l.Thuoc)
                .ThenInclude(t => t!.NhomThuoc)
            .Where(l => l.Thuoc != null && l.Thuoc.TrangThai && l.SoLuongTon > 0)
            .ToList();

        var dtoList = rawList.Select(l =>
        {
            int soNgayConLai = (l.HanSuDung.Date - today).Days;
            string trangThai = soNgayConLai <= 0
                ? "Đã hết hạn"
                : (soNgayConLai <= soNgayCanDate ? $"Cận date (<={soNgayCanDate} ngày)" : "Bình thường");

            return new LoThuocCanhBaoDTO
            {
                MaLo = l.MaLo,
                MaThuoc = l.MaThuoc,
                TenThuoc = l.Thuoc!.TenThuoc,
                TenNhom = l.Thuoc.NhomThuoc?.TenNhom ?? string.Empty,
                SoLo = l.SoLo,
                HanSuDung = l.HanSuDung.Date,
                SoNgayConLai = soNgayConLai,
                SoLuongTon = l.SoLuongTon,
                GiaNhap = l.GiaNhap,
                TrangThaiHSD = trangThai
            };
        });

        if (chiCanhBao)
        {
            dtoList = dtoList.Where(x => x.SoNgayConLai <= soNgayCanDate);
        }

        return dtoList
            .OrderBy(x => x.SoNgayConLai)
            .ThenBy(x => x.TenThuoc)
            .ToList();
    }

    public (bool ThanhCong, string ThongBao) NhapLoMoi(LoThuoc lo)
    {
        if (lo.MaThuoc <= 0)
            return (false, "Vui lòng chọn thuốc cần nhập lô.");
        if (string.IsNullOrWhiteSpace(lo.SoLo))
            return (false, "Vui lòng nhập số lô sản xuất.");
        if (lo.HanSuDung.Date <= lo.NgaySanXuat.Date)
            return (false, "Hạn sử dụng phải lớn hơn ngày sản xuất.");
        if (lo.HanSuDung.Date <= DateTime.Today)
            return (false, "Không được nhập lô thuốc đã hết hạn sử dụng.");
        if (lo.SoLuongNhap <= 0)
            return (false, "Số lượng nhập phải lớn hơn 0.");
        if (lo.GiaNhap < 0)
            return (false, "Giá nhập không được âm.");

        try
        {
            using var db = new PharmacyDbContext();
            bool trungSoLo = db.LoThuocs.Any(x =>
                x.MaThuoc == lo.MaThuoc &&
                x.SoLo.ToLower() == lo.SoLo.Trim().ToLower());

            if (trungSoLo)
                return (false, "Số lô này đã tồn tại cho loại thuốc đã chọn.");

            lo.SoLo = lo.SoLo.Trim();
            lo.NgaySanXuat = lo.NgaySanXuat.Date;
            lo.HanSuDung = lo.HanSuDung.Date;
            lo.SoLuongTon = lo.SoLuongNhap;

            db.LoThuocs.Add(lo);
            db.SaveChanges();
            return (true, "Nhập lô thuốc mới thành công.");
        }
        catch (Exception ex)
        {
            return (false, $"Lỗi khi nhập lô thuốc: {ex.Message}");
        }
    }

    public (bool ThanhCong, string ThongBao) XuatHuyLoHetHan(int maLo)
    {
        try
        {
            using var db = new PharmacyDbContext();
            var lo = db.LoThuocs.FirstOrDefault(x => x.MaLo == maLo);
            if (lo == null)
                return (false, "Không tìm thấy lô thuốc.");

            if (lo.HanSuDung.Date > DateTime.Today)
                return (false, "Chỉ được xuất hủy các lô thuốc đã hết hạn sử dụng.");

            lo.SoLuongTon = 0;
            db.SaveChanges();
            return (true, "Đã xuất hủy lô hết hạn và đưa tồn kho lô về 0.");
        }
        catch (Exception ex)
        {
            return (false, $"Lỗi khi xuất hủy lô: {ex.Message}");
        }
    }
}