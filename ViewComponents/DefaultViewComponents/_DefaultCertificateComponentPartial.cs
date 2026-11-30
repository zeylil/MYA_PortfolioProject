using Microsoft.AspNetCore.Mvc;
using MyAcademy_PortfolioProject.Context;

namespace MyAcademy_PortfolioProject.ViewComponents.DefaultViewComponents;

public class _DefaultCertificateComponentPartial : ViewComponent
{
    private readonly PortfolioContext _context;

    public _DefaultCertificateComponentPartial(PortfolioContext context)
    {
        _context = context;
    }

    public IViewComponentResult Invoke()
    {
        var certificates = _context.Certificates
            .OrderByDescending(x => x.Year)
            .ThenByDescending(x => x.CertificateId)
            .ToList();

        return View(certificates);
    }
}