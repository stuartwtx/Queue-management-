using Microsoft.EntityFrameworkCore;
using PQMS.Api.Models;

namespace PQMS.Api.Data;

public class QueueDbContext : DbContext
{
    public QueueDbContext(DbContextOptions<QueueDbContext> options)
        : base(options)
    {
    }

    public DbSet<PatientQueue> PatientQueues => Set<PatientQueue>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PatientQueue>(entity =>
        {
            entity.HasIndex(e => new { e.CurrentStatus, e.ArrivalTimestamp })
                .HasDatabaseName("idx_queue_active");

            entity.HasIndex(e => new { e.DepartmentCode, e.CurrentStatus })
                .HasDatabaseName("idx_queue_dept");

            entity.Property(e => e.CurrentStatus)
                .HasConversion<int>();

            entity.Property(e => e.ArrivalTimestamp)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
    }
}
