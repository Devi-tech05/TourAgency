using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;
using TourAgency.Entities.Entities;
using TourAgency.Entities.Entities.Employee;

namespace TourAgency.Repositories.Database.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("Employees");

            builder.Property(e => e.FirstName)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(e => e.LastName)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(e => e.Status)
                .IsRequired();

            builder.ToTable(e => e.HasCheckConstraint("CK_PersonalInfo_Gender", "[Gender] IN ('M', 'F')"));

            builder.OwnsOne(e => e.Contact, c =>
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

            builder.OwnsOne(e => e.SystemColumns, sc =>
            {
                sc.Property(s => s.IsDeleted)
                    .HasDefaultValue(false)
                    .HasColumnName("IsDeleted");
                sc.Property(s => s.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasColumnName("CreateDate")
                    .HasColumnType("datetime2");
                sc.Property(s => s.UpdateDate)
                    .HasColumnName("UpdateDate")
                    .HasColumnType("datetime2");
            });

            builder.Property(e => e.Id)
                .ValueGeneratedNever();

            builder.HasOne(e => e.User)
                .WithOne()
                .HasForeignKey<Employee>(e => e.Id)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
