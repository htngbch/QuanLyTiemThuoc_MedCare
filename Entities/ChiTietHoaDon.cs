using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTiemThuoc_MedCare.Entities;

[Table("ChiTietHoaDon")]
public class ChiTietHoaDon
{
    [Key]
    public int MaCTHD { get; set; }

    public int MaHD { get; set; }

    public int MaLo { get; set; }

    public int SoLuong { get; set; }

    [Column(TypeName = "decimal(18,0)")]
    public decimal DonGia { get; set; }

    [Column(TypeName = "decimal(18,0)")]
    public decimal ThanhTien { get; set; }

    [ForeignKey(nameof(MaHD))]
    public virtual HoaDon? HoaDon { get; set; }

    [ForeignKey(nameof(MaLo))]
    public virtual LoThuoc? LoThuoc { get; set; }
}