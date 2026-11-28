using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KgmKutuphaneAPI.Models;

[Table("Kitap")]
public partial class Kitap
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [StringLength(250)]
    public string KitapAdi { get; set; } = null!;

    [StringLength(100)]
    public string YazarAdi { get; set; } = null!;

    [StringLength(100)]
    public string YazarSoyadi { get; set; } = null!;

    public DateOnly BasimTarihi { get; set; }

    public DateTime KayitTarihi { get; set; }

    [Column("KitapDurumID")]
    public int KitapDurumId { get; set; }

    [StringLength(100)]
    public string RafBilgisi { get; set; } = null!;

    [ForeignKey("KitapDurumId")]
    [InverseProperty("Kitaps")]
    public virtual KitapDurum KitapDurum { get; set; } = null!;

    [InverseProperty("Kitap")]
    public virtual ICollection<OduncAlma> OduncAlmas { get; set; } = new List<OduncAlma>();
}
