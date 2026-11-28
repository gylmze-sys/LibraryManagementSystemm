using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KgmKutuphaneAPI.Models;

[Table("Rol")]
public partial class Rol
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [StringLength(50)]
    public string RolAdi { get; set; } = null!;

    [StringLength(250)]
    public string? Aciklama { get; set; }

    [InverseProperty("Rol")]
    public virtual ICollection<Kullanici> Kullanicis { get; set; } = new List<Kullanici>();
}
