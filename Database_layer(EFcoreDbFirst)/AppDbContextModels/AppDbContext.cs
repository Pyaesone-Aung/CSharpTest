using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Database_layer_EFcoreDbFirst_.AppDbContextModels;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Stafftable> Stafftables { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<TblStaff> TblStaffs { get; set; }

    public virtual DbSet<TblStudent> TblStudents { get; set; }

    public virtual DbSet<TblTask> TblTasks { get; set; }

    public virtual DbSet<TblUser> TblUsers { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.\\SQL;Database=CSharpDb;User ID=sa;Password=pyae;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Stafftable>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Stafftab__3214EC27C69EA022");

            entity.ToTable("Stafftable");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__Students__32C52B99C4EA9834");

            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.FatherName).HasMaxLength(100);
            entity.Property(e => e.MobileNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.StudentName).HasMaxLength(100);
            entity.Property(e => e.StudentNo).HasMaxLength(50);
        });

        modelBuilder.Entity<TblStaff>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Staf__3214EC075A28DB06");

            entity.ToTable("Tbl_Staffs");

            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblStudent>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK_StudentTbl");

            entity.ToTable("Tbl_Students");

            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.FatherName).HasMaxLength(100);
            entity.Property(e => e.MobileNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.StudentName).HasMaxLength(100);
            entity.Property(e => e.StudentNo).HasMaxLength(50);
        });

        modelBuilder.Entity<TblTask>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Task__3214EC0701DCCDCF");

            entity.ToTable("Tbl_Tasks");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Title).HasMaxLength(200);
        });

        modelBuilder.Entity<TblUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_User__3214EC074F4F8E43");

            entity.ToTable("Tbl_Users");

            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.UserName).HasMaxLength(100);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC07D6BC444E");

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E4697D41A4").IsUnique();

            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.Username).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
