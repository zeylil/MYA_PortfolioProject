using Microsoft.AspNetCore.Mvc;
using MyAcademy_PortfolioProject.Context;
using MyAcademy_PortfolioProject.Entities;

namespace MyAcademy_PortfolioProject.Areas.Admin.Controllers

{
    [Area("Admin")]
    public class EducationController : Controller
    {
        private readonly PortfolioContext _context;

        public EducationController(PortfolioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index(string? search, string? status, string? sort)
        {
            var query = _context.Educations.AsQueryable();

            // Sayaçlar tüm kayıtları gösterir.
            var totalCount = query.Count();
            var publishedCount = query.Count(x => x.IsActive);

            ViewBag.TotalCount = totalCount;
            ViewBag.PublishedCount = publishedCount;
            ViewBag.HiddenCount = totalCount - publishedCount;


            search = search?.Trim();
            status = status is "published" or "hidden" ? status : "all";

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    x.Title.Contains(search) || x.SubTitle.Contains(search));
            }

            if (status == "published")
                query = query.Where(x => x.IsActive);
            else if (status == "hidden")
                query = query.Where(x => !x.IsActive);

            ViewBag.Search = search;
            ViewBag.Status = status;
            sort = sort is "oldest" or "title" ? sort : "newest";
            ViewBag.Sort = sort;

            var educations = sort switch
            {
                "oldest" => query.OrderBy(x => x.StartDate)
                                 .ThenBy(x => x.EducationId),
                "title" => query.OrderBy(x => x.Title)
                                .ThenBy(x => x.EducationId),
                _ => query.OrderByDescending(x => x.StartDate)
                          .ThenByDescending(x => x.EducationId)
            };

            return View(educations.ToList());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(
            int? id,
            string? title,
            string? subTitle,
            DateTime? startDate,
            string? duration,
            string? location,
            string? description,
            string? tags,
            string? icon,
            bool isPublished)
        {
            if (!ModelState.IsValid ||
                id is null ||
                !startDate.HasValue ||
                string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(subTitle) ||
                string.IsNullOrWhiteSpace(duration))
            {
                TempData["EducationError"] =
                    "Program, kurum, başlangıç tarihi ve dönem alanlarını kontrol edin.";

                return RedirectToAction(nameof(Index));
            }

            var education = id.Value == 0
                ? new Education()
                : _context.Educations.Find(id.Value);

            if (education is null)
                return NotFound();

            education.Title = title.Trim();
            education.SubTitle = subTitle.Trim();
            education.StartDate = startDate.Value;
            education.Duration = duration.Trim();
            education.Location = location?.Trim() ?? "";
            education.Description = description ?? "";
            education.Tags = tags?.Trim() ?? "";
            education.Icon = string.IsNullOrWhiteSpace(icon) ? "bi-mortarboard" : icon.Trim();
            education.IsActive = isPublished;

            if (id.Value == 0)
                _context.Educations.Add(education);

            _context.SaveChanges();

            TempData["EducationSuccess"] = id.Value == 0
                ? "Eğitim kaydı eklendi."
                : "Eğitim kaydı güncellendi.";

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var education = _context.Educations.Find(id);

            if (education is null)
                return NotFound();

            _context.Educations.Remove(education);
            _context.SaveChanges();

            TempData["EducationSuccess"] = "Eğitim kaydı silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
