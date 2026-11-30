using System.Linq;
using Microsoft.EntityFrameworkCore;
using MyAcademy_PortfolioProject.Context;
using MyAcademy_PortfolioProject.Entities;

namespace MyAcademy_PortfolioProject.Services;

public class WebsiteSettingsReader
{
    private readonly PortfolioContext _context;
    private WebsiteSetting? _settings;

    public WebsiteSettingsReader(PortfolioContext context)
    {
        _context = context;
    }

    public WebsiteSetting Get()
    {
        return _settings ??= _context.Set<WebsiteSetting>().AsNoTracking()
            .SingleOrDefault(item => item.Id == 1) ?? new WebsiteSetting { Id = 1 };
    }
}
