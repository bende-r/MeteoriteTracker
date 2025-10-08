using MeteoriteTracker.Domain.Entities;
using MeteoriteTracker.Domain.Enums;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MeteoriteTracker.Infrastructure.Persistence.Configurations;

public class MeteoriteConfiguration : IEntityTypeConfiguration<Meteorite>
{
    public void Configure(EntityTypeBuilder<Meteorite> builder)
    {
        builder.ToTable("Meteorites");

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id)
            .ValueGeneratedNever();

        builder.Property(m => m.Name).HasMaxLength(255);
        builder.Property(m => m.RecClass).HasMaxLength(100);

        builder.Property(m => m.Mass)
            .HasColumnType("decimal(18, 4)");

        builder.Property(m => m.Fall)
            .HasConversion(
                v => v.ToString(),
                v => (FallStatus)Enum.Parse(typeof(FallStatus), v))
            .HasMaxLength(50);

        builder.Property(m => m.NameType)
            .HasConversion(
                v => v.ToString(),
                v => (NameType)Enum.Parse(typeof(NameType), v))
            .HasMaxLength(50);

        builder.OwnsOne(m => m.Geolocation, geoBuilder =>
        {
            geoBuilder.Property(p => p.Latitude).HasColumnName("Reclat").HasColumnType("decimal(10, 6)");
            geoBuilder.Property(p => p.Longitude).HasColumnName("Reclong").HasColumnType("decimal(10, 6)");
        });

        builder.HasIndex(m => m.Year);
        builder.HasIndex(m => m.RecClass);
        builder.HasIndex(m => m.Mass);

        builder.HasIndex(m => m.Name)
               .HasMethod("gin")
               .HasOperators("gin_trgm_ops");

        builder.HasIndex(m => new { m.RecClass, m.Year });
    }
}