using Microsoft.EntityFrameworkCore;
using BazaKlientowMVC.Models;

namespace BazaKlientowMVC.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Klient> Klienci { get; set; }
    }
}
