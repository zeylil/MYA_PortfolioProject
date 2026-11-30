using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAcademy_PortfolioProject.Context;
using MyAcademy_PortfolioProject.Entities;

namespace MyAcademy_PortfolioProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MessageController : Controller
    {
        private readonly PortfolioContext _context;

        public MessageController(PortfolioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult MessageList(string? search, string? status, string? sort,DateTime? fromDate, DateTime? toDate)
        {
            var messages = _context.Messages.AsNoTracking();
            //“Mesajları getir. Getirdiğin mesajlarda sonradan yaptığım değişiklikleri takip etme.”

            // Sayaçlar, filtrelerden bağımsız olarak tüm gelen kutusunu gösterir.
            ViewBag.TotalCount = messages.Count();
            ViewBag.ReadCount = messages.Count(x => x.IsRead);
            ViewBag.UnreadCount = ViewBag.TotalCount - ViewBag.ReadCount;

            var query = messages;

            search = search?.Trim(); //Trim() metnin başındaki ve sonundaki boşlukları temizler
            if (!string.IsNullOrWhiteSpace(search))  //null veya boş değilse çalış
            {
                query = query.Where(x =>
                    x.Subject.Contains(search) || x.Email.Contains(search));
            }

            if (status == "unread")
                query = query.Where(x => !x.IsRead);
            else if (status == "read")
                query = query.Where(x => x.IsRead);

            if (fromDate.HasValue)
            {
                var firstDay = fromDate.Value.Date;
                query = query.Where(x => x.SendDate >= firstDay);
            }

            if (toDate.HasValue)
            {
                var lastDay = toDate.Value.Date;
                query = query.Where(x => x.SendDate.Date <= lastDay);
            }

            ViewBag.Search = search;
            ViewBag.Status = status is "read" or "unread" ? status : "all";
            ViewBag.Sort = sort == "oldest" ? "oldest" : "newest";
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

            var sortedMessages = sort == "oldest"
                ? query.OrderBy(x => x.SendDate).ThenBy(x => x.MessageId)
                : query.OrderByDescending(x => x.SendDate)
                       .ThenByDescending(x => x.MessageId);

            return View(sortedMessages.ToList());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult OpenMessage(int id)
        {
            var message = _context.Messages.Find(id);

            if (message == null)
                return NotFound();

            if (!message.IsRead)
            {
                message.IsRead = true;
                _context.SaveChanges();
            }

            return Json(new
            {
                sender = message.NameSurname,
                email = message.Email,
                subject = message.Subject,
                body = message.MessageDetail,
                sentAt = message.SendDate.ToString("dd MMM yyyy HH:mm"),
                readCount = _context.Messages.Count(x => x.IsRead),
                unreadCount = _context.Messages.Count(x => !x.IsRead)
            });
        }

        [HttpPost]
        public IActionResult DeleteMessage(int id)
        {
            var message = _context.Messages.Find(id);
            if (message == null)
                return NotFound();

            _context.Messages.Remove(message);
            _context.SaveChanges();

            return RedirectToAction(nameof(MessageList));
        }
        public IActionResult CreateMessage()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateMessage(Message message)
        {
            message.SendDate = DateTime.Now;
            message.IsRead = false;
            _context.Messages.Add(message);
            _context.SaveChanges();
            return RedirectToAction("MessageList");
        }
        [HttpGet]
        public IActionResult MessageDetail(int id)
        {
            var message = _context.Messages.Find(id);

            if (message == null)
                return NotFound();

            return View(message);
        }
    }
}
