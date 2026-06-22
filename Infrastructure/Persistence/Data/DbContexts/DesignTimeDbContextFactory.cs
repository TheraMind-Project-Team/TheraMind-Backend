using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Persistence.Data.DbContexts;

namespace Infrastructure.Persistence.Data.DbContexts
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<MentaCareContext>
    {
        public MentaCareContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<MentaCareContext>();

            // استخدمنا نفس الـ Connection String اللي في الـ appsettings عندك بالظبط
            var connectionString = "Server=.;Database=PsychiatristDb;Trusted_Connection=True;TrustServerCertificate=True";

            optionsBuilder.UseSqlServer(connectionString);

            return new MentaCareContext(optionsBuilder.Options);
        }
    }
}