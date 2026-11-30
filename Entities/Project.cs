using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyAcademy_PortfolioProject.Entities
{
    public class Project
    {
        public int ProjectId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string GithubUrl { get; set; }
        [NotMapped]
        public IFormFile? CoverImageFile { get; set; }
        public string CoverImageUrl { get; set; }
        public int CategoryId { get; set; }
        [ValidateNever]
        public Category Category { get; set; } = null;
        public string? Technologies { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
