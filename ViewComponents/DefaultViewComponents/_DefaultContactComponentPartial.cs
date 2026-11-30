using Microsoft.AspNetCore.Mvc;
using MyAcademy_PortfolioProject.Context;

namespace MyAcademy_PortfolioProject.ViewComponents.DefaultViewComponents
{
    public class _DefaultContactComponentPartial:ViewComponent
    {
        public readonly PortfolioContext _context;

        public _DefaultContactComponentPartial(PortfolioContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            var values = _context.Contacts
                .OrderBy(x => x.ContactId)
                .FirstOrDefault();

            ViewBag.desc = values?.Description;
            ViewBag.email = values?.Email;
            ViewBag.linkedln = values?.Linkedln;
            ViewBag.github = values?.Github;
            ViewBag.loc = values?.Location;
            ViewBag.subdesc = values?.SubDescription;

            return View(values);
        }
    }
}
