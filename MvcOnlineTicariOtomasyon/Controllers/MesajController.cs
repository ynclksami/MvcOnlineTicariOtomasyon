using MvcOnlineTicariOtomasyon.Models.Siniflar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    public class MesajController : Controller
    {
        // GET: Mesaj
        Context c = new Context();
        public ActionResult Sender()
        {
            var UserMail = (string)Session["KullaniciAd"];

            var Users = c.Admins.Where(x => x.KullaniciAd == UserMail).FirstOrDefault();

            var Message = c.Mesajlars.Where(x => x.Alici == UserMail && x.Durum == true).OrderByDescending(x => x.MesajID).ToList();

            return View(Message);
        }
        public ActionResult GidenMesajlar()
        {
            var UserMail = (string)Session["KullaniciAd"];
            var Users = c.Admins.Where(x => x.KullaniciAd == UserMail).FirstOrDefault();

            var Message = c.Mesajlars.Where(x => x.Gonderici == UserMail && x.Durum == true).OrderByDescending(x => x.MesajID).ToList();
            return View(Message);
        }
        public ActionResult MesajDetay(int id)
        {
            var UserMail = (string)Session["KullaniciAd"];

            var Users = c.Admins.Where(x => x.KullaniciAd == UserMail).FirstOrDefault();

            var MessageDetails = c.Mesajlars.Where(x => x.MesajID == id).ToList();
            return View(MessageDetails);
        }
        [HttpGet]
        public ActionResult YeniMesaj()
        {
            var UserMail = (string)Session["KullaniciAd"];

            var Users = c.Admins.Where(x => x.KullaniciAd == UserMail).FirstOrDefault();

            return View();
        }
        [HttpPost]
        public ActionResult YeniMesaj(Mesajlar mesajlar)
        {
            var UserMail = (string)Session["KullaniciAd"];

            mesajlar.Tarih = DateTime.Parse(DateTime.Now.ToShortDateString());
            mesajlar.Gonderici = UserMail;
            mesajlar.Durum = true;
            c.Mesajlars.Add(mesajlar);
            c.SaveChanges();
            return RedirectToAction("Sender");
        }
        public PartialViewResult Labels()
        {
            var UserMail = (string)Session["KullaniciAd"];

            var onemlimesaj = c.Mesajlars.Count(x => x.Alici == UserMail && x.Etiket == "Important" || x.Gonderici == UserMail && x.Etiket == "Important").ToString();
            ViewBag.ImportantMessage = onemlimesaj;
            var promosyon = c.Mesajlars.Count(x => x.Alici == UserMail && x.Etiket == "Promotions" || x.Gonderici == UserMail && x.Etiket == "Promotions").ToString();
            ViewBag.PromotionsMessage = promosyon;
            var sosyal = c.Mesajlars.Count(x => x.Alici == UserMail && x.Etiket == "Social" || x.Gonderici == UserMail && x.Etiket == "Social").ToString();
            ViewBag.SocialMessage = sosyal;
            var etiketsiz = c.Mesajlars.Count(x => x.Alici == UserMail && x.Etiket == null || x.Gonderici == UserMail && x.Etiket == null).ToString();
            ViewBag.NeMessage = etiketsiz;

            return PartialView();
        }
        public PartialViewResult Folders()
        {
            var UserMail = (string)Session["KullaniciAd"];

            var alici = c.Mesajlars.Count(x => x.Alici == UserMail && x.Durum == true).ToString();
            ViewBag.BuyerMessage = alici;
            var gonderen = c.Mesajlars.Count(x => x.Gonderici == UserMail && x.Durum == true).ToString();
            ViewBag.SenderMessage = gonderen;
            var cop = c.Mesajlars.Count(x => x.Gonderici == UserMail && x.Durum == false || x.Alici == UserMail && x.Durum == false).ToString();
            ViewBag.TrashMessage = cop;

            return PartialView();
        }
        public ActionResult MesajSilinenlerListesi()
        {
            var UserMail = (string)Session["KullaniciAd"];

            var Users = c.Admins.Where(x => x.KullaniciAd == UserMail).FirstOrDefault();

            var Message = c.Mesajlars.Where(x => x.Gonderici == UserMail && x.Durum == false || x.Alici == UserMail && x.Durum == false).OrderByDescending(x => x.MesajID).ToList();
            return View(Message);
        }
        public ActionResult MesajSil(int id)
        {
            var MessageTrash = c.Mesajlars.Find(id);
            c.Mesajlars.Remove(MessageTrash);
            c.SaveChanges();
            return RedirectToAction("Sender");
        }
        public ActionResult MesajSilinenler(int id)
        {
            var MessageTrash = c.Mesajlars.Find(id);
            MessageTrash.Durum = false;
            c.SaveChanges();
            return RedirectToAction("Sender");
        }
    }
}