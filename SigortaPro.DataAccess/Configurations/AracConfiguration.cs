using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SigortaPro.Entities;

namespace SigortaPro.DataAccess.Configurations;

/// <summary>Araclar tablosunun kuralları ve Musteri ilişkisi.</summary>
public class AracConfiguration : IEntityTypeConfiguration<Arac>
{
    public void Configure(EntityTypeBuilder<Arac> builder)
    {
        builder.ToTable("Araclar");
        builder.Property(a => a.Plaka).IsRequired().HasMaxLength(10);
        builder.Property(a => a.Marka).IsRequired().HasMaxLength(50);
        builder.Property(a => a.Model).IsRequired().HasMaxLength(50);
        builder.HasIndex(a => a.Plaka).IsUnique();

        // Bire-çok: Bir müşterinin çok aracı olur. Müşteri silinince araçları da silinir.
        builder.HasOne(a => a.Musteri)
               .WithMany(m => m.Araclar)
               .HasForeignKey(a => a.MusteriId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
