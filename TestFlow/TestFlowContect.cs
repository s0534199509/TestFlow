using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace TestFlow
{
    internal class TestFlowContect:DbContext
    {
        public DbSet<Users> Users { get; set; }
        public DbSet<Projects> Projects { get; set; }
        public DbSet<Bugs> Bugs { get; set; }
        public DbSet<TestCaseResults> TestCaseResults { get; set; }
        public DbSet<TestCases> TestCases { get; set; }
        public DbSet<TestRun> TestRun { get; set; }
        public DbSet<TestSuites> TestSuites { get; set; }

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

            modelBuilder.Entity<Users>()
                .HasIndex(u => u.NationalId)
                .IsUnique();

            modelBuilder.Entity<Projects>().HasData(
                new Projects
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
