using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAcademy_PortfolioProject.Context;
using MyAcademy_PortfolioProject.Entities;

namespace MyAcademy_PortfolioProject.Areas.Admin.Controllers
{

    [Area("Admin")]
    public class CertificateController : Controller
    {
        private readonly PortfolioContext _context;

        public CertificateController(PortfolioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var certificates = _context.Certificates.AsNoTracking()
                .OrderByDescending(certificate => certificate.Year)
                .ThenByDescending(certificate => certificate.CertificateId)
                .ToList();

            return View("CertificateList", certificates);
        }

        [HttpGet]
        public IActionResult CreateCertificate()
        {
            return View("CertificateForm", new Certificate { Year = DateTime.Today.Year });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateCertificate(
            [Bind("Title,Issuer,Year,CertificateUrl")] Certificate input)
        {
            ValidateCertificate(input);

            if (!ModelState.IsValid)
                return View("CertificateForm", input);

            var certificate = new Certificate();
            CopyFields(certificate, input);
            _context.Certificates.Add(certificate);
            _context.SaveChanges();

            TempData["CertificateSuccess"] = "Sertifika eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult UpdateCertificate(int id)
        {
            var certificate = _context.Certificates.Find(id);

            if (certificate is null)
                return NotFound();

            return View("CertificateForm", certificate);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateCertificate(
            int id, [Bind("Title,Issuer,Year,CertificateUrl")] Certificate input)
        {
            var certificate = _context.Certificates.Find(id);

            if (certificate is null)
                return NotFound();

            ValidateCertificate(input);

            if (!ModelState.IsValid)
            {
                input.CertificateId = id;
                return View("CertificateForm", input);
            }

            CopyFields(certificate, input);
            _context.SaveChanges();

            TempData["CertificateSuccess"] = "Sertifika güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteCertificate(int id)
        {
            var certificate = _context.Certificates.Find(id);

            if (certificate is null)
                return NotFound();

            _context.Certificates.Remove(certificate);
            _context.SaveChanges();

            TempData["CertificateSuccess"] = "Sertifika silindi.";
            return RedirectToAction(nameof(Index));
        }

        private void ValidateCertificate(Certificate input)
        {
            if (string.IsNullOrWhiteSpace(input.Title))
                ModelState.AddModelError(nameof(Certificate.Title), "Sertifika adını gir.");

            if (string.IsNullOrWhiteSpace(input.Issuer))
                ModelState.AddModelError(nameof(Certificate.Issuer), "Sertifikayı veren kurumu gir.");

            if (input.Year < 1900 || input.Year > DateTime.Today.Year)
                ModelState.AddModelError(nameof(Certificate.Year), "1900 ile içinde bulunduğun yıl arasında bir değer gir.");

            var link = input.CertificateUrl?.Trim();

            if (!string.IsNullOrEmpty(link) &&
                (!Uri.TryCreate(link, UriKind.Absolute, out var uri) ||
                 (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp) ||
                 string.IsNullOrEmpty(uri.Host)))
            {
                ModelState.AddModelError(nameof(Certificate.CertificateUrl),
                    "Sertifika bağlantısının başına https:// ekle ve tam adresi gir.");
            }
        }

        private static void CopyFields(Certificate certificate, Certificate input)
        {
            certificate.Title = input.Title.Trim();
            certificate.Issuer = input.Issuer.Trim();
            certificate.Year = input.Year;
            certificate.CertificateUrl = string.IsNullOrWhiteSpace(input.CertificateUrl)
                ? null
                : input.CertificateUrl.Trim();
        }
    }
}