using Microsoft.AspNetCore.Mvc;
using SinemaBilet.Data;
using SinemaBilet.Models;

namespace SinemaBilet.Controllers
{
    public class SalonController : Controller
    {
        private readonly AppDbContext _db;

        public SalonController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View(_db.Salonlar.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Salon s)
        {
            _db.Salonlar.Add(s);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var s = _db.Salonlar.Find(id);
            if (s == null) return NotFound();
            return View(s);
        }

        [HttpPost]
        public IActionResult Edit(Salon s)
        {
            _db.Salonlar.Update(s);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var s = _db.Salonlar.Find(id);
            if (s != null)
            {
                _db.Salonlar.Remove(s);
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
