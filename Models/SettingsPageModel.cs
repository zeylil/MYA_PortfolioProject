using System.ComponentModel.DataAnnotations;
using MyAcademy_PortfolioProject.Entities;

namespace MyAcademy_PortfolioProject.Models;

public class SettingsPageModel
{
    public ContactSettingsInput Contact { get; set; } = new();
    public WebsiteSettingsInput Site { get; set; } = new();
    public string? ProfileImageUrl { get; set; }
    public string CvPath { get; set; } = WebsiteSetting.DefaultCvPath;
}

public class ContactSettingsInput
{
    [Required(ErrorMessage = "E-posta adresini gir.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi gir.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Konumu gir.")]
    public string Location { get; set; } = string.Empty;

    public string? Github { get; set; }
    public string? Linkedln { get; set; }
}

public class WebsiteSettingsInput
{
    [Required(ErrorMessage = "Site başlığını gir.")]
    [StringLength(120, ErrorMessage = "Site başlığı en fazla 120 karakter olabilir.")]
    public string SiteTitle { get; set; } = string.Empty;

    [Required(ErrorMessage = "Marka adını gir.")]
    [StringLength(60, ErrorMessage = "Marka adı en fazla 60 karakter olabilir.")]
    public string BrandName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Alt bilgi açıklamasını gir.")]
    [StringLength(240, ErrorMessage = "Alt bilgi açıklaması en fazla 240 karakter olabilir.")]
    public string FooterDescription { get; set; } = string.Empty;
}
