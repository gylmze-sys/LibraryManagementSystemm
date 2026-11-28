using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KgmKutuphaneAPI.Models;

/// <summary>
/// Sistem Logu — Uygulama hataları, uyarılar ve bilgi kayıtları
/// </summary>
[Table("SistemLog")]
public class SistemLog
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string LogSeviye { get; set; } = null!; // INFO, WARNING, ERROR

    [Required]
    [StringLength(1000)]
    public string Mesaj { get; set; } = null!;

    public string? Detay { get; set; } // Stack trace vb.

    [StringLength(200)]
    public string? Kaynak { get; set; } // Controller/method adı

    public DateTime Tarih { get; set; } = DateTime.Now;
}
