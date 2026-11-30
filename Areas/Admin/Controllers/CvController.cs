using Microsoft.AspNetCore.Mvc;
using System.Text;

/*CV (PDF) dosyasını güncellemeye yarayan bir controller. Admin bir PDF yükler,
 * kod da onu doğrulayıp sabit bir isimle sunucuya kaydeder; eski CV'nin yerine geçer.*/

namespace MyAcademy_PortfolioProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CvController : Controller
    {
        private const string CvFileName = "zeynep_halil_cv.pdf";
        private readonly IWebHostEnvironment _environment;

        /*CvFileName: Yüklenen dosya ne isimle yüklenirse yüklensin, sunucuda hep bu isimle saklanır. 
        Böylece sitedeki CV indirme bağlantısı hiç değişmez.
        IWebHostEnvironment: Sunucudaki klasör yollarına erişmek için kullanılır (özellikle wwwroot). 
        Constructor'da dependency injection ile gelir.*/

        public CvController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        //[ValidateAntiForgeryToken] CSRF saldırılarına karşı koruma sağlar
        public async Task<IActionResult> Index(IFormFile? cvFile)
        {
            if (cvFile is null || cvFile.Length == 0)
            {
                ModelState.AddModelError("", "Lütfen bir dosya seçin.");
                return View();
            }

            if (!await IsPdfAsync(cvFile)) //PDF mi? IsPdfAsync ile kontrol eder; değilse hata verir.
            {
                ModelState.AddModelError("", "Lütfen PDF biçiminde bir dosya seçin.");
                return View();
            }

            var cvFolder = Path.Combine(_environment.WebRootPath, "cv");
            Directory.CreateDirectory(cvFolder);

            var cvPath = Path.Combine(cvFolder, CvFileName);
            var tempPath = Path.Combine(cvFolder, Path.GetRandomFileName());

            try
            {
                await using (var stream = new FileStream(tempPath, FileMode.CreateNew))
                {
                    await cvFile.CopyToAsync(stream);
                }

                System.IO.File.Move(tempPath, cvPath, overwrite: true);
            }
            finally
            {
                System.IO.File.Delete(tempPath);
            }

            TempData["SuccessMessage"] = "CV başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        private static async Task<bool> IsPdfAsync(IFormFile file) 
        {
            var extension = Path.GetExtension(file.FileName);

            if (!string.Equals(extension, ".pdf", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            // PDF dosyalarının ilk beş karakteri %PDF- şeklindedir.
            var header = new byte[5];

            if (file.Length < header.Length)
            {
                return false;
            }

            using var stream = file.OpenReadStream();
            await stream.ReadExactlyAsync(header);

            return Encoding.ASCII.GetString(header) == "%PDF-";
        }
    }
}