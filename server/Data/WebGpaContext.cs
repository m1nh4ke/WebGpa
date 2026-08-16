using Microsoft.EntityFrameworkCore;
using WebGpa.Api.Models;

namespace WebGpa.Api.Data;

public class WebGpaContext : DbContext
{
    public WebGpaContext(DbContextOptions<WebGpaContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Semester> Semesters => Set<Semester>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Grade> Grades => Set<Grade>();
    public DbSet<GradeComponent> GradeComponents => Set<GradeComponent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(u => u.StudentCode)
            .IsUnique();

        modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

        modelBuilder.Entity<Subject>()
            .HasIndex(s => s.Code)
            .IsUnique();

        modelBuilder.Entity<Semester>()
            .HasOne(s => s.User)
            .WithMany(u => u.Semesters)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Grade>()
            .HasOne(g => g.User)
            .WithMany(u => u.Grades)
            .HasForeignKey(g => g.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Grade>()
            .HasOne(g => g.Semester)
            .WithMany(s => s.Grades)
            .HasForeignKey(g => g.SemesterId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Grade>()
            .HasOne(g => g.Subject)
            .WithMany(s => s.Grades)
            .HasForeignKey(g => g.SubjectId)
            .OnDelete(DeleteBehavior.Restrict); 

        modelBuilder.Entity<GradeComponent>()
            .HasOne(gc => gc.Grade)
            .WithMany(g => g.GradeComponents)
            .HasForeignKey(gc => gc.GradeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}