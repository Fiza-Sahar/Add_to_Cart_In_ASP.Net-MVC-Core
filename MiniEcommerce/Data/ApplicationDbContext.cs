using Microsoft.EntityFrameworkCore;
using MiniEcommerce.Models;
using System.Collections.Generic;

namespace MiniEcommerce.Data
{
    // This class connects your application to the database
    // It is used by Entity Framework Core to create and manage tables
    public class ApplicationDbContext : DbContext
    {
        // This constructor sends the database options (like connection string) to the base DbContext class
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        // DbSet<Product> creates a Products table in the database
        // It stores all product records
        public DbSet<Product> Products { get; set; }

        // DbSet<Order> creates an Orders table in the database
        // It stores all order records
        public DbSet<Order> Orders { get; set; }
    }
}
