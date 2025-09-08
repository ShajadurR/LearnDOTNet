using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LearnDOTNet.Model;
using Microsoft.EntityFrameworkCore;

namespace LearnDOTNet.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}