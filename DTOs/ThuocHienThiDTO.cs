namespace QuanLyTiemThuoc_MedCare.DTOs;

public class ThuocHienThiDTO
{
    public int MaThuoc { get; set; }
    public string TenThuoc { get; set; } = string.Empty;
    public string HoatChat { get; set; } = string.Empty;
    public string TenNhom { get; set; } = string.Empty;
    public string DonViTinh { get; set; } = string.Empty;
    public decimal GiaBan { get; set; }
    public bool LaThuocKeDon { get; set; }
    public string LoaiThuocText => LaThuocKeDon ? "Kê đơn (Rx)" : "Không kê đơn";
    public int TongTonKhaDung { get; set; }
    public DateTime? HanSuDungGanNhat { get; set; }
}