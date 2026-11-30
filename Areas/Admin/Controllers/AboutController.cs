using Microsoft.AspNetCore.Mvc;
using MyAcademy_PortfolioProject.Context;

namespace MyAcademy_PortfolioProject.Areas.Admin.Controllers;

[Area("Admin")]
public class AboutController : Controller
{
    private readonly PortfolioContext _context;

    public AboutController(PortfolioContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var about = _context.Abouts.FirstOrDefault();
        return View(about);
    }
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var about = _context.Abouts.Find(id);

        if (about is null)
            return NotFound();

        return View(about);
    }

    [HttpPost]
    public IActionResult Edit(MyAcademy_PortfolioProject.Entities.About input)
    {
        var about = _context.Abouts.Find(input.AboutId);

        if (about is null)
            return NotFound();

        if (!ModelState.IsValid)
            return View(input);

        about.NameSurname = input.NameSurname;
        about.JobTitle = input.JobTitle;
        about.Location = input.Location;
        about.Expert = input.Expert;
        about.Email = input.Email;
        about.Description = input.Description;
        about.OpenToWork = input.OpenToWork;

        _context.SaveChanges();

        TempData["AboutSuccess"] = "Hakkımda bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }
}