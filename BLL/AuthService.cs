using QuanLyTiemThuoc_MedCare.DAL;
using QuanLyTiemThuoc_MedCare.Entities;

namespace QuanLyTiemThuoc_MedCare.BLL;

public class AuthService
{
    public static NhanVien? NguoiDungHienTai { get; private set; }

    public static bool LaAdmin =>
        NguoiDungHienTai != null &&
        (NguoiDungHienTai.VaiTro.Equals("Admin", StringComparison.OrdinalIgnoreCase) ||
         NguoiDungHienTai.VaiTro.Equals("QuanLy", StringComparison.OrdinalIgnoreCase));

    public (bool ThanhCong, string ThongBao) DangNhap(string tenDangNhap, string matKhau)
    {
        if (string.IsNullOrWhiteSpace(tenDangNhap))
            return (false, "Vui lòng nhập tên đăng nhập.");
        if (string.IsNullOrWhiteSpace(matKhau))
            return (false, "Vui lòng nhập mật khẩu.");

        try
        {
            using var db = new PharmacyDbContext();
            string user = tenDangNhap.Trim();
            var nv = db.NhanViens.FirstOrDefault(x => x.TenDangNhap == user && x.MatKhau == matKhau);
            if (nv == null)
                return (false, "Tên đăng nhập hoặc mật khẩu không đúng.");

            NguoiDungHienTai = nv;
            return (true, $"Đăng nhập thành công! Xin chào {nv.HoTen}.");
        }
        catch (Exception ex)
        {
            return (false, $"Lỗi kết nối cơ sở dữ liệu: {ex.Message}");
        }
    }

    public static void DangXuat()
    {
        NguoiDungHienTai = null;
    }
}
