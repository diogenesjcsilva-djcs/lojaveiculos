using Microsoft.EntityFrameworkCore;
using RevendaCarrosApi.Models;

namespace RevendaCarrosApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Veiculo> Veiculos { get; set; }
    }
}
