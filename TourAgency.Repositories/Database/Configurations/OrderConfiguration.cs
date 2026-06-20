using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities.Entities;

namespace TourAgency.Repositories.Database.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(o => o.OrderDate)
                .IsRequired();
            builder.Property(o => o.TotalPrice)
                .HasColumnType("decimal(18,2)");
            builder.Property(o => o.Status)
                .IsRequired();
            builder.HasOne(o => o.Tourist)
                .WithMany(t => t.Orders)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(o => o.Details)
                .WithOne(d => d.TourOrder)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
