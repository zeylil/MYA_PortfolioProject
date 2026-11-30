using Microsoft.AspNetCore.Mvc;
using MyAcademy_PortfolioProject.Context;
using MyAcademy_PortfolioProject.Entities;
using MyAcademy_PortfolioProject.Models;

namespace MyAcademy_PortfolioProject.Controllers
{
    public class DefaultController : Controller
    {
        public readonly PortfolioContext _context;

        public DefaultController(PortfolioContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        
        public IActionResult SendContactMessage(ContactMessageInput input)
        {
            if (!ModelState.IsValid)
            {
                TempData["ContactError"] = string.Join(" ", ModelState.Values
                    .SelectMany(value => value.Errors)
                    .Select(error => error.ErrorMessage));

                return RedirectToAction("Index", "Default", null, "contact");
            }

            var message = new Message
            {
                NameSurname = input.NameSurname.Trim(), //Kullanıcıların form kutularına yanlışlıkla eklediği baş/son boşlukları veritabanına
                Email = input.Email.Trim(),//kaydetmeden veya karşılaştırma yapmadan önce temizlemek için kullanılır:
                Subject = input.Subject.Trim(),
                MessageDetail = input.MessageDetail,
                SendDate = DateTime.Now,
                IsRead = false
            };

            _context.Messages.Add(message);
            _context.SaveChanges();

            TempData["ContactSuccess"] = "Mesajınız başarıyla iletildi.";

            return RedirectToAction("Index", "Default", null, "contact");
        }
    }
}
