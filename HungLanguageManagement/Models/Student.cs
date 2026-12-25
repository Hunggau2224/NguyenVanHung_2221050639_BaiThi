namespace HumgLanguageManagement.Models;

public class Student
{
    public int Id { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public int Cohort { get; set; }
    public int StudyProgramId { get; set; }
    public StudyProgram? StudyProgram { get; set; }
    public ICollection<ExamResult> ExamResults { get; set; } = new List<ExamResult>();
}
