using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAcademy_PortfolioProject.Context;
using MyAcademy_PortfolioProject.Entities;
using MyAcademy_PortfolioProject.Models;

namespace MyAcademy_PortfolioProject.Areas.Admin.Controllers;

[Area("Admin")]
public class SettingController : Controller
{
    private const long MaxPhotoBytes = 5 * 1024 * 1024;
    private const long MaxCvBytes = 10 * 1024 * 1024;
    private readonly PortfolioContext _context;
    private readonly IWebHostEnvironment _environment;

    public SettingController(PortfolioContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(BuildPage());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SaveContact([Bind(Prefix = "Contact")] ContactSettingsInput input)
    {
        if (!IsWebLink(input.Github))
            ModelState.AddModelError("Contact.Github", "http:// veya https:// ile baÅŸlayan tam GitHub adresini gir.");

        if (!IsWebLink(input.Linkedln))
            ModelState.AddModelError("Contact.Linkedln", "http:// veya https:// ile baÅŸlayan tam LinkedIn adresini gir.");

        if (!ModelState.IsValid)
        {
            var page = BuildPage();
            page.Contact = input;
            return View(nameof(Index), page);
        }

        var contact = _context.Contacts.OrderBy(item => item.ContactId).FirstOrDefault();
        if (contact is null)
        {
            contact = new Contact { Description = string.Empty, SubDescription = string.Empty };
            _context.Contacts.Add(contact);
        }

        contact.Email = input.Email.Trim();
        contact.Location = input.Location.Trim();
        contact.Github = input.Github?.Trim() ?? string.Empty;
        contact.Linkedln = input.Linkedln?.Trim() ?? string.Empty;
        _context.SaveChanges();

        return Saved("Ä°letiÅŸim bilgileri gÃ¼ncellendi.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SaveSite([Bind(Prefix = "Site")] WebsiteSettingsInput input)
    {
        if (!ModelState.IsValid)
        {
            var page = BuildPage();
            page.Site = input;
            return View(nameof(Index), page);
        }

        var settings = GetSettingsForUpdate();
        settings.SiteTitle = input.SiteTitle.Trim();
        settings.BrandName = input.BrandName.Trim();
        settings.FooterDescription = input.FooterDescription.Trim();
        _context.SaveChanges();

        return Saved("Site bilgileri gÃ¼ncellendi.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaxPhotoBytes + 64 * 1024)]
    public async Task<IActionResult> SaveProfilePhoto(IFormFile? photo)
    {
        var hero = _context.HeroSections.FirstOrDefault();
        if (hero is null)
        {
            ModelState.AddModelError(nameof(photo), "FotoÄŸraf eklemek iÃ§in Ã¶nce ana sayfa profil kaydÄ± oluÅŸtur.");
            return View(nameof(Index), BuildPage());
        }

        if (photo is null || photo.Length == 0 || photo.Length > MaxPhotoBytes)
        {
            ModelState.AddModelError(nameof(photo), "En fazla 5 MB boyutunda bir profil fotoÄŸrafÄ± seÃ§.");
            return View(nameof(Index), BuildPage());
        }

        var header = await ReadHeader(photo);
        var extension = GetPhotoExtension(header);
        if (extension is null)
        {
            ModelState.AddModelError(nameof(photo), "JPG, PNG veya WebP biÃ§iminde bir gÃ¶rsel seÃ§.");
            return View(nameof(Index), BuildPage());
        }

        var upload = await StoreFile(photo, "profile", extension);
        hero.ImageUrl = upload.WebPath;
        await SaveUploadedFile(upload.DiskPath);

        return Saved("Profil fotoÄŸrafÄ± gÃ¼ncellendi.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaxCvBytes + 64 * 1024)]
    public async Task<IActionResult> SaveCv(IFormFile? cv)
    {
        if (cv is null || cv.Length == 0 || cv.Length > MaxCvBytes ||
            !(await ReadHeader(cv)).AsSpan().StartsWith("%PDF-"u8))
        {
            ModelState.AddModelError(nameof(cv), "En fazla 10 MB boyutunda bir PDF seÃ§.");
            return View(nameof(Index), BuildPage());
        }

        var settings = GetSettingsForUpdate();
        var upload = await StoreFile(cv, "cv", ".pdf");
        settings.CvPath = upload.WebPath;
        await SaveUploadedFile(upload.DiskPath);

        return Saved("CV dosyasÄ± gÃ¼ncellendi.");
    }

    private SettingsPageModel BuildPage()
    {
        var contact = _context.Contacts.AsNoTracking().OrderBy(item => item.ContactId).FirstOrDefault();
        var settings = _context.Set<WebsiteSetting>().AsNoTracking()
            .SingleOrDefault(item => item.Id == 1) ?? new WebsiteSetting { Id = 1 };

        return new SettingsPageModel
        {
            Contact = new ContactSettingsInput
            {
                Email = contact?.Email ?? string.Empty,
                Location = contact?.Location ?? string.Empty,
                Github = contact?.Github,
                Linkedln = contact?.Linkedln
            },
            Site = new WebsiteSettingsInput
            {
                SiteTitle = settings.SiteTitle,
                BrandName = settings.BrandName,
                FooterDescription = settings.FooterDescription
            },
            ProfileImageUrl = _context.HeroSections.AsNoTracking().FirstOrDefault()?.ImageUrl,
            CvPath = settings.GetCvPath()
        };
    }

    private WebsiteSetting GetSettingsForUpdate()
    {
        var settings = _context.Set<WebsiteSetting>().Find(1);

        if (settings is null)
        {
            settings = new WebsiteSetting { Id = 1 };
            _context.Set<WebsiteSetting>().Add(settings);
        }

        return settings;
    }

    private IActionResult Saved(string message)
    {
        TempData["SettingsSuccess"] = message;
        return RedirectToAction(nameof(Index));
    }

    private static bool IsWebLink(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return true;

        return Uri.TryCreate(value.Trim(), UriKind.Absolute, out var uri) &&
               (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp) &&
               !string.IsNullOrWhiteSpace(uri.Host);
    }

    private async Task<(string DiskPath, string WebPath)> StoreFile(IFormFile file, string folder, string extension)
    {
        var directory = Path.Combine(_environment.WebRootPath, "uploads", "settings", folder);
        Directory.CreateDirectory(directory);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var path = Path.Combine(directory, fileName);

        try
        {
            await using var stream = new FileStream(path, FileMode.CreateNew);
            await file.CopyToAsync(stream, HttpContext.RequestAborted);
        }
        catch
        {
            TryRemoveNewFile(path);
            throw;
        }

        return (path, $"~/uploads/settings/{folder}/{fileName}");
    }

    private async Task SaveUploadedFile(string newFilePath)
    {
        try
        {
            await _context.SaveChangesAsync();
        }
        catch
        {
            TryRemoveNewFile(newFilePath);
            throw;
        }
    }

    private static void TryRemoveNewFile(string path)
    {
        try { System.IO.File.Delete(path); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    private async Task<byte[]> ReadHeader(IFormFile file)
    {
        using var stream = file.OpenReadStream();
        var bytes = new byte[12];
        var read = await stream.ReadAtLeastAsync(bytes, bytes.Length, false, HttpContext.RequestAborted);
        return bytes[..read];
    }

    private static string? GetPhotoExtension(ReadOnlySpan<byte> header)
    {
        if (header.StartsWith(new byte[] { 0xff, 0xd8, 0xff }))
            return ".jpg";

        if (header.StartsWith(new byte[] { 0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a }))
            return ".png";

        if (header.Length >= 12 && header[..4].SequenceEqual("RIFF"u8) &&
            header[8..12].SequenceEqual("WEBP"u8))
            return ".webp";

        return null;
    }
}
