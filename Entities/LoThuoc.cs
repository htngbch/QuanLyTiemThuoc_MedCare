using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTiemThuoc_MedCare.Entities;

[Table("LoThuoc")]
public class LoThuoc
{
    [Key]
    public int MaLo { get; set; }

    public int MaThuoc { get; set; }

    [Required, MaxLength(50)]
    public string SoLo { get; set; } = string.Empty;

    [Column(TypeName = "date")]
    public DateTime NgaySanXuat { get; set; }

    [Column(TypeName = "date")]
    public DateTime HanSuDung { get; set; }

    [Column(TypeName = "decimal(18,0)")]
    public decimal GiaNhap { get; set; }

    public int SoLuongNhap { get; set; }

    public int SoLuongTon { get; set; }

    [ForeignKey(nameof(MaThuoc))]
    public virtual Thuoc? Thuoc { get; set; }

    public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();
}