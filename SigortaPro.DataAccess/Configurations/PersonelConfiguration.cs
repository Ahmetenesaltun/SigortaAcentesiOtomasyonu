using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SigortaPro.Entities;

namespace SigortaPro.DataAccess.Configurations;

/// <summary>Personeller tablosunun kuralları.</summary>
public class PersonelConfiguration : IEntityTypeConfiguration<Personel>
{
    public void Configure(EntityTypeBuilder<Personel> builder)
    {
        builder.ToTable("Personeller");
        builder.Property(p => p.Ad).IsRequired().HasMaxLength(50);
        builder.Property(p => p.Soyad).IsRequired().HasMaxLength(50);
        builder.Property(p => p.TcKimlikNo).IsRequired().HasMaxLength(11).IsFixedLength();
        builder.Property(p => p.Telefon).IsRequired().HasMaxLength(15);
        builder.Property(p => p.Eposta).HasMaxLength(100);
        builder.Property(p => p.KullaniciAdi).IsRequired().HasMaxLength(30);
        builder.Property(p => p.SifreHash).IsRequired().HasMaxLength(64);

        // Kullanıcı adı ve TC tekrar edemez.
        builder.HasIndex(p => p.KullaniciAdi).IsUnique();
        builder.HasIndex(p => p.TcKimlikNo).IsUnique();
    }
}
