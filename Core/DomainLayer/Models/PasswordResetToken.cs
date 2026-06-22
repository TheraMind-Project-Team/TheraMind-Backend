using System;
using System.ComponentModel.DataAnnotations;

namespace DomainLayer.Models
{
    // 1. أضف الوراثة من BaseEntity عشان الـ Repository يقبله
    public class PasswordResetToken : BaseEntity
    {
        // 2. احذف "public int Id { get; set; }" من هنا تماماً 
        // لأن الـ BaseEntity شايل الـ Id فعلياً، فمش عايزين تكرار يضرب الميجريشن

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Code { get; set; } = string.Empty;

        public DateTime ExpiresAt { get; set; }

        public bool IsUsed { get; set; } = false;

        public string UserType { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}