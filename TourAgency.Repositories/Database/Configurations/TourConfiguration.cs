using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities.Entities;

namespace TourAgency.Repositories.Database.Configurations
{
    public class TourConfiguration : IEntityTypeConfiguration<Tour>
    {
        public void Configure(EntityTypeBuilder<Tour> builder)
        {
            builder.Property(t => t.Code)
                .IsRequired()
                .HasMaxLength(20);
            builder.HasIndex(t => t.Code).IsUnique();
            builder.Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(t => t.Description)
                .IsRequired()
                .HasMaxLength(500);
            builder.Property(t => t.Price)
                .HasColumnType("decimal(18,2)");
            builder.HasMany(t => t.Orders)
                .WithOne(o => o.Tour)
                .HasForeignKey(o => o.TourId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(t => t.TourDetails)
                .WithOne(td => td.Tour)
                .HasForeignKey(td => td.TourId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Property(t => t.IsActive)
                .HasDefaultValue(true);
            builder.ConfigureSystemColumns(t => t.SystemColumns);
        }
    }
}
