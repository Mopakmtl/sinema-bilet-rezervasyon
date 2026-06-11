using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SinemaBilet.Data;
using SinemaBilet.Models;

namespace SinemaBilet.Controllers
{
    public class BiletController : Controller
    {
        private readonly AppDbContext _db;

        public BiletController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult SatinAl(int? filmId)
        {
            var kullaniciId = HttpContext.Session.GetInt32("kullaniciId");
            if (kullaniciId == null) return RedirectToAction("Login", "Kullanici");

            ViewBag.Filmler = _db.Filmler.ToList();

            if (filmId.HasValue)
            {
                var seanslar = _db.Seanslar
                    .Include(s => s.Film)
                    .Include(s => s.Salon)
                    .Where(s => s.FilmId == filmId && s.Tarih >= DateTime.Today)
                    .ToList();

                var satilmisKoltuklar = _db.Biletler
                    .Where(b => seanslar.Select(s => s.Id).Contains(b.SeansId))
                    .Select(b => new { b.SeansId, b.KoltukNo })
                    .ToList();

                ViewBag.SatilmisKoltuklar = satilmisKoltuklar;
                ViewBag.SecilenFilm = filmId;
                return View(seanslar);
            }

            return View(new List<Seans>());
        }

        [HttpPost]
        public IActionResult SatinAl(int seansId, int koltukNo)
        {
            var kullaniciId = HttpContext.Session.GetInt32("kullaniciId");
            if (kullaniciId == null) return RedirectToAction("Login", "Kullanici");

            if (_db.Biletler.Any(b => b.SeansId == seansId && b.KoltukNo == koltukNo))
            {
                TempData["Error"] = "Bu koltuk zaten satilmis!";
                return RedirectToAction("SatinAl", new { filmId = _db.Seanslar.Find(seansId)?.FilmId });
            }

            var bilet = new Bilet
            {
                KullaniciId = kullaniciId.Value,
                SeansId = seansId,
                KoltukNo = koltukNo,
                AlisTarihi = DateTime.Now
            };

            _db.Biletler.Add(bilet);
            _db.SaveChanges();

            TempData["Success"] = $"Bilet basariyla satin alindi! Koltuk No: {koltukNo}";
            return RedirectToAction("MyTickets");
        }

        public IActionResult MyTickets()
        {
            var kullaniciId = HttpContext.Session.GetInt32("kullaniciId");
            if (kullaniciId == null) return RedirectToAction("Login", "Kullanici");

            var biletler = _db.Biletler
                .Include(b => b.Seans)
                .ThenInclude(s => s.Film)
                .Include(b => b.Seans)
                .ThenInclude(s => s.Salon)
                .Where(b => b.KullaniciId == kullaniciId)
                .OrderByDescending(b => b.AlisTarihi)
                .ToList();

            return View(biletler);
        }
    }
}
