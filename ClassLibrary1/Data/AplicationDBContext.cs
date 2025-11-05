using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary1.Modelos;
using Microsoft.EntityFrameworkCore;

namespace ClassLibrary1.Data
{
    public class AplicationDBContext : DbContext
    {
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Venta> Ventas { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost;Database=Parcial3;Trusted_Connection=True;TrustServerCertificate=True;"
            );
        }
    }
}
