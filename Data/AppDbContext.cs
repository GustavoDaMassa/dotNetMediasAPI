using Microsoft.EntityFrameworkCore;
using MediasAPI.Models;

namespace MediasAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Projection> Projections { get; set; }
        public DbSet<Assessment> Assessments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Course>()
                .HasIndex(c => new { c.Name, c.UserId })
                .IsUnique();

            modelBuilder.Entity<Projection>()
                .HasIndex(p => new { p.Name, p.CourseId })
                .IsUnique();

            modelBuilder.Entity<Assessment>()
                .HasIndex(a => new { a.Identifier, a.ProjectionId })
                .IsUnique();

            // User -> Courses 
            modelBuilder.Entity<Course>()
                .HasOne(c => c.User)
                .WithMany(u => u.Courses)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Projection>()
                .HasOne(p => p.Course)
                .WithMany(c => c.Projections)
                .HasForeignKey(p => p.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Assessment>()
                .HasOne(a => a.Projection)
                .WithMany(p => p.Assessments)
                .HasForeignKey(a => a.ProjectionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
