using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SigortaPro.Entities;

namespace SigortaPro.DataAccess.Configurations;

/// <summary>Odemeler tablosu ve Police ilişkisi.</summary>
public class OdemeConfiguration : IEntityTypeConfiguration<Odeme>
{
    public void Configure(EntityTypeBuilder<Odeme> builder)
    {
        builder.ToTable("Odemeler");

        builder.HasOne(o => o.Police)
               .WithMany(p => p.Odemeler)
               .HasForeignKey(o => o.PoliceId)
               .OnDelete(DeleteBehavior.Cascade);

        // Bir poliçede aynı taksit numarası iki kez olamaz.
        builder.HasIndex(o => new { o.PoliceId, o.TaksitNo }).IsUnique();
    }
}
