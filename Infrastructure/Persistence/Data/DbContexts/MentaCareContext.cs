using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace Persistence.Data.DbContexts
{
    public class MentaCareContext:DbContext
    {
        public MentaCareContext(DbContextOptions<MentaCareContext> options) : base(options)
        {
        }
        public DbSet<AIReport> AIReports { get; set; }
        public DbSet<Chatbot> Chatbots { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<DoctorSchedule> DoctorSchedules { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<RobotSession> RobotSessions { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<RobotMessages> RobotMessages { get; set; }
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AssemblyReference).Assembly);
            modelBuilder.Entity<PasswordResetToken>(entity =>
            {
                // البحث بالإيميل والكود مع بعض هيكون سريع جداً
                entity.HasIndex(e => new { e.Email, e.Code });

                // التأكد من أن الكود دائماً 6 أرقام
                entity.Property(e => e.Code).IsRequired().HasMaxLength(6);

                // تحديد نوع المستخدم (Doctor/Patient)
                entity.Property(e => e.UserType).IsRequired();
            });
        }
    }
}
