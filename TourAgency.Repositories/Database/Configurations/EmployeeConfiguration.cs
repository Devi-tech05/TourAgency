using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;
using TourAgency.Entities.Entities;

namespace TourAgency.Repositories.Database.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasDiscriminator<string>("Type")
                .HasValue<Administrator>("Administrator")
                .HasValue<TravelAgent>("TravelAgent");

            builder.Property(e => e.FirstName)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(e => e.LastName)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(e => e.Status)
                .IsRequired();

            builder.ComplexProperty(e => e.Contact, c =>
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

            builder.ConfigureSystemColumns(e => e.SystemColumns);
        }
    }
}
