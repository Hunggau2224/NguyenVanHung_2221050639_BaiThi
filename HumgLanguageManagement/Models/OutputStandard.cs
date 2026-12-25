namespace HumgLanguageManagement.Models;

public class OutputStandard
{
    public int Id { get; set; }
    public int StudyProgramId { get; set; }
    public StudyProgram? StudyProgram { get; set; }
    public int CertificateTypeId { get; set; }
    public CertificateType? CertificateType { get; set; }
    public decimal RequiredScore { get; set; }
    public int? Cohort { get; set; }
}
