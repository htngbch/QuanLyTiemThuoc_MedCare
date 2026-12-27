using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTiemThuoc_MedCare.Entities;

[Table("Thuoc")]
public class Thuoc
{
    [Key]
    public int MaThuoc { get; set; }

    public int MaNhom { get; set; }

    [Required, MaxLength(150)]
    public string TenThuoc { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string HoatChat { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string DonViTinh { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,0)")]
    public decimal GiaBan { get; set; }

    public bool LaThuocKeDon { get; set; }

    public bool TrangThai { get; set; } = true;

    [ForeignKey(nameof(MaNhom))]
    public virtual NhomThuoc? NhomThuoc { get; set; }

    public virtual ICollection<LoThuoc> LoThuocs { get; set; } = new List<LoThuoc>();
}