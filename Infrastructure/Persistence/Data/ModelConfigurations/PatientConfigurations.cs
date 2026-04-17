using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Data.ModelConfigurations
{
    public class PatientConfigurations : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.Property(P => P.MedicalHistory)
                   .HasMaxLength(50);

            builder.Property(P => P.Symptoms)
                   .HasMaxLength(50);

            builder.Property(B => B.FName).HasMaxLength(30);
            builder.Property(B => B.LName).HasMaxLength(30);
            builder.Property(B => B.Email).HasMaxLength(50);
            builder.Property(B => B.Password).HasMaxLength(50);
            builder.Property(B => B.PhoneNumber).HasMaxLength(11);
            builder.Property(B => B.Country).HasMaxLength(30);
            builder.Property(B => B.City).HasMaxLength(30);
            builder.Property(B => B.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            // convert enum (int) to enum (string) 
            builder.Property(B => B.Gender)
                   .HasConversion<string>();

            // convert enum (int) to enum (string) 
            builder.Property(B => B.Role)
                   .HasConversion<string>();
        }
    }
}
