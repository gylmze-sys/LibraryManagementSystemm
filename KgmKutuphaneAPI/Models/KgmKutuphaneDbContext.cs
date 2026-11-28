using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace KgmKutuphaneAPI.Models;

public partial class KgmKutuphaneDbContext : DbContext
{
    public KgmKutuphaneDbContext()
    {
    }

    public KgmKutuphaneDbContext(DbContextOptions<KgmKutuphaneDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Birim> Birims { get; set; }

    public virtual DbSet<Durum> Durums { get; set; }

    public virtual DbSet<Kitap> Kitaps { get; set; }

    public virtual DbSet<KitapDurum> KitapDurums { get; set; }

    public virtual DbSet<Kullanici> Kullanicis { get; set; }

    public virtual DbSet<OduncAlma> OduncAlmas { get; set; }

    public virtual DbSet<Rol> Rols { get; set; }

    public virtual DbSet<IzlemeLog> IzlemeLogs { get; set; }

    public virtual DbSet<SistemLog> SistemLogs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=MONSTER\\SQLEXPRESS01;Database=KgmKutuphaneDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Birim>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Birim__3214EC274FC639C6");

            entity.Property(e => e.AktifMi).HasDefaultValue(true);

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent).HasConstraintName("FK_Birim_Parent");
        });

        modelBuilder.Entity<Durum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Durum__3214EC27F9C80093");
        });

        modelBuilder.Entity<Kitap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Kitap__3214EC276CB7B3B1");

            entity.Property(e => e.KayitTarihi).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.KitapDurum).WithMany(p => p.Kitaps)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Kitap_KitapDurum");
        });

        modelBuilder.Entity<KitapDurum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__KitapDur__3214EC27B0082CD0");
        });

        modelBuilder.Entity<Kullanici>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Kullanic__3214EC2722813107");

            entity.HasOne(d => d.Birim).WithMany(p => p.Kullanicis)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Kullanici_Birim");

            entity.HasOne(d => d.Durum).WithMany(p => p.Kullanicis)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Kullanici_Durum");

            entity.HasOne(d => d.Rol).WithMany(p => p.Kullanicis)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Kullanici_Rol");
        });

        modelBuilder.Entity<OduncAlma>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__OduncAlm__3214EC2742721C3B");

            entity.Property(e => e.OduncAlmaTarihi).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Kitap).WithMany(p => p.OduncAlmas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OduncAlma_Kitap");

            entity.HasOne(d => d.Kullanici).WithMany(p => p.OduncAlmas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OduncAlma_Kullanici");
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Rol__3214EC2769DD001F");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
