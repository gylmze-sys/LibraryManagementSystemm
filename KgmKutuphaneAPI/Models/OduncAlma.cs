using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KgmKutuphaneAPI.Models;

[Table("OduncAlma")]
public partial class OduncAlma
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Column("KullaniciID")]
    public int KullaniciId { get; set; }

    [Column("KitapID")]
    public int KitapId { get; set; }

    public DateTime OduncAlmaTarihi { get; set; }

    public DateTime IadeSonTarihi { get; set; }

    public DateTime? IadeTarihi { get; set; }

    [ForeignKey("KitapId")]
    [InverseProperty("OduncAlmas")]
    public virtual Kitap Kitap { get; set; } = null!;

    [ForeignKey("KullaniciId")]
    [InverseProperty("OduncAlmas")]
    public virtual Kullanici Kullanici { get; set; } = null!;
}
