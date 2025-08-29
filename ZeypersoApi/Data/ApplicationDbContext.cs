using Microsoft.EntityFrameworkCore;
using ZeypersoApi.Models;

namespace ZeypersoApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Personel> Personeller { get; set; }
    }
}
