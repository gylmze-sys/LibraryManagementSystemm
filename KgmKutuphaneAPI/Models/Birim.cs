using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KgmKutuphaneAPI.Models;

[Table("Birim")]
public partial class Birim
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [StringLength(150)]
    public string BirimAdi { get; set; } = null!;

    [Column("ParentID")]
    public int? ParentId { get; set; }

    public bool AktifMi { get; set; }

    [InverseProperty("Parent")]
    public virtual ICollection<Birim> InverseParent { get; set; } = new List<Birim>();

    [InverseProperty("Birim")]
    public virtual ICollection<Kullanici> Kullanicis { get; set; } = new List<Kullanici>();

    [ForeignKey("ParentId")]
    [InverseProperty("InverseParent")]
    public virtual Birim? Parent { get; set; }
}
