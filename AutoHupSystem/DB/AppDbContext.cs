using AutoHupSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoHupSystem.DB
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions op) : base(op)
        {

        }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Car> cars { get; set; }
        public DbSet<InsurancePolicy> insurancePolicies { get; set; }
        public DbSet<Category> categories { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>().HasOne(x => x.InsurancePolicy).WithOne(x => x.Customer);
            modelBuilder.Entity<Customer>().HasMany(x => x.cars).WithOne(x => x.Customer);

            modelBuilder.Entity<Category>().HasMany(x => x.cars).WithMany(x => x.Categories);
            modelBuilder.Entity<Customer>().HasData(

                new Customer { Id = 1, Name = "Safiya", Email = "safiya.gmail.com ", Phone = "01192981" },
                                new Customer { Id = 2, Name = "salma.gmail.com", Email = "safiya.gmail.com ", Phone = "01192981" },
                new Customer { Id = 3, Name = "Salma", Email = "salma.gmail.com ", Phone = "01192981" },



            )
        }
    }
}
