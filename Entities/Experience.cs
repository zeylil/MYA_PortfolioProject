namespace MyAcademy_PortfolioProject.Entities
{
    public class Experience
    {
        public int ExperienceId { get; set; }
        public string Title { get; set; }
        public string CompanyName { get; set; }
        public string Description { get; set; }
        public string SideTitle { get; set; }
        public string Duration { get; set; }
        public string WorkType { get; set; }
        public bool IsActive { get; set; }
        public DateTime StartDate { get; set; }  
        public string? Tags { get; set; }   // YENİ: "C#,ASP.NET Core,SQL Server"

    }
}
