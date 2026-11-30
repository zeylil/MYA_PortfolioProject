using System;
using System.Collections.Generic;

namespace MyAcademy_PortfolioProject.Models;

public class DashboardViewModel
{
    public int TotalProjects { get; init; }  //init değeri nesneyi oluştururken vermeni sağlar.
    public int ActiveProjects { get; init; }//Nesne oluşturulduktan sonra normal bir atamayla değiştiremezsin.
    public int TotalSkills { get; init; }//set olsaydı daha sonra da değiştirebilirdin.
    public int TotalExperiences { get; init; }
    public int TotalEducations { get; init; }
    public int TotalMessages { get; init; }
    public int UnreadMessages { get; init; }
    public IReadOnlyList<DashboardMessage> RecentMessages { get; init; } = Array.Empty<DashboardMessage>();
    public IReadOnlyList<DashboardProject> RecentProjects { get; init; } = Array.Empty<DashboardProject>();
    public IReadOnlyList<DashboardCategory> Categories { get; init; } = Array.Empty<DashboardCategory>();
}

public sealed record DashboardMessage(int Id, string? Sender, string? Subject, DateTime SentAt, bool IsRead);
public sealed record DashboardProject(int Id, string? Title, string? CategoryName, bool IsActive);
public sealed record DashboardCategory(string? Name, int ProjectCount);
