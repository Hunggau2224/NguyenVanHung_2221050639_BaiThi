namespace HumgLanguageManagement.Models;

public class StudyProgram
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public ICollection<Student> Students { get; set; } = new List<Student>();
    public ICollection<OutputStandard> OutputStandards { get; set; } = new List<OutputStandard>();
}
