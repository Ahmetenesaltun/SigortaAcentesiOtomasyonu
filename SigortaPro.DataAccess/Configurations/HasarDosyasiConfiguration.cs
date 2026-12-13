using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SigortaPro.Entities;

namespace SigortaPro.DataAccess.Configurations;

/// <summary>HasarDosyalari tablosu ve Police ilişkisi.</summary>
public class HasarDosyasiConfiguration : IEntityTypeConfiguration<HasarDosyasi>
{
    public void Configure(EntityTypeBuilder<HasarDosyasi> builder)
    {
        builder.ToTable("HasarDosyalari");
        builder.Property(h => h.Aciklama).IsRequired().HasMaxLength(2000);
        builder.Property(h => h.YapayZekaOzeti).HasMaxLength(2000);

        builder.HasOne(h => h.Police)
               .WithMany(p => p.HasarDosyalari)
               .HasForeignKey(h => h.PoliceId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
