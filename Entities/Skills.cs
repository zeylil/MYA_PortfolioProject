using System.ComponentModel.DataAnnotations;

namespace MyAcademy_PortfolioProject.Entities;

public class Skills
{
    [Key]
    public int SkillId { get; set; }

    [Required(ErrorMessage = "Yetenek başlığını gir.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yetenek açıklamasını gir.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "En az bir teknoloji gir.")]
    public string Items { get; set; } = string.Empty;

    public string? Icon { get; set; }
    public string? IconColor { get; set; }

    [Range(0, 100, ErrorMessage = "Yetkinlik seviyesi 0 ile 100 arasında olmalı.")]
    public int? Proficiency { get; set; }
}
