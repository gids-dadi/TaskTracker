using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Domain.Entities;
using Task = TaskTracker.Domain.Entities.Task;

namespace TaskTracker.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<UserEntity> Users { get; set; } = default!;
        public DbSet<ProjectEntity> Projects { get; set; } = default!;
        public DbSet<ProjectMember> ProjectMembers { get; set; } = default!;
        public DbSet<Task> Tasks { get; set; } = default!;


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserEntity>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<UserEntity>()
               .Property(u => u.Role)
               .HasConversion<int>();

            modelBuilder.Entity<ProjectMember>()
                .Property(pm => pm.Role)
                .HasConversion<int>();

            modelBuilder.Entity<ProjectMember>()
               .HasIndex(pm => new { pm.ProjectId, pm.UserId })
               .IsUnique();

            modelBuilder.Entity<Task>()
                .Property(t => t.Status)
                .HasConversion<int>();

            modelBuilder.Entity<Task>()
                .Property(t => t.Priority)
                .HasConversion<int>();

            modelBuilder.Entity<Task>()
                .Property(t => t.EstimatedHours)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Task>()
                .Property(t => t.ActualHours)
                .HasPrecision(18, 2);

            var cascadeFks = modelBuilder.Model.GetEntityTypes()
               .SelectMany(t => t.GetForeignKeys())
               .Where(fk => !fk.IsOwnership && fk.DeleteBehavior == DeleteBehavior.Cascade);

            foreach (var fk in cascadeFks)
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }

            // === Global: Soft Delete Filter ===
            modelBuilder.Entity<UserEntity>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<ProjectEntity>().HasQueryFilter(p => !p.IsDeleted);
            modelBuilder.Entity<ProjectMember>().HasQueryFilter(pm => !pm.IsDeleted);
            modelBuilder.Entity<Task>().HasQueryFilter(t => !t.IsDeleted);
        }
    }
}
