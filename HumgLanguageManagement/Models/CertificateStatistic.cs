namespace HumgLanguageManagement.Models;

public class CertificateStatistic
{
    public string CertificateName { get; set; } = string.Empty;
    public int Total { get; set; }
    public int Passed { get; set; }
    public int Failed { get; set; }
    public int NoStandard { get; set; }
    public double Rate { get; set; }
}
