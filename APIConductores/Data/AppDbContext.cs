using Microsoft.EntityFrameworkCore;
using APIConductores.Models;
using System.Collections.Generic;

namespace APIConductores.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Registro> Registros { get; set; }
    }
}