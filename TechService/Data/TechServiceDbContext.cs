using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using TechService.Models;

namespace TechService.Data
{
    public class TechServiceDbContext : DbContext
    {
        public TechServiceDbContext(DbContextOptions<TechServiceDbContext> options)
        {
        }
        public TechServiceDbContext()
        {
        }
        public DbSet<RepairTask> RepairTasks { get; set; }

        public DbSet<RepairOrder> RepairOrders { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Device> Devices { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if(optionsBuilder.IsConfigured == false)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=TechServiceDb;Trusted_Connection=True;");
            }
        }

    }
}
