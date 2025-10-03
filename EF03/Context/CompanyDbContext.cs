using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EF03.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
namespace EF03.Context
{
    internal class CompanyDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=.;database=CompanyDbs;Trusted_Connection=true;TrustServerCertificate=true");
        }
        public DbSet<Employees> Employees { set; get; }
        public DbSet<Department> Departments { set; get; }
        //public DbSet<FullTimeEmployees> fullTimeEmployees { set; get; }
        //public DbSet<PartTimeEmployees> partTimeEmployees { set; get; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FullTimeEmployees>().HasBaseType<Employees>().HasDiscriminator<string>("EmpoyeeType")
                .HasValue<FullTimeEmployees>("FTE");

            modelBuilder.Entity<PartTimeEmployees>().HasBaseType<Employees>().HasDiscriminator<string>("EmpoyeeType")
                .HasValue<PartTimeEmployees>("PTE");
        }

    }
}
