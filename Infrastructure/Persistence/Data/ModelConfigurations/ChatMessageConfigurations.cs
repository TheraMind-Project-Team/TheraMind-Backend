using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Data.ModelConfigurations
{
    internal class ChatMessageConfigurations : IEntityTypeConfiguration<ChatMessage>
    {
        public void Configure(EntityTypeBuilder<ChatMessage> builder)
        {
            builder.Property(m => m.SentAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            // Enum stored as string
            builder.Property(m => m.SenderType)
                   .HasConversion<string>();

            // العلاقة الصحيحة 1:M
            builder.HasOne(m => m.Chatbot)
                   .WithMany(c => c.Messages)
                   .HasForeignKey(m => m.ChatbotId)   
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}