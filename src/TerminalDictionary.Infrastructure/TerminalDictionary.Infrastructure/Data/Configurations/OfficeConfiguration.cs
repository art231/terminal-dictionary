using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TerminalDictionary.Domain.Entities;
using TerminalDictionary.Domain.ValueObjects;

namespace TerminalDictionary.Infrastructure.Data.Configurations;

public class OfficeConfiguration : IEntityTypeConfiguration<Office>
{
    public void Configure(EntityTypeBuilder<Office> builder)
    {
        // Настройка Value Objects (не поддерживаются через атрибуты)
        builder.OwnsOne(o => o.Coordinates, coordinates =>
        {
            coordinates.Property(c => c.Latitude)
                .HasColumnName("latitude")
                .IsRequired();
            
            coordinates.Property(c => c.Longitude)
                .HasColumnName("longitude")
                .IsRequired();
        });

        builder.OwnsOne(o => o.Address, address =>
        {
            address.Property(a => a.Country)
                .HasColumnName("address_country")
                .HasMaxLength(100)
                .IsRequired();
            
            address.Property(a => a.Region)
                .HasColumnName("address_region")
                .HasMaxLength(100)
                .IsRequired();
            
            address.Property(a => a.City)
                .HasColumnName("address_city")
                .HasMaxLength(100)
                .IsRequired();
            
            address.Property(a => a.Street)
                .HasColumnName("address_street")
                .HasMaxLength(200)
                .IsRequired();
            
            address.Property(a => a.House)
                .HasColumnName("address_house")
                .HasMaxLength(20)
                .IsRequired();
            
            address.Property(a => a.Building)
                .HasColumnName("address_building")
                .HasMaxLength(20);
            
            address.Property(a => a.Block)
                .HasColumnName("address_block")
                .HasMaxLength(20);
            
            address.Property(a => a.PostalCode)
                .HasColumnName("address_postal_code")
                .HasMaxLength(20);
        });

        builder.OwnsMany(o => o.Phones, phone =>
        {
            phone.ToTable("offices_phones");
            phone.WithOwner().HasForeignKey("office_id");
            phone.Property<int>("id")
                .ValueGeneratedOnAdd();
            phone.HasKey("id");
            
            phone.Property(p => p.Number)
                .HasColumnName("phone_number")
                .HasMaxLength(50)
                .IsRequired();
            
            phone.Property(p => p.Extension)
                .HasColumnName("phone_extension")
                .HasMaxLength(20);
            
            phone.Property(p => p.Comment)
                .HasColumnName("phone_comment")
                .HasMaxLength(200);
        });

        // Индексы (остаются в конфигурации, так как не все параметры поддерживаются через атрибуты)
        builder.HasIndex(o => o.Code)
            .HasDatabaseName("ix_offices_code");
        
        builder.HasIndex(o => o.CityCode)
            .HasDatabaseName("ix_offices_city_code");
        
        builder.HasIndex(o => o.Uuid)
            .HasDatabaseName("ix_offices_uuid")
            .IsUnique()
            .HasFilter("[uuid] IS NOT NULL");
        
        builder.HasIndex(o => o.Type)
            .HasDatabaseName("ix_offices_type");
        
        builder.HasIndex(o => o.CountryCode)
            .HasDatabaseName("ix_offices_country_code");
    }
}
