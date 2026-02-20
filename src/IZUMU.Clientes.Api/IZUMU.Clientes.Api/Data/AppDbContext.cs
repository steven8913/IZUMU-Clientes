using Microsoft.EntityFrameworkCore;
using IZUMU.Clientes.Api.Models;

namespace IZUMU.Clientes.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
    }
}