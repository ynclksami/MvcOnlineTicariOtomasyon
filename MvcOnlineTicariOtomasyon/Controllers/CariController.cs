using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MvcOnlineTicariOtomasyon.Models.Siniflar;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    public class CariController : Controller
    {
        // GET: Cari
        Context c = new Context();
        public ActionResult Index()
        {
            var degerler = c.Carilers.Where(x => x.Durum == true).ToList();
            return View(degerler);
        }
        [HttpGet]
        public ActionResult CariEkle()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CariEkle(Cariler ca)
        {
            ca.Durum = true;
            c.Carilers.Add(ca);
            c.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult CariSil(int id)
        {
            var car = c.Carilers.Find(id);
            car.Durum = false;
            c.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult CariGetir(int id)
        {
            var cars = c.Carilers.Find(id);
            return View("CariGetir", cars);
        }
        public ActionResult CariGuncelle(Cariler crl)
        {
            if (!ModelState.IsValid)
            {
                return View("CariGetir");
            }
            var caric = c.Carilers.Find(crl.Cariid);
            caric.CariAd = crl.CariAd;
            caric.CariSoyad = crl.CariSoyad;
            caric.CariSehir = crl.CariSehir;
            caric.CariMail = crl.CariMail;
            caric.Durum = crl.Durum;
            c.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult MusteriSatis(int id)
        {
            var degerler = c.SatisHarekets.Where(x => x.Cariid == id).ToList();
            var cars = c.Carilers.Where(x => x.Cariid == id).Select(y => y.CariAd + " " + y.CariSoyad).FirstOrDefault();
            ViewBag.crs = cars;
            return View(degerler);
        }
    }
}