using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UCCD_App.Models;

namespace UCCD_App.Context;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> option) : base(option)
    {

    }

    public DbSet<Wishlist> Wishlists { get; set; }
    public DbSet<UserProfileDetails> UserProfileDetails { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // course
        modelBuilder.Entity<Course>()
            .Property(c => c.Price)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Course>()
            .Property(c => c.Type)
            .HasConversion(
                status => status.ToString(),
                status => (UCCD_App.Models.Type)Enum.Parse(typeof(UCCD_App.Models.Type), status));

        modelBuilder.Entity<Course>()
            .Property(c => c.CertificationFee)
            .HasColumnType("decimal(18,2)");

        // studentCourse - enum conversion
        modelBuilder.Entity<StudentCourse>()
            .Property(sc => sc.StudentStatus)
            .HasConversion(
                st => st.ToString(),
                st => (StudentStatus)Enum.Parse(typeof(StudentStatus), st));

        // composite key
        modelBuilder.Entity<StudentCourse>()
            .HasKey("StudentId", "CouresId");

        // relations
        modelBuilder.Entity<StudentCourse>()
            .HasOne(sc => sc.Student)
            .WithMany(s => s.StudentCourses)
            .HasForeignKey(sc => sc.StudentId);

        modelBuilder.Entity<StudentCourse>()
            .HasOne(sc => sc.Course)
            .WithMany(c => c.StudentCourses)
            .HasForeignKey(sc => sc.CouresId);

        modelBuilder.Entity<UserProfileDetails>()
            .HasIndex(upd => upd.UserId)
            .IsUnique();

        modelBuilder.Entity<UserProfileDetails>()
            .HasOne(upd => upd.User)
            .WithMany()
            .HasForeignKey(upd => upd.UserId);

        base.OnModelCreating(modelBuilder);
    }


    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<StudentCourse> StudentCourses { get; set; }


}
