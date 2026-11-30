using Microsoft.EntityFrameworkCore;
using MyAcademy_PortfolioProject.Entities;

namespace MyAcademy_PortfolioProject.Context
{
    public class PortfolioContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=ZEYNEP\\SQLEXPRESS;Database=PortfolioDbNight;integrated security=true;trust server certificate=true");
        }
        public DbSet<About> Abouts { get; set; } 
        public DbSet<Education> Educations { get; set; } 
        public DbSet<Experience> Experiences { get; set; } 
        public DbSet<Message> Messages { get; set; } 
        public DbSet<Contact> Contacts { get; set; } 
        public DbSet<HeroSection> HeroSections { get; set; } 
        public DbSet<Category> Categories { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Skills> Skills { get; set; }
        public DbSet<Certificate> Certificates { get; set; }
        public DbSet<WebsiteSetting> WebsiteSettings => Set<WebsiteSetting>();
        public DbSet<AdminUser> AdminUsers => Set<AdminUser>();

    }
}
