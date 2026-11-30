using System.ComponentModel.DataAnnotations;

namespace MyAcademy_PortfolioProject.Models;

public class ContactMessageInput
{
    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
    public string NameSurname { get; set; } = "";

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [StringLength(254, ErrorMessage = "E-posta en fazla 254 karakter olabilir.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Konu zorunludur.")]
    [StringLength(200, ErrorMessage = "Konu en fazla 200 karakter olabilir.")]
    public string Subject { get; set; } = "";

    [Required(ErrorMessage = "Mesaj zorunludur.")]
    [StringLength(2000, ErrorMessage = "Mesaj en fazla 2000 karakter olabilir.")]
    public string MessageDetail { get; set; } = "";
}