using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTiemThuoc_MedCare.Entities;

[Table("NhanVien")]
public class NhanVien
{
    [Key]
    public int MaNV { get; set; }

    [Required, MaxLength(100)]
    public string HoTen { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string TenDangNhap { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string MatKhau { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string VaiTro { get; set; } = "DuocSi";

    public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
}