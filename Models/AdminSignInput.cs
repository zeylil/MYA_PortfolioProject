using System.ComponentModel.DataAnnotations;

namespace MyAcademy_PortfolioProject.Models;

public class AdminSignInInput
{
    [Required(ErrorMessage = "E-posta adresini gir.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi gir.")]
    [StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifreni gir.")]
    [StringLength(128)]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}
