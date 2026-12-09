using QRCoder;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ZXing;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    public class QRController : Controller
    {
        // GET: QR
        public ActionResult QrKodolustur()
        {
            return View();
        }
        [HttpPost]
        public ActionResult QrKodolustur(string kod)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                QRCodeGenerator koduret = new QRCodeGenerator();
                QRCodeGenerator.QRCode karekod = koduret.CreateQrCode(kod, QRCodeGenerator.ECCLevel.Q);
                using (Bitmap resim = karekod.GetGraphic(10))
                {
                    resim.Save(ms, ImageFormat.Png);
                    ViewBag.karekodimage = "data:image/png;base64," + Convert.ToBase64String(ms.ToArray());
                }
            }
            return View();
        }
        //public static string QrKodOlustur(string kargoUrl, string takipKodu, HttpServerUtilityBase Server)
        //{
        //    string folderPath = "/Images/QrKod/";
        //    string imagePath = $"/Images/QrKod/{takipKodu}.png";

        //    if (!Directory.Exists(Server.MapPath(folderPath)))
        //    {
        //        Directory.CreateDirectory(Server.MapPath(folderPath));
        //    }

        //    var barcodeWriter = new BarcodeWriter();
        //    barcodeWriter.Format = BarcodeFormat.QR_CODE;
        //    var result = barcodeWriter.Write(kargoUrl);

        //    string barcodePath = Server.MapPath(imagePath);
        //    var barcodeBitmap = new Bitmap(result);
        //    using (MemoryStream memory = new MemoryStream())
        //    {
        //        using (FileStream fs = new FileStream(barcodePath, FileMode.Create, FileAccess.ReadWrite))
        //        {
        //            barcodeBitmap.Save(memory, ImageFormat.Jpeg);
        //            byte[] bytes = memory.ToArray();
        //            fs.Write(bytes, 0, bytes.Length);
        //        }
        //    }
        //    return imagePath;
        //}
    }
}