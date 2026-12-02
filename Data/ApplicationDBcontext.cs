using Microsoft.EntityFrameworkCore;
using WebApplication1_Microsoft_club.Domain;

namespace WebApplication1_Microsoft_club.Data
{
    public class ApplicationDBcontext : DbContext
    {

        //override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=.;Database=Microsoft_club_WebApi;Trusted_Connection=True;TrustServerCertificate=True;");
        //}

        public ApplicationDBcontext(DbContextOptions<ApplicationDBcontext> options) : base(options)
        {
        }

        public DbSet<Doctor > Doctors { get; set; }


    }
}
