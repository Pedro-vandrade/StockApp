using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StockApp.Models;

namespace StockApp.Data
{
    public class StockAppContext : DbContext
    {
        public StockAppContext (DbContextOptions<StockAppContext> options)
            : base(options)
        {
        }

        public DbSet<StockApp.Models.Client> Client { get; set; } = default!;

        public DbSet<StockApp.Models.Product>? Product { get; set; }

        public DbSet<StockApp.Models.Supplier>? Supplier { get; set; }

        public DbSet<StockApp.Models.SalesItem>? SalesItem { get; set; }
    }
}
