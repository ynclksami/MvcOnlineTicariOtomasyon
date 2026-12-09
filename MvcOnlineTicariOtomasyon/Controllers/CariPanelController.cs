using MvcOnlineTicariOtomasyon.Models.Siniflar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    public class CariPanelController : Controller
    {
        // GET: CariPanel
        Context c = new Context();
        [Authorize]
        public ActionResult Index()
        {
            var mail = (string)Session["CariMail"];
            var degerler = c.Mesajlars.Where(x => x.Alici == mail).ToList();
            ViewBag.m = mail;
            var mailid = c.Carilers.Where(x => x.CariMail == mail).Select(y => y.Cariid).FirstOrDefault();
            ViewBag.mid = mailid;
            var toplamsatis = c.SatisHarekets.Where(x => x.Cariid == mailid).Count();
            ViewBag.toplamsatis = toplamsatis;
            var toplamtutar = c.SatisHarekets.Where(x => x.Cariid == mailid).Sum(y => y.ToplamTutar);
            ViewBag.toplamtutar = toplamtutar;
            var toplamurun = c.SatisHarekets.Where(x => x.Cariid == mailid).Sum(y => y.Adet);
            ViewBag.toplamurun = toplamurun;
            var adsoyad = c.Carilers.Where(x => x.CariMail == mail).Select(y => y.CariAd + " " + y.CariSoyad).FirstOrDefault();
            ViewBag.adsoyad = adsoyad;
            return View(degerler);
        }
        public ActionResult Siparislerim()
        {
            var mail = (string)Session["CariMail"];
            var id = c.Carilers.Where(x => x.CariMail == mail.ToString()).Select(y => y.Cariid).FirstOrDefault();
            var degerler = c.SatisHarekets.Where(x => x.Cariid == id).ToList();
            return View(degerler);
        }
        public ActionResult GelenMesajlar()
        {
            var UserMail = (string)Session["CariMail"];

            var Users = c.Carilers.Where(x => x.CariMail == UserMail).FirstOrDefault();

            var Message = c.Mesajlars.Where(x => x.Alici == UserMail && x.Durum == true).OrderByDescending(x => x.MesajID).ToList();

            return View(Message);
        }
        public ActionResult GidenMesajlar()
        {
            var UserMail = (string)Session["CariMail"];
            var Users = c.Carilers.Where(x => x.CariMail == UserMail).FirstOrDefault();
       
            var Message = c.Mesajlars.Where(x => x.Gonderici == UserMail && x.Durum == true).OrderByDescending(x => x.MesajID).ToList();
            return View(Message);
        }
        public ActionResult MesajDetay(int id)
        {
            var UserMail = (string)Session["CariMail"];

            var Users = c.Carilers.Where(x => x.CariMail == UserMail).FirstOrDefault();

            var MessageDetails = c.Mesajlars.Where(x => x.MesajID == id).ToList();
            return View(MessageDetails);
        }
        [HttpGet]
        public ActionResult YeniMesaj()
        {
            var UserMail = (string)Session["UserMail"];

            var Users = c.Carilers.Where(x => x.CariMail == UserMail).FirstOrDefault();

            return View();
        }
        [HttpPost]
        public ActionResult YeniMesaj(Mesajlar mesajlar)
        {
            var UserMail = (string)Session["CariMail"];

            mesajlar.Tarih = DateTime.Parse(DateTime.Now.ToShortDateString());
            mesajlar.Gonderici = UserMail;
            mesajlar.Durum = true;
            c.Mesajlars.Add(mesajlar);
            c.SaveChanges();
            return RedirectToAction("GelenMesajlar");
        }
        public PartialViewResult Labels()
        {
            var UserMail = (string)Session["CariMail"];

            var onemlimesaj = c.Mesajlars.Count(x => x.Alici == UserMail && x.Etiket == "Important" || x.Gonderici == UserMail && x.Etiket == "Important").ToString();
            ViewBag.ImportantMessage = onemlimesaj;
            var promosyon = c.Mesajlars.Count(x => x.Alici == UserMail && x.Etiket == "Promotions" || x.Gonderici == UserMail && x.Etiket == "Promotions").ToString();
            ViewBag.PromotionsMessage = promosyon;
            var sosyal = c.Mesajlars.Count(x => x.Alici == UserMail && x.Etiket == "Social" || x.Gonderici == UserMail && x.Etiket == "Social").ToString();
            ViewBag.SocialMessage = sosyal;
            var etiketsiz = c.Mesajlars.Count(x => x.Alici == UserMail && x.Etiket == null  || x.Gonderici == UserMail && x.Etiket == null).ToString();
            ViewBag.NeMessage = etiketsiz;

            return PartialView();
        }
        public PartialViewResult Folders()
        {
            var UserMail = (string)Session["CariMail"];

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
            var UserMail = (string)Session["CariMail"];

            var Users = c.Carilers.Where(x => x.CariMail == UserMail).FirstOrDefault();

            var Message = c.Mesajlars.Where(x => x.Gonderici == UserMail && x.Durum == false || x.Alici == UserMail && x.Durum == false).OrderByDescending(x => x.MesajID).ToList();
            return View(Message);
        }
        public ActionResult MesajSil(int id)
        {
            var MessageTrash = c.Mesajlars.Find(id);
            c.Mesajlars.Remove(MessageTrash);
            c.SaveChanges();
            return RedirectToAction("GelenMesajlar");
        }
        public ActionResult MesajSilinenler(int id)
        {
            var MessageTrash = c.Mesajlars.Find(id);
            MessageTrash.Durum = false;
            c.SaveChanges();
            return RedirectToAction("GelenMesajlar");
        }
        public ActionResult KargoTakip(string p)
        {
            var k = from x in c.KargoDetays select x;
            k = k.Where(y => y.TakipKodu.Contains(p));
            return View(k.ToList());
        }
        public ActionResult CariKargoTakip(string id)
        {
            var deger = c.kargoTakips.Where(x => x.TakipKodu == id).ToList();
            return View(deger);
        }
        public ActionResult LogOut()
        {
            FormsAuthentication.SignOut();
            Session.Abandon();
            return RedirectToAction("Index", "Login");
        }
        public PartialViewResult Partial1()
        {
            var mail = (string)Session["CariMail"];
            var id = c.Carilers.Where(x => x.CariMail == mail).Select(y => y.Cariid).FirstOrDefault();
            var caribul = c.Carilers.Find(id);
            return PartialView("Partial1", caribul);

        }
        public PartialViewResult Partial2()
        {
            var veriler = c.Mesajlars.Where(x => x.Gonderici == "admin").ToList();
            return PartialView(veriler);
        }
        public ActionResult CariBilgiGuncelle(Cariler cr)
        {
            var cari = c.Carilers.Find(cr.Cariid);
            cari.CariAd = cr.CariAd;
            cari.CariSoyad = cr.CariSoyad;
            cari.CariSifre = cr.CariSifre;
            c.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}