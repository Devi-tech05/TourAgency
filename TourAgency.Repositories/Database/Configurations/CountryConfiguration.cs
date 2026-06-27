using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Database.Configurations
{
    public class CountryConfiguration : IEntityTypeConfiguration<Country>
    {
        public void Configure(EntityTypeBuilder<Country> builder)
        {
            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(30);

            builder.HasIndex(c => c.Name).IsUnique();
            builder.Property(c => c.IsoName).HasMaxLength(2);
            
            builder.ConfigureSystemColumns(c => c.SystemColumns);
        }
    }
}
