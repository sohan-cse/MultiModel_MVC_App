using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MultiModel_MVC_App.Models;

public partial class StudentInfoDbContext : DbContext
{
    public StudentInfoDbContext()
    {
    }

    public StudentInfoDbContext(DbContextOptions<StudentInfoDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Fee> Fees { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    { }

//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//    => optionsBuilder.UseSqlServer("Server=SOHAN\\SQLEXPRESS;database=StudentInfoDB;trusted_connection=true;trustservercertificate=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.CourseId).HasName("pk_courseId");

            entity.ToTable("Course");

            entity.Property(e => e.CourseDuration).HasMaxLength(100);
            entity.Property(e => e.CourseName).HasMaxLength(100);
        });

        modelBuilder.Entity<Fee>(entity =>
        {
            entity.HasKey(e => e.ReceiptId).HasName("pk_receiteId");

            entity.ToTable("Fee");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.Student).WithMany(p => p.Fees)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("fk_studentId");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("pk_studentId");

            entity.ToTable("Student");

            entity.Property(e => e.StudentGender).HasMaxLength(100);
            entity.Property(e => e.StudentName).HasMaxLength(100);
            entity.Property(e => e.StudentPhone).HasMaxLength(11);

            entity.HasOne(d => d.Course).WithMany(p => p.Students)
                .HasForeignKey(d => d.CourseId)
                .HasConstraintName("fk_courseId");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
