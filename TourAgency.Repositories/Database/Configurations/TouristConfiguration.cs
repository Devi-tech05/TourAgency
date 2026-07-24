using Microsoft.EntityFrameworkCore;
using TourAgency.Entities.Entities;

namespace TourAgency.Repositories.Database.Configurations
{
    public class TouristConfiguration : IEntityTypeConfiguration<Tourist>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Tourist> builder)
        {
            builder.Property(t => t.PersonalId)
                .IsRequired()
                .HasMaxLength(11);
            
            builder.HasIndex(t => t.PersonalId).IsUnique();

            builder.Property(t => t.FirstName)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(t => t.LastName)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(t => t.DoB)
                .IsRequired();
            
            builder.ComplexProperty(t => t.Contact, c =>
            {
                c.Property(ct => ct.Email)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("Email");
                c.Property(ct => ct.Phone)
                    .HasMaxLength(15)
                    .HasColumnName("Phone");
                c.Property(ct => ct.Address)
                    .HasMaxLength(200)
                    .HasColumnName("Address");
            });

            builder.ConfigureSystemColumns(t => t.SystemColumns);

            builder.Property(t => t.Id)
                .ValueGeneratedNever();

            builder.HasOne(t => t.User)
                .WithOne()
                .HasForeignKey<Tourist>(t => t.Id)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
