using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyAcademy_PortfolioProject.Entities;

public class WebsiteSetting
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }

    [MaxLength(120)]
    public string SiteTitle { get; set; } = "Zeynep Halil | Portfolyo";

    [MaxLength(60)]
    public string BrandName { get; set; } = "Zeynep.";

    [MaxLength(240)]
    public string FooterDescription { get; set; } = "Teknoloji, tasarım ve yaratıcılıkla geliştirildi.";

    [MaxLength(300)]
    public string? CvPath { get; set; }

    public const string DefaultCvPath = "~/cv/zeynep_halil_cv.pdf";
    public string GetCvPath() => string.IsNullOrWhiteSpace(CvPath) ? DefaultCvPath : CvPath;
}

