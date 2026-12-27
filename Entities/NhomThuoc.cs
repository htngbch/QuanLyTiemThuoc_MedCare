using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTiemThuoc_MedCare.Entities;

[Table("NhomThuoc")]
public class NhomThuoc
{
    [Key]
    public int MaNhom { get; set; }

    [Required, MaxLength(100)]
    public string TenNhom { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? MoTa { get; set; }

    public virtual ICollection<Thuoc> Thuocs { get; set; } = new List<Thuoc>();
}