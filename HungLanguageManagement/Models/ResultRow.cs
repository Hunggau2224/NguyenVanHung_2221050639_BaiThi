namespace HumgLanguageManagement.Models;

public class ResultRow
{
    public ExamResult Result { get; set; } = null!;
    public decimal? Standard { get; set; }
    public string Status { get; set; } = string.Empty;
}
