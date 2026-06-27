using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities.Entities;

namespace TourAgency.Repositories.Database.Configurations
{
    public class TravelAgentConfiguration : IEntityTypeConfiguration<TravelAgent>
    {
        public void Configure(EntityTypeBuilder<TravelAgent> builder)
        {
            builder.ToTable("TravelAgents");

            builder.Property(ta => ta.Specialty)
                .IsRequired()
                .HasMaxLength(100);
            builder.HasMany(ta => ta.Orders)
                .WithOne(o => o.TravelAgent)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
