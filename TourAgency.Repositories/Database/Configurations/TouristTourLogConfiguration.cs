using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities.Entities;
using TourAgency.Entities.Logs;

namespace TourAgency.Repositories.Database.Configurations
{
    public class TouristTourLogConfiguration : IEntityTypeConfiguration<TouristTourLog>
    {
        public void Configure(EntityTypeBuilder<TouristTourLog> builder)
        {
            builder.Property(tl => tl.DepartureDate)
                .IsRequired();
            builder.Property(tl => tl.ReturnDate)
                .IsRequired();
            builder.HasOne(tl => tl.Tourist)
                .WithMany(t => t.TourLogs)
                .HasForeignKey(tl => tl.TouristId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(tl => tl.Tour)
                .WithMany()
                .HasForeignKey(tl => tl.TourId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
