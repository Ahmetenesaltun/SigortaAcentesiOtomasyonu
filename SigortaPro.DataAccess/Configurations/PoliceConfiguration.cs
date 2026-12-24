using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SigortaPro.Entities;

namespace SigortaPro.DataAccess.Configurations;

/// <summary>
/// Poliçe hiyerarşisi TPH (Table-Per-Hierarchy) ile tek "Policeler" tablosunda saklanır.
/// Hangi satırın hangi alt sınıfa ait olduğunu "Tur" sütunu (discriminator) belirtir.
/// </summary>
public class PoliceConfiguration : IEntityTypeConfiguration<Police>
{
    public void Configure(EntityTypeBuilder<Police> builder)
    {
        builder.ToTable("Policeler");

        builder.HasDiscriminator<string>("Tur")
               .HasValue<KaskoPolicesi>("Kasko")
               .HasValue<TrafikPolicesi>("Trafik")
               .HasValue<KonutPolicesi>("Konut")
               .HasValue<SaglikPolicesi>("Saglik");
        builder.Property("Tur").HasMaxLength(10);

        builder.Property(p => p.PoliceNo).IsRequired().HasMaxLength(20);
        builder.HasIndex(p => p.PoliceNo).IsUnique();

        // Prim'in setter'ı private olduğu için EF Core'a açıkça bildiriyoruz.
        builder.Property(p => p.Prim);

        // Bire-çok: Bir müşterinin çok poliçesi olur.
        builder.HasOne(p => p.Musteri)
               .WithMany(m => m.Policeler)
               .HasForeignKey(p => p.MusteriId)
               .OnDelete(DeleteBehavior.Cascade);

        // Bire-bir (tablo kendine bağlı): Bir poliçe en fazla bir kez yenilenebilir.
        builder.HasOne<Police>()
               .WithOne()
               .HasForeignKey<Police>(p => p.OncekiPoliceId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

/// <summary>Kasko ve Trafik poliçelerinin araç ilişkisi.</summary>
public class AracPolicesiConfiguration : IEntityTypeConfiguration<AracPolicesi>
{
    public void Configure(EntityTypeBuilder<AracPolicesi> builder)
    {
        // Restrict: Poliçesi olan araç silinemez.
        // (Cascade olsaydı SQL Server "birden fazla silme yolu" hatası verirdi:
        //  Musteri -> Arac -> Police ve Musteri -> Police)
        builder.HasOne(p => p.Arac)
               .WithMany()
               .HasForeignKey(p => p.AracId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
