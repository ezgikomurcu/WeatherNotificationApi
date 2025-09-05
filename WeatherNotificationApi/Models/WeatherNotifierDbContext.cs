using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WeatherNotificationApi.Models;

public partial class WeatherNotifierDbContext : DbContext
{
    public WeatherNotifierDbContext()
    {
    }

    public WeatherNotifierDbContext(DbContextOptions<WeatherNotifierDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<NotificationOption> NotificationOptions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=WeatherNotifierDb;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NotificationOption>(entity =>
        {
            entity.HasKey(e => e.OptionId).HasName("PK__Notifica__92C7A1FF006E5DFB");

            entity.Property(e => e.DailyNotification).HasDefaultValue(false);
            entity.Property(e => e.IsRainPreferred).HasDefaultValue(false);

            entity.HasOne(d => d.User).WithMany(p => p.NotificationOptions)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_NotificationOptions_Users");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4CE4DEDCB6");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D10534CEE1A6C9").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Surname).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
