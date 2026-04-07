using Microsoft.EntityFrameworkCore;
using RevendaCarrosApi.Models;

namespace RevendaCarrosApi.Data
{
    public class AppDbContext : DbContext
    {
        // O EF Core precisa deste construtor exato para funcionar via terminal
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Veiculo> Veiculos { get; set; }
        // ... restante do OnModelCreating
    }
}