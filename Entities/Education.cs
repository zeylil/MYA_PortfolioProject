namespace MyAcademy_PortfolioProject.Entities
{
    public class Education
    {
        public int EducationId { get; set; }
        public string Title { get; set; }
        public string? SubTitle { get; set; }  // ? boş geçilebilir demektir.
        public string Description { get; set; }
        public string Duration { get; set; }
        public string? Location { get; set; }  // YENİ: "Zonguldak, Türkiye"
        public string? Icon { get; set; }      
        public string? Tags { get; set; }
        public bool IsActive { get; set; }        // YENİ
        public DateTime StartDate { get; set; }   // YENİ
        public bool IsPublished { get; set; } = true;
    }
}
