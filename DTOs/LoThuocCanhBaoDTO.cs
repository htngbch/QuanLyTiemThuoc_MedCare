namespace QuanLyTiemThuoc_MedCare.DTOs;

public class LoThuocCanhBaoDTO
{
    public int MaLo { get; set; }
    public int MaThuoc { get; set; }
    public string TenThuoc { get; set; } = string.Empty;
    public string TenNhom { get; set; } = string.Empty;
    public string SoLo { get; set; } = string.Empty;
    public DateTime HanSuDung { get; set; }
    public int SoNgayConLai { get; set; }
    public int SoLuongTon { get; set; }
    public decimal GiaNhap { get; set; }
    public string TrangThaiHSD { get; set; } = string.Empty;
}