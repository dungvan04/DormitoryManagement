using DormitoryManagement.DTOs;
using DormitoryManagement.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
namespace DormitoryManagement.Data
{
    public class DormitoryDbContext : DbContext
    {
        public DbSet<Room> Rooms { get; set; }
        public DbSet<RoomOccupancyDto> RoomOccupancies { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình bảng Rooms để tương thích với SQL Server Trigger
            modelBuilder.Entity<Room>()
                .ToTable("Rooms", "dbo", table =>
                {
                    table.UseSqlOutputClause(false);
                });

            // Giữ nguyên cấu hình SQL View
            modelBuilder.Entity<RoomOccupancyDto>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("vw_RoomOccupancy", "dbo");
            });
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var builder = new ConfigurationBuilder();

            builder.SetBasePath(AppContext.BaseDirectory);
            builder.AddJsonFile("appsettings.json");

            var configuration = builder.Build();

            string? connectionString =
                configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("Missing configuration");
            }

            optionsBuilder.UseSqlServer(connectionString);
        }
    }
}
