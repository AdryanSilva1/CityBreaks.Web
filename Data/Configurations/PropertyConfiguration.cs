using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Web.Data.Configurations;

public class PropertyConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> builder)
    {
        builder.Property(p => p.Name)
            .HasMaxLength(150)
            .HasColumnName("property_name");

        builder.Property(p => p.PricePerNight)
            .HasColumnName("price_per_night");

        builder.HasData(
            new Property { Id = 1, Name = "Hotel Beira Mar", PricePerNight = 250m, CityId = 1 },
            new Property { Id = 2, Name = "Pousada da Ilha", PricePerNight = 180m, CityId = 1 },
            new Property { Id = 3, Name = "Hotel Paulista", PricePerNight = 350m, CityId = 2 },
            new Property { Id = 4, Name = "Hotel Lisboa", PricePerNight = 450m, CityId = 3 },
            new Property { Id = 5, Name = "Pousada do Porto", PricePerNight = 300m, CityId = 4 },
            new Property { Id = 6, Name = "Hotel Central", PricePerNight = 220m, CityId = 5 }
        );
    }
}