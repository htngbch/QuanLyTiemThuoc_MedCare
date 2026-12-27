using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTiemThuoc_MedCare.Entities;

[Table("HoaDon")]
public class HoaDon
{
    [Key]
    public int MaHD { get; set; }

    public int MaNV { get; set; }

    public DateTime NgayLap { get; set; } = DateTime.Now;

    [Required, MaxLength(100)]
    public string TenKhachHang { get; set; } = "Khách lẻ";

    [MaxLength(15)]
    public string? SoDienThoai { get; set; }

    [MaxLength(50)]
    public string? MaDonBacSi { get; set; }

    [MaxLength(100)]
    public string? TenBacSi { get; set; }

    [Column(TypeName = "decimal(18,0)")]
    public decimal TongTien { get; set; }

    [Required, MaxLength(30)]
    public string TrangThai { get; set; } = "DaThanhToan";

    [ForeignKey(nameof(MaNV))]
    public virtual NhanVien? NhanVien { get; set; }

    public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();
}