using IT_services2.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT_services2
{
    public class DataContext : DbContext
    {
        private readonly ILogger<DataContext>? _logger;

        public DbSet<Organization> Organizations { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<ITSystem> Systems { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<Contract_System> ContractSystems { get; set; }

        // Конструктор без логгера (для миграций)
        public DataContext() { }

        // Конструктор с логгером (для работы приложения)
        public DataContext(DbContextOptions<DataContext> options, ILogger<DataContext>? logger = null)
            : base(options)
        {
            _logger = logger;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql(
                    "Host=localhost;Port=5432;Database=IT_services;Username=postgres");
            }

            // Подключаем логирование SQL-запросов EF Core через Serilog
            if (_logger != null)
            {
                optionsBuilder.UseLoggerFactory(
                    LoggerFactory.Create(builder => builder.AddSerilog()));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Связь 1:N: Organization → ITSystem
            modelBuilder.Entity<ITSystem>()
                .HasOne(s => s.Organization)
                .WithMany(o => o.Systems)
                .HasForeignKey(s => s.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Связь 1:N: Organization → Contract
            modelBuilder.Entity<Contract>()
                .HasOne(c => c.Organization)
                .WithMany(o => o.Contracts)
                .HasForeignKey(c => c.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Связь 1:N: Employee → Contract
            modelBuilder.Entity<Contract>()
                .HasOne(c => c.Employee)
                .WithMany(e => e.Contracts)
                .HasForeignKey(c => c.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Связь M:N через составной ключ
            modelBuilder.Entity<Contract_System>()
                .HasKey(cs => new { cs.ContractId, cs.SystemId });

            modelBuilder.Entity<Contract_System>()
                .HasOne(cs => cs.Contract)
                .WithMany(c => c.ContractSystems)
                .HasForeignKey(cs => cs.ContractId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Contract_System>()
                .HasOne(cs => cs.System)
                .WithMany(s => s.ContractSystems)
                .HasForeignKey(cs => cs.SystemId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Contract>()
                .Property(c => c.Amount)
                .HasPrecision(15, 2);

            modelBuilder.Entity<Employee>()
                .Property(e => e.Position)
                .HasConversion<int>();

            modelBuilder.Entity<Contract>()
                .Property(c => c.Status)
                .HasConversion<int>();

            modelBuilder.Entity<Contract>()
                .Property(c => c.Flags)
                .HasConversion<int>();
        }
    }
}
