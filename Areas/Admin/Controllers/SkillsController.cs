using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAcademy_PortfolioProject.Context;
using MyAcademy_PortfolioProject.Entities;

namespace MyAcademy_PortfolioProject.Areas.Admin.Controllers
{

    [Area("Admin")]
    public class SkillController : Controller
    {
        private readonly PortfolioContext _context;
        private DbSet<Skills> SkillRecords => _context.Set<Skills>();

        public SkillController(PortfolioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var skills = SkillRecords.AsNoTracking()
                .OrderBy(skill => skill.SkillId)
                .ToList();

            return View(skills);
        }

        [HttpGet]
        public IActionResult CreateSkill()
        {
            return View(new Skills
            {
                Icon = "bi-code-slash",
                IconColor = "bg-icon-purple"
            });
        }

        [HttpPost]
        public IActionResult CreateSkill(
            [Bind("Title,Description,Items,Icon,IconColor,Proficiency")] Skills input)
        {
            if (!ModelState.IsValid)
                return View(input);

            SkillRecords.Add(input);
            _context.SaveChanges();

            TempData["SkillSuccess"] = "Yetenek grubu eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult UpdateSkill(int id)
        {
            var skill = SkillRecords.Find(id);

            if (skill is null)
                return NotFound();

            return View(skill);
        }

        [HttpPost]
        public IActionResult UpdateSkill(
            int id,
            [Bind("Title,Description,Items,Icon,IconColor,Proficiency")] Skills input)
        {
            var skill = SkillRecords.Find(id);

            if (skill is null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                input.SkillId = id;
                return View(input);
            }

            skill.Title = input.Title;
            skill.Description = input.Description;
            skill.Items = input.Items;
            skill.Icon = input.Icon;
            skill.IconColor = input.IconColor;
            skill.Proficiency = input.Proficiency;

            _context.SaveChanges();

            TempData["SkillSuccess"] = "Yetenek grubu güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult DeleteSkill(int id)
        {
            var skill = SkillRecords.Find(id);

            if (skill is null)
                return NotFound();

            SkillRecords.Remove(skill);
            _context.SaveChanges();

            TempData["SkillSuccess"] = "Yetenek grubu silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}