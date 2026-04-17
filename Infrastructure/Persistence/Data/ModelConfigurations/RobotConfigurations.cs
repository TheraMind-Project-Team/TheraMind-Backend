using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Data.ModelConfigurations
{
    internal class RobotConfigurations : IEntityTypeConfiguration<RobotSession>
    {
        public void Configure(EntityTypeBuilder<RobotSession> builder)
        {
            builder.Property(R => R.StartedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(R => R.EndedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(R => R.Title)
                   .HasMaxLength(50);
            //relationship (1:m) between patient and robotSession
            builder.HasOne(r => r.Patient)
                   .WithMany(p => p.RobotSessions)
                   .HasForeignKey(r => r.PatientId)
                   .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
