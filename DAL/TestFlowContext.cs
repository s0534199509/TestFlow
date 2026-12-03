using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL
{
    public class TestFlowContext : DbContext
    {
        internal DbSet<Users> Users { get; set; }
        public DbSet<Projects> Projects { get; set; }
        internal DbSet<Bugs> Bugs { get; set; }
        internal DbSet<TestCaseResults> TestCaseResults { get; set; }
        internal DbSet<TestCases> TestCases { get; set; }
        internal DbSet<TestRun> TestRun { get; set; }
        internal DbSet<TestSuites> TestSuites { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=TestFlow;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Entities.Users>()
                .HasIndex(u => u.NationalId)
                .IsUnique();

            modelBuilder.Entity<Entities.Projects>().HasData(
                new Entities.Projects
                {
                    Id = 10,
                    Name = "Smoke Test Project",
                    Description = "Initial seed project for TestFlow",
                    CreatedAt = new DateTime(2026, 11, 21)
                }
            );
        }





    }
}
