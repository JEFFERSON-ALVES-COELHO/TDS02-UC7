using apiAutenticacao.Models;
using ApiAutenticacao.Models;
using Microsoft.EntityFrameworkCore;

namespace apiAutenticacao.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
    }
}
