using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KgmKutuphaneAPI.Models;

[Table("KitapDurum")]
public partial class KitapDurum
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [StringLength(50)]
    public string DurumAdi { get; set; } = null!;

    [InverseProperty("KitapDurum")]
    public virtual ICollection<Kitap> Kitaps { get; set; } = new List<Kitap>();
}
