namespace HumgLanguageManagement.Models;

public class CertificateType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public decimal MaxScore { get; set; }
    public ICollection<ExamResult> ExamResults { get; set; } = new List<ExamResult>();
    public ICollection<OutputStandard> OutputStandards { get; set; } = new List<OutputStandard>();
}
