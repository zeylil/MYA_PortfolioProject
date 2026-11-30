using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace MyAcademy_PortfolioProject.Entities;

[Index(nameof(Email), IsUnique = true)]
public class AdminUser
{
    public int AdminUserId { get; set; }

    [Required, MaxLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(512)]
    public string PasswordHash { get; set; } = string.Empty;
}