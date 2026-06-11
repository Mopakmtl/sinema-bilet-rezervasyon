using Microsoft.AspNetCore.Mvc;
using SinemaBilet.Data;
using SinemaBilet.Models;

namespace SinemaBilet.Controllers
{
    public class KullaniciController : Controller
    {
        private readonly AppDbContext _db;

        public KullaniciController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Kullanici k)
        {
            if (_db.Kullanicilar.Any(x => x.Email == k.Email))
            {
                ModelState.AddModelError("Email", "Bu email zaten kayitli");
                return View(k);
            }

            _db.Kullanicilar.Add(k);
            _db.SaveChanges();
            HttpContext.Session.SetInt32("kullaniciId", k.Id);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string sifre)
        {
            var k = _db.Kullanicilar.FirstOrDefault(x => x.Email == email && x.Sifre == sifre);
            if (k == null)
            {
                ViewBag.Error = "Hatali email veya sifre";
                return View();
            }

            HttpContext.Session.SetInt32("kullaniciId", k.Id);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
