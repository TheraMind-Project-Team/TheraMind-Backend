using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Data.ModelConfigurations
{
    public class ShceduleConfigurations : IEntityTypeConfiguration<DoctorSchedule>
    {
        public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
        {
            // convert enum (int) to enum (string) 
            builder.Property(S => S.DayOfWeek)
                   .HasConversion<string>();

            // convert enum (int) to enum (string) 
            builder.Property(S => S.TimeOfDay)
                   .HasConversion<string>();

            // convert enum (int) to enum (string) 
            builder.Property(S => S.SessionType)
                   .HasConversion<string>();

            // relationship (1:m) between doctor and schedule
            builder.HasOne(s => s.Doctor)
                   .WithMany(d => d.Schedules)
                   .HasForeignKey(s => s.DoctorId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
