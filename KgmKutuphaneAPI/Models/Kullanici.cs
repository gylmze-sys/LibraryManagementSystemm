using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KgmKutuphaneAPI.Models;

[Table("Kullanici")]
public partial class Kullanici
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [StringLength(100)]
    public string KullaniciAdi { get; set; } = null!;

    [StringLength(100)]
    public string Ad { get; set; } = null!;

    [StringLength(100)]
    public string Soyad { get; set; } = null!;

    [Column("BirimID")]
    public int BirimId { get; set; }

    [Column("DurumID")]
    public int DurumId { get; set; }

    [Column("RolID")]
    public int RolId { get; set; }

    [ForeignKey("BirimId")]
    [InverseProperty("Kullanicis")]
    public virtual Birim Birim { get; set; } = null!;

    [ForeignKey("DurumId")]
    [InverseProperty("Kullanicis")]
    public virtual Durum Durum { get; set; } = null!;

    [InverseProperty("Kullanici")]
    public virtual ICollection<OduncAlma> OduncAlmas { get; set; } = new List<OduncAlma>();

    [ForeignKey("RolId")]
    [InverseProperty("Kullanicis")]
    public virtual Rol Rol { get; set; } = null!;
}
