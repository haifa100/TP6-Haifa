using Microsoft.EntityFrameworkCore;

namespace SchoolAPI.Models
{
    public class SchoolDbContext : DbContext
    {
        public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options)
        {
        }

        public DbSet<School> Schools { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<School>().HasData(
                new School
                {
                    Id = 1,
                    Name = "ENISo",
                    Sections = "IA, GTE, GMP",
                    Director = "Haifa Karoui",
                    Rating = 3.5,
                    WebSite = "http://www.eniso.rnu.tn"
                },
                new School
                {
                    Id = 2,
                    Name = "ENIM",
                    Sections = "Mécanique, Énergétique, textile",
                    Director = "Haifa Karoui",
                    Rating = 2.8
                    // WebSite est null (nullable)
                },
                new School
                {
                    Id = 3,
                    Name = "ENIT",
                    Sections = "Télécom, Info, Indus",
                    Director = "Haifa Karoui",
                    Rating = 4,
                    WebSite = "http://www.enit.rnu.tn"
                }
            );
        }
    }
}
