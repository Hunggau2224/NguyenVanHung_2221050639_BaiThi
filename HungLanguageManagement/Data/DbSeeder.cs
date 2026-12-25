using HumgLanguageManagement.Models;

namespace HumgLanguageManagement.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (!db.StudyPrograms.Any())
        {
            db.StudyPrograms.AddRange(
                new StudyProgram { Code = "CNTT", Name = "Cong nghe thong tin" },
                new StudyProgram { Code = "KT", Name = "Ke toan" });
        }
        if (!db.CertificateTypes.Any())
        {
            db.CertificateTypes.AddRange(
                new CertificateType { Code = "TOEIC", Name = "TOEIC", MaxScore = 990 },
                new CertificateType { Code = "VSTEP", Name = "VSTEP", MaxScore = 10 },
                new CertificateType { Code = "IELTS", Name = "IELTS", MaxScore = 9 });
        }
        db.SaveChanges();

        if (!db.Students.Any())
        {
            var cntt = db.StudyPrograms.Single(x => x.Code == "CNTT");
            db.Students.AddRange(
                new Student { StudentCode = "SV001", FullName = "Nguyen Van An", Email = "an@example.com", Cohort = 2022, StudyProgramId = cntt.Id },
                new Student { StudentCode = "SV002", FullName = "Tran Thi Binh", Email = "binh@example.com", Cohort = 2022, StudyProgramId = cntt.Id });
            db.SaveChanges();
        }

        if (!db.OutputStandards.Any())
        {
            var cntt = db.StudyPrograms.Single(x => x.Code == "CNTT");
            var toeic = db.CertificateTypes.Single(x => x.Code == "TOEIC");
            db.OutputStandards.Add(new OutputStandard { StudyProgramId = cntt.Id, CertificateTypeId = toeic.Id, RequiredScore = 450, Cohort = null });
            db.SaveChanges();
        }

        if (!db.ExamResults.Any())
        {
            var student = db.Students.OrderBy(x => x.Id).First();
            var toeic = db.CertificateTypes.Single(x => x.Code == "TOEIC");
            db.ExamResults.Add(new ExamResult
            {
                StudentId = student.Id,
                CertificateTypeId = toeic.Id,
                ComponentScore1 = 230,
                ComponentScore2 = 250,
                TotalScore = 480,
                ExamDate = DateTime.Today.AddMonths(-2),
                IssuingUnit = "IIG Viet Nam",
                ExamSession = "Dot 2026-01"
            });
            db.SaveChanges();
        }
    }
}
