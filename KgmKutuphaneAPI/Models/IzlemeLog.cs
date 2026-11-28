using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KgmKutuphaneAPI.Models;

/// <summary>
/// İzleme Logu — Kim, ne zaman, ne yaptı? (Audit Trail)
/// </summary>
[Table("IzlemeLog")]
public class IzlemeLog
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    public int? KullaniciId { get; set; }

    [StringLength(100)]
    public string? KullaniciAdi { get; set; }

    [Required]
    [StringLength(100)]
    public string Islem { get; set; } = null!;

    [StringLength(500)]
    public string? Detay { get; set; }

    public DateTime Tarih { get; set; } = DateTime.Now;

    [StringLength(50)]
    public string? IpAdresi { get; set; }
}
