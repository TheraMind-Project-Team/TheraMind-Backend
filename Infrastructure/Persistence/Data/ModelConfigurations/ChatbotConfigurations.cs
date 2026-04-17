using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Data.ModelConfigurations
{
    public class ChatbotConfigurations : IEntityTypeConfiguration<Chatbot>
    {
        public void Configure(EntityTypeBuilder<Chatbot> builder)
        {
            builder.Property(C => C.Title).HasMaxLength(50);

            builder.Property(C => C.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
// relationship (1:m) between patient and chatbots
            builder.HasOne(c => c.Patient)
                  .WithMany(p => p.Chatbots)
                  .HasForeignKey(c => c.PatientId)
                  .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
