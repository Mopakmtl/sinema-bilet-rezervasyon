using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SinemaBilet.Data;

namespace SinemaBilet.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var filmler = _db.Filmler
                .Include(f => f.Seanslar)
                .ThenInclude(s => s.Salon)
                .Where(f => f.Seanslar.Any(s => s.Tarih >= DateTime.Today))
                .ToList();
            return View(filmler);
        }

        public IActionResult About()
        {
            return View();
        }
    }
}
