using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAcademy_PortfolioProject.Context;
using MyAcademy_PortfolioProject.Entities;
using MyAcademy_PortfolioProject.Models;

namespace MyAcademy_PortfolioProject.Areas.Admin.Controllers;

[Area("Admin")]
public class DashboardController : Controller
{
    private readonly PortfolioContext _context; //PortfolioContext, EF Core aracılığıyla Projects,
                                               //Messages ve Categories gibi veritabanı kayıtlarına erişmeni sağlar

    public DashboardController(PortfolioContext context)
    {
        _context = context;  
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)//CancellationToken:	İstek iptal edilirse,
                                                                               //örneğin kullanıcı sayfadan ayrılırsa,
                                                                               //bu bilgiyi veritabanı sorgularına iletir.
    {
        var projects = _context.Projects.AsNoTracking();//AsNoTracking(),EF Core’a kayıtları sadece görüntülemek için okuyacağını söyler.
        var messages = _context.Messages.AsNoTracking();// Bu iki satırda henüz listeler çekilmez.Sorgular ToListAsync(), CountAsync()
                                                        // veya SingleOrDefaultAsync() çağrıldığında çalışır.

        var recentMessages = await messages
            .OrderByDescending(message => message.SendDate)
            .ThenByDescending(message => message.MessageId)//ThenByDescending iki mesajın gönderim tarihi ve saati aynıysa, MessageId değeri büyük olanı öne alır.
            .Take(5)//Take(5) sıralanmış listenin ilk beş kaydını alır. Üç mesaj varsa üçü gelir.
            .Select(message => new DashboardMessage(//Select her mesajdan ekranda gereken alanları seçip bir DashboardMessage oluşturur.
                                                    //Örneğin mesajın gövdesi bu sorguya dahil edilmez.
                message.MessageId,
                message.NameSurname,
                message.Subject,
                message.SendDate,
                message.IsRead))
            .ToListAsync(cancellationToken);

        // Project modelinde kayıt tarihi olmadığı için en büyük kimlikler kullanılır.
        var recentProjects = await projects
            .OrderByDescending(project => project.ProjectId)
            .Take(3)
            .Select(project => new DashboardProject(
                project.ProjectId,
                project.Title,
                project.Category == null ? null : project.Category.CategoryName,
                project.IsActive))
            .ToListAsync(cancellationToken);

        //Kategori özetinde ise her kategoriye bağlı projelerin sayısı bulunur:
        var categories = await _context.Categories.AsNoTracking()
            .Select(category => new
            {
                Name = category.CategoryName,
                ProjectCount = _context.Projects.Count(project => project.CategoryId == category.CategoryId)
            })
            .OrderByDescending(category => category.ProjectCount)
            .ThenBy(category => category.Name)
            .Select(category => new DashboardCategory(category.Name, category.ProjectCount))
            .ToListAsync(cancellationToken);

        var messageCounts = await messages.GroupBy(_ => 1)//GroupBy(_ => 1) her mesaja aynı anahtarı verir ve tüm mesajları tek grupta toplar.
        //Amaç, toplam mesaj ve okunmamış mesaj sayılarını aynı sorguda almaktır.
            .Select(group => new
            {
                Total = group.Count(),
                Unread = group.Count(message => !message.IsRead)         //!message.IsRead, “IsRead değeri false” demektir.
            })
            .SingleOrDefaultAsync(cancellationToken);

        var model = new DashboardViewModel
        {
            TotalProjects = await projects.CountAsync(cancellationToken),
            ActiveProjects = await projects.CountAsync(project => project.IsActive, cancellationToken),
            TotalSkills = await _context.Set<Skills>().CountAsync(cancellationToken),
            TotalExperiences = await _context.Set<Experience>().CountAsync(cancellationToken),
            TotalEducations = await _context.Set<Education>().CountAsync(cancellationToken),
            TotalMessages = messageCounts?.Total ?? 0,
            UnreadMessages = messageCounts?.Unread ?? 0,
            RecentMessages = recentMessages,
            RecentProjects = recentProjects,
            Categories = categories
        };

        return View(model);
    }
}
