using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Linq.Expressions;
using TourAgency.Entities.ComplexTypes;

namespace TourAgency.Repositories.Database.Configurations
{
    public static class SystemColumsConfiguration
    {
        public static void ConfigureSystemColumns<TEntity>(
            this EntityTypeBuilder<TEntity> builder,
            Expression<Func<TEntity, SystemColumns>> propertyExpression)
            where TEntity : class
        {
            builder.ComplexProperty(propertyExpression, sc =>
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
        }
    }
}
