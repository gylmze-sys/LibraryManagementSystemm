using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KgmKutuphaneAPI.Models;

[Table("Durum")]
public partial class Durum
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [StringLength(50)]
    public string DurumAdi { get; set; } = null!;

    [InverseProperty("Durum")]
    public virtual ICollection<Kullanici> Kullanicis { get; set; } = new List<Kullanici>();
}
