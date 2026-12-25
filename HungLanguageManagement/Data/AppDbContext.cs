using HumgLanguageManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HumgLanguageManagement.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<StudyProgram> StudyPrograms => Set<StudyProgram>();
    public DbSet<CertificateType> CertificateTypes => Set<CertificateType>();
    public DbSet<ExamResult> ExamResults => Set<ExamResult>();
    public DbSet<OutputStandard> OutputStandards => Set<OutputStandard>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>().HasIndex(x => x.StudentCode).IsUnique();
        modelBuilder.Entity<StudyProgram>().HasIndex(x => x.Code).IsUnique();
        modelBuilder.Entity<CertificateType>().HasIndex(x => x.Code).IsUnique();
        modelBuilder.Entity<OutputStandard>().HasIndex(x => new { x.StudyProgramId, x.CertificateTypeId, x.Cohort }).IsUnique();

        modelBuilder.Entity<ExamResult>()
            .HasOne(x => x.Student)
            .WithMany(x => x.ExamResults)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ExamResult>()
            .HasOne(x => x.CertificateType)
            .WithMany(x => x.ExamResults)
            .HasForeignKey(x => x.CertificateTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
