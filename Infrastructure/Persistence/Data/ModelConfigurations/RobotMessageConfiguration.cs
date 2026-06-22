using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Data.ModelConfigurations
{
    internal class RobotMessageConfiguration : IEntityTypeConfiguration<RobotMessages>
    {
        public void Configure(EntityTypeBuilder<RobotMessages> builder)
        {
   

            // Severity score (optional)
            builder.Property(x => x.SeverityScore)
                   .HasColumnType("float");

            //  CreatedAt default value from DB
            builder.Property(x => x.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            //  Relationship: Session → Messages
            builder.HasOne(x => x.RobotSession)
                   .WithMany(x => x.Messages)
                   .HasForeignKey(x => x.RobotSessionId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}