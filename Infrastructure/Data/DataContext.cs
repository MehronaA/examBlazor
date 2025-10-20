using System;
using System.Security.Cryptography.X509Certificates;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options) { }
    public DbSet<Tasks> Tasks { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //relations
        modelBuilder.Entity<User>()
        .HasMany(u => u.Tasks)
        .WithOne(t => t.User)
        .HasForeignKey(t => t.UserId)
        .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Tasks>()
        .HasOne(t => t.User)
        .WithMany(u => u.Tasks)
        .OnDelete(DeleteBehavior.Restrict);

        //fluentApi
        //tasks
        modelBuilder.Entity<Tasks>()
        .Property(t => t.Id)
        .ValueGeneratedOnAdd();

        modelBuilder.Entity<Tasks>()
        .Property(t => t.Title)
        .HasMaxLength(200)
        .IsRequired();

        modelBuilder.Entity<Tasks>()
        .Property(t => t.Description)
        .HasMaxLength(400);

        modelBuilder.Entity<Tasks>()
        .Property(t => t.Status)
        .IsRequired();

        //user
        modelBuilder.Entity<User>()
        .Property(u => u.Id)
        .ValueGeneratedOnAdd();

        modelBuilder.Entity<User>()
        .Property(u => u.FullName)
        .HasMaxLength(150);

        modelBuilder.Entity<User>()
        .Property(u => u.UserName)
        .HasMaxLength(30)
        .IsRequired();

    }

}
