using HotelApp.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Infrastructure.Data;

public partial class HotelDbContext
{
    public virtual DbSet<ReservationStatusType> ReservationStatuses { get; set; }

    public virtual DbSet<RoomStatusType> RoomStatuses { get; set; }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ReservationStatusType>(entity =>
        {
            entity.ToTable("ReservationStatuses");
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<RoomStatusType>(entity =>
        {
            entity.ToTable("RoomStatuses");
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(50);
        });
    }
}