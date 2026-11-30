using Microsoft.AspNetCore.Mvc;
using MyAcademy_PortfolioProject.Context;

namespace MyAcademy_PortfolioProject.ViewComponents.DefaultViewComponents
{
    public class _DefaultSkillsComponentPartial:ViewComponent
    {
        private readonly PortfolioContext _context;

        public _DefaultSkillsComponentPartial(PortfolioContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            var values = _context.Skills.OrderBy(x => x.SkillId).ToList();
            return View(values);
        }
    }
}
