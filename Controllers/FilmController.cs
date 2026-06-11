using Microsoft.AspNetCore.Mvc;
using SinemaBilet.Data;
using SinemaBilet.Models;

namespace SinemaBilet.Controllers
{
    public class FilmController : Controller
    {
        private readonly AppDbContext _db;

        public FilmController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View(_db.Filmler.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Film f)
        {
            _db.Filmler.Add(f);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var f = _db.Filmler.Find(id);
            if (f == null) return NotFound();
            return View(f);
        }

        [HttpPost]
        public IActionResult Edit(Film f)
        {
            _db.Filmler.Update(f);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var f = _db.Filmler.Find(id);
            if (f != null)
            {
                _db.Filmler.Remove(f);
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
