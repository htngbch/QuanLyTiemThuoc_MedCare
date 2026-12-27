namespace QuanLyTiemThuoc_MedCare.DTOs;

public class DoanhThuNhomDTO
{
    public string TenNhomThuoc { get; set; } = string.Empty;
    public int SoLuongBan { get; set; }
    public int SoHoaDon { get; set; }
    public decimal TongDoanhThu { get; set; }
}