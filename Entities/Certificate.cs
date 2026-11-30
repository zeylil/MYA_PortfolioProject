namespace MyAcademy_PortfolioProject.Entities;

public class Certificate
{
    public int CertificateId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public int Year { get; set; }
    public string? CertificateUrl { get; set; }
}