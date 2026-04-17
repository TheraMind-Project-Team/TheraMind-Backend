using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Data.ModelConfigurations
{
    public class ReportConfiguration : IEntityTypeConfiguration<AIReport>
    {
        public void Configure(EntityTypeBuilder<AIReport> builder)
        {
            builder.Property(R => R.Severity).HasMaxLength(30);

            builder.Property(R => R.RiskScore).HasColumnType("decimal(10,2)");

            builder.Property(R=>R.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            // relationship (1:M) between patient and report
            builder.HasOne<Patient>(R=>R.Patient)
                .WithMany(R=>R.AIReports)
                .HasForeignKey(R=>R.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
