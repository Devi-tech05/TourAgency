using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities.Entities;

namespace TourAgency.Repositories.Database.Configurations
{
    public class TourDetailConfiguration : IEntityTypeConfiguration<TourDetails>
    {
        public void Configure(EntityTypeBuilder<TourDetails> builder)
        {
            builder.Property(td => td.Days)
                .IsRequired();
            builder.Property(td => td.Sequence)
                .IsRequired();
            builder.HasOne(td => td.City)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(td => td.Hotel)
                .WithMany()
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
