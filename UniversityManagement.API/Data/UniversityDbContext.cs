using Microsoft.EntityFrameworkCore;
using UniversityManagement.API.Models;

namespace UniversityManagement.API.Data;
public class UniversityDbContext : DbContext
{
    public UniversityDbContext(DbContextOptions<UniversityDbContext> options)
        : base(options)
    {
    }

    public DbSet<UniversityMember> UniversityMembers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>();
        modelBuilder.Entity<Lecturer>();
        modelBuilder.Entity<Administrator>();

        modelBuilder.Entity<Lecturer>()
            .Property(l => l.Salary)
            .HasPrecision(18, 2);
    }
}
