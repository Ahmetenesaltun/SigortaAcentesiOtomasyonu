using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SigortaPro.Entities;

namespace SigortaPro.DataAccess.Configurations;

/// <summary>Musteriler tablosunun kuralları.</summary>
public class MusteriConfiguration : IEntityTypeConfiguration<Musteri>
{
    public void Configure(EntityTypeBuilder<Musteri> builder)
    {
        builder.ToTable("Musteriler");
        builder.Property(m => m.Ad).IsRequired().HasMaxLength(50);
        builder.Property(m => m.Soyad).IsRequired().HasMaxLength(50);
        builder.Property(m => m.TcKimlikNo).IsRequired().HasMaxLength(11).IsFixedLength();
        builder.Property(m => m.Telefon).IsRequired().HasMaxLength(15);
        builder.Property(m => m.Eposta).HasMaxLength(100);
        builder.Property(m => m.Adres).HasMaxLength(250);

        // Aynı TC kimlik numarasıyla iki müşteri olamaz.
        builder.HasIndex(m => m.TcKimlikNo).IsUnique();
    }
}
