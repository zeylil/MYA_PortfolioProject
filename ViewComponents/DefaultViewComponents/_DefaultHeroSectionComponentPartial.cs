using Microsoft.AspNetCore.Mvc;
using MyAcademy_PortfolioProject.Context;
using MyAcademy_PortfolioProject.Entities;

namespace MyAcademy_PortfolioProject.ViewComponents.DefaultViewComponents
{
    public class _DefaultHeroSectionComponentPartial:ViewComponent
    {
        public readonly PortfolioContext _context;
        public _DefaultHeroSectionComponentPartial(PortfolioContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            var values = _context.HeroSections.FirstOrDefault();
            var contact = _context.Contacts.FirstOrDefault();
            ViewBag.v1 = values.Title;
            ViewBag.v2 = values.SubTitle;
            ViewBag.v3 = values.Description;
            ViewBag.v4 = values.ImageUrl;
            return View(contact);
        }

      
    }
}
