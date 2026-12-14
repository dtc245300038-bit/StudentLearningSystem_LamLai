
using Microsoft.EntityFrameworkCore;

namespace Learning.Data;

public class LearningDbContext : DbContext
{
    public LearningDbContext(
        DbContextOptions<LearningDbContext> options)
        : base(options)
    {
    }

    public DbSet<LearningRequest> LearningRequests =>
        Set<LearningRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LearningRequest>()
            .HasKey(x => x.RequestId);

        modelBuilder.Entity<LearningRequest>()
            .Property(x => x.StudentCode)
            .IsRequired();

        modelBuilder.Entity<LearningRequest>()
            .Property(x => x.Status)
            .IsRequired();
    }
}
