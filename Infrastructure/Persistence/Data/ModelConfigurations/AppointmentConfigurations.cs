using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Data.ModelConfigurations
{
    public class AppointmentConfigurations : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.Property(A => A.Status)
                   .HasConversion<string>();

            builder.Property(A => A.SentAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(A => A.Status)
                   .HasDefaultValueSql("'Pending'");

// relationship (1:M) between patient and appointment
            builder.HasOne(P => P.Patient)
            .WithMany(p => p.Appointments)
            .HasForeignKey(P => P.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

            // relationship (1:M) between doctor and appointment
            builder.HasOne(a => a.Doctor)
            .WithMany(d => d.Appointments)
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
