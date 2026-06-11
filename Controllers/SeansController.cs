using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SinemaBilet.Data;
using SinemaBilet.Models;

namespace SinemaBilet.Controllers
{
    public class SeansController : Controller
    {
        private readonly AppDbContext _db;

        public SeansController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index(int? filmId)
        {
            var query = _db.Seanslar
                .Include(s => s.Film)
                .Include(s => s.Salon)
                .AsQueryable();

            if (filmId.HasValue)
                query = query.Where(s => s.FilmId == filmId);

            ViewBag.Filmler = _db.Filmler.ToList();
            return View(query.OrderBy(s => s.Tarih).ThenBy(s => s.BaslangicSaati).ToList());
        }

        public IActionResult Create()
        {
            ViewBag.Filmler = _db.Filmler.ToList();
            ViewBag.Salonlar = _db.Salonlar.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Seans s)
        {
            _db.Seanslar.Add(s);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var s = _db.Seanslar.Find(id);
            if (s == null) return NotFound();
            ViewBag.Filmler = _db.Filmler.ToList();
            ViewBag.Salonlar = _db.Salonlar.ToList();
            return View(s);
        }

        [HttpPost]
        public IActionResult Edit(Seans s)
        {
            _db.Seanslar.Update(s);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var s = _db.Seanslar.Find(id);
            if (s != null)
            {
                _db.Seanslar.Remove(s);
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
