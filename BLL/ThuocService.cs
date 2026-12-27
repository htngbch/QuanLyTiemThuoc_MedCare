using Microsoft.EntityFrameworkCore;
using QuanLyTiemThuoc_MedCare.DAL;
using QuanLyTiemThuoc_MedCare.DTOs;
using QuanLyTiemThuoc_MedCare.Entities;

namespace QuanLyTiemThuoc_MedCare.BLL;

public class ThuocService
{
    public List<NhomThuoc> LayDanhSachNhomThuoc()
    {
        using var db = new PharmacyDbContext();
        return db.NhomThuocs
            .OrderBy(n => n.TenNhom)
            .ToList();
    }

    public List<ThuocHienThiDTO> TimKiemVaLocThuoc(
        string? tuKhoa,
        int? maNhom,
        bool chiThuocKeDon,
        string sapXepTheo = "TenAsc")
    {
        using var db = new PharmacyDbContext();
        var today = DateTime.Today;

        var query = db.Thuocs
            .Include(t => t.NhomThuoc)
            .Include(t => t.LoThuocs)
            .Where(t => t.TrangThai);

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            string key = tuKhoa.Trim();
            query = query.Where(t => t.TenThuoc.Contains(key) || t.HoatChat.Contains(key));
        }

        if (maNhom.HasValue && maNhom.Value > 0)
        {
            query = query.Where(t => t.MaNhom == maNhom.Value);
        }

        if (chiThuocKeDon)
        {
            query = query.Where(t => t.LaThuocKeDon);
        }

        var ketQua = query.Select(t => new ThuocHienThiDTO
        {
            MaThuoc = t.MaThuoc,
            TenThuoc = t.TenThuoc,
            HoatChat = t.HoatChat,
            TenNhom = t.NhomThuoc != null ? t.NhomThuoc.TenNhom : string.Empty,
            DonViTinh = t.DonViTinh,
            GiaBan = t.GiaBan,
            LaThuocKeDon = t.LaThuocKeDon,
            TongTonKhaDung = t.LoThuocs
                .Where(l => l.HanSuDung > today && l.SoLuongTon > 0)
                .Sum(l => (int?)l.SoLuongTon) ?? 0,
            HanSuDungGanNhat = t.LoThuocs
                .Where(l => l.HanSuDung > today && l.SoLuongTon > 0)
                .OrderBy(l => l.HanSuDung)
                .Select(l => (DateTime?)l.HanSuDung)
                .FirstOrDefault()
        });

        ketQua = sapXepTheo switch
        {
            "GiaAsc" => ketQua.OrderBy(x => x.GiaBan).ThenBy(x => x.TenThuoc),
            "GiaDesc" => ketQua.OrderByDescending(x => x.GiaBan).ThenBy(x => x.TenThuoc),
            "TonDesc" => ketQua.OrderByDescending(x => x.TongTonKhaDung).ThenBy(x => x.TenThuoc),
            _ => ketQua.OrderBy(x => x.TenThuoc)
        };

        return ketQua.ToList();
    }

    public (bool ThanhCong, string ThongBao) ThemThuoc(Thuoc thuoc)
    {
        var check = KiemTraDuLieuThuoc(thuoc);
        if (!check.HopLe)
            return (false, check.ThongBao);

        try
        {
            using var db = new PharmacyDbContext();
            bool biTrung = db.Thuocs.Any(t =>
                t.TrangThai &&
                t.TenThuoc.ToLower() == thuoc.TenThuoc.Trim().ToLower() &&
                t.DonViTinh.ToLower() == thuoc.DonViTinh.Trim().ToLower());

            if (biTrung)
                return (false, "Thuốc với tên và đơn vị tính này đã tồn tại trong danh mục.");

            thuoc.TenThuoc = thuoc.TenThuoc.Trim();
            thuoc.HoatChat = thuoc.HoatChat.Trim();
            thuoc.DonViTinh = thuoc.DonViTinh.Trim();
            thuoc.TrangThai = true;

            db.Thuocs.Add(thuoc);
            db.SaveChanges();
            return (true, "Thêm thuốc mới thành công.");
        }
        catch (Exception ex)
        {
            return (false, $"Lỗi khi thêm thuốc: {ex.Message}");
        }
    }

    public (bool ThanhCong, string ThongBao) CapNhatThuoc(Thuoc thuoc)
    {
        var check = KiemTraDuLieuThuoc(thuoc);
        if (!check.HopLe)
            return (false, check.ThongBao);

        try
        {
            using var db = new PharmacyDbContext();
            var entity = db.Thuocs.FirstOrDefault(t => t.MaThuoc == thuoc.MaThuoc);
            if (entity == null)
                return (false, "Không tìm thấy thuốc cần cập nhật.");

            bool biTrung = db.Thuocs.Any(t =>
                t.MaThuoc != thuoc.MaThuoc &&
                t.TrangThai &&
                t.TenThuoc.ToLower() == thuoc.TenThuoc.Trim().ToLower() &&
                t.DonViTinh.ToLower() == thuoc.DonViTinh.Trim().ToLower());

            if (biTrung)
                return (false, "Tên thuốc và đơn vị tính bị trùng với một thuốc khác.");

            entity.MaNhom = thuoc.MaNhom;
            entity.TenThuoc = thuoc.TenThuoc.Trim();
            entity.HoatChat = thuoc.HoatChat.Trim();
            entity.DonViTinh = thuoc.DonViTinh.Trim();
            entity.GiaBan = thuoc.GiaBan;
            entity.LaThuocKeDon = thuoc.LaThuocKeDon;

            db.SaveChanges();
            return (true, "Cập nhật thông tin thuốc thành công.");
        }
        catch (Exception ex)
        {
            return (false, $"Lỗi khi cập nhật thuốc: {ex.Message}");
        }
    }

    public (bool ThanhCong, string ThongBao) NgungKinhDoanhThuoc(int maThuoc)
    {
        try
        {
            using var db = new PharmacyDbContext();
            var entity = db.Thuocs.FirstOrDefault(t => t.MaThuoc == maThuoc);
            if (entity == null)
                return (false, "Không tìm thấy thuốc cần xóa.");

            entity.TrangThai = false;
            db.SaveChanges();
            return (true, "Đã ngừng kinh doanh thuốc (xóa mềm an toàn).");
        }
        catch (Exception ex)
        {
            return (false, $"Lỗi khi xóa thuốc: {ex.Message}");
        }
    }

    private static (bool HopLe, string ThongBao) KiemTraDuLieuThuoc(Thuoc t)
    {
        if (string.IsNullOrWhiteSpace(t.TenThuoc))
            return (false, "Vui lòng nhập tên thuốc.");
        if (string.IsNullOrWhiteSpace(t.HoatChat))
            return (false, "Vui lòng nhập hoạt chất chính.");
        if (string.IsNullOrWhiteSpace(t.DonViTinh))
            return (false, "Vui lòng nhập đơn vị tính.");
        if (t.MaNhom <= 0)
            return (false, "Vui lòng chọn nhóm thuốc.");
        if (t.GiaBan <= 0)
            return (false, "Giá bán phải lớn hơn 0.");

        return (true, string.Empty);
    }
}