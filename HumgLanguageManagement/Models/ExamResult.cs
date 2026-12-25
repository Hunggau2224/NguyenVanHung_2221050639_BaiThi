namespace HumgLanguageManagement.Models;

public class ExamResult
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    public int CertificateTypeId { get; set; }
    public CertificateType? CertificateType { get; set; }
    public decimal ComponentScore1 { get; set; }
    public decimal ComponentScore2 { get; set; }
    public decimal TotalScore { get; set; }
    public DateTime ExamDate { get; set; }
    public string? IssuingUnit { get; set; }
    public string? ExamSession { get; set; }
}
