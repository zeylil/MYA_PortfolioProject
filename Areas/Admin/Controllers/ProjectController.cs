using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyAcademy_PortfolioProject.Context;
using MyAcademy_PortfolioProject.Entities;

namespace MyAcademy_PortfolioProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProjectController : Controller
    {
        private readonly PortfolioContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProjectController(PortfolioContext context,IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public IActionResult ProjectList(int? categoryId)
        {
            var projects = _context.Projects.Include(x => x.Category).AsQueryable();

            if (categoryId.HasValue)
                projects = projects.Where(x => x.CategoryId == categoryId.Value);

            ViewBag.Categories = new SelectList(_context.Categories.ToList(), "CategoryId", "CategoryName", categoryId);
            return View(projects.ToList());
        }

        [HttpGet]
        public IActionResult CreateProject()
        {
            ViewBag.Categories = new SelectList(_context.Categories.ToList(), "CategoryId", "CategoryName");
            return View();
        }
        [HttpPost]

        public IActionResult CreateProject(Project project)
        {
            // Bu alan formdan doğrudan gelmeyeceği için dosyadan oluşturacağız.
            ModelState.Remove(nameof(project.CoverImageUrl));

            if (project.CoverImageFile == null || project.CoverImageFile.Length == 0)
            {
                ModelState.AddModelError(
                    nameof(project.CoverImageFile),
                    "Lütfen bir kapak görseli seçin.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(
                    _context.Categories.ToList(),
                    "CategoryId",
                    "CategoryName",
                    project.CategoryId);

                return View(project);
            }

            var folderPath = Path.Combine(
                _environment.WebRootPath,
                "images",
                "projects");

            Directory.CreateDirectory(folderPath);

            var extension = Path.GetExtension(project.CoverImageFile!.FileName);
            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                project.CoverImageFile.CopyTo(stream);
            }

            project.CoverImageUrl = $"/images/projects/{fileName}";

            _context.Projects.Add(project);
            _context.SaveChanges();

            return RedirectToAction("ProjectList");
        }

        [HttpGet]
        public IActionResult UpdateProject(int id)
        {
            var project = _context.Projects.Find(id);

            if (project == null)
                return NotFound();

            ViewBag.Categories = new SelectList(
                _context.Categories.ToList(),
                "CategoryId",
                "CategoryName",
                project.CategoryId);

            return View(project);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateProject(Project project)
        {
            var existingProject = _context.Projects.Find(project.ProjectId);

            if (existingProject == null)
                return NotFound();

            // Görsel yolunu mevcut kayıttan alıyoruz.
            ModelState.Remove(nameof(Project.CoverImageUrl));
            project.CoverImageUrl = existingProject.CoverImageUrl;

            if (!_context.Categories.Any(x => x.CategoryId == project.CategoryId))
            {
                ModelState.AddModelError(
                    nameof(Project.CategoryId), "Geçerli bir kategori seçiniz.");
            }

            var file = project.CoverImageFile;
            var extension = file == null
                ? string.Empty
                : Path.GetExtension(file.FileName).ToLowerInvariant();

            if (file != null &&
                (file.Length == 0 || extension is not (".jpg" or ".jpeg" or ".png" or ".webp")))
            {
                ModelState.AddModelError(
                    nameof(Project.CoverImageFile), "JPG, PNG veya WebP biçiminde bir görsel seçiniz.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(
                    _context.Categories.ToList(),
                    "CategoryId",
                    "CategoryName",
                    project.CategoryId);

                return View(project);
            }

            existingProject.Title = project.Title;
            existingProject.Description = project.Description;
            existingProject.GithubUrl = project.GithubUrl;
            existingProject.CategoryId = project.CategoryId;
            existingProject.Technologies = project.Technologies;

            if (file != null)
            {
                var folderPath = Path.Combine(_environment.WebRootPath, "images", "projects");
                Directory.CreateDirectory(folderPath);

                var fileName = $"{Guid.NewGuid():N}{extension}";
                using var stream = new FileStream(
                    Path.Combine(folderPath, fileName), FileMode.CreateNew);

                file.CopyTo(stream);
                existingProject.CoverImageUrl = $"/images/projects/{fileName}";
            }

            _context.SaveChanges();

            return RedirectToAction(nameof(ProjectList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteProject(int id)
        {
            var project = _context.Projects.Find(id);

            if (project == null)
                return NotFound();

            _context.Projects.Remove(project);
            _context.SaveChanges();

            return RedirectToAction(nameof(ProjectList));
        }
    }
}