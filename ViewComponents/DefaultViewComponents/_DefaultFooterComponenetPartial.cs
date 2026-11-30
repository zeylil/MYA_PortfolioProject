using Microsoft.AspNetCore.Mvc;
using MyAcademy_PortfolioProject.Context;
using MyAcademy_PortfolioProject.Entities;

namespace MyAcademy_PortfolioProject.ViewComponents.DefaultViewComponents
{
    public class _DefaultFooterComponenetPartial:ViewComponent
    {

        public readonly PortfolioContext _context;

        public _DefaultFooterComponenetPartial(PortfolioContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            var values = _context.Contacts.FirstOrDefault() ?? new Contact();
            //?? new Contact() tablo boşsa NullReferenceException almanı engeller.
            return View(values);
        }

    }
}
