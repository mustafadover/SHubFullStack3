using Microsoft.AspNetCore.Mvc;
using NetCoreMVCEgitimi.Models;

namespace NetCoreMVCEgitimi.Controllers
{
    public class MVC04ModelBindingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult KullaniciDetay()
        {
            var kullanici = new Kullanici()
            {
                Ad = "Mustafa",
                Soyad = "Döver",
                Email = "mustafa@dover.co",
                KullaniciAdi = "mustafa",
                Sifre = "123"
            };
            return View(kullanici); // kullanici nesnesini bu şekilde sayfaya model verisi olarak gönderiyoruz yoksa hata veriyor.
        }
        [HttpPost] // post olunca çalış
        public IActionResult KullaniciDetay(Kullanici kullanici)
        {
            // burada ekrandan gelen kullanici nesnesini db ye kaydedebiliriz.
            return View(kullanici); // kullanici nesnesini bu şekilde sayfaya model verisi olarak gönderiyoruz yoksa hata veriyor.
        }

        public ActionResult AdresDetay()
        {
            var model = new Adres() { Ilce = "Merkez", Sehir = "Nevşehir", AcikAdres = "Güzelyurt Mh. 209 Sk. no: 2 D:2" };
            return View(model);
        }
        [HttpPost]
        public ActionResult AdresDetay(Adres adres)
        {            
            // işlemler yapılır
            return View(adres);
        }
        public IActionResult KullaniciAdresDetay()
        {
            var kullanici = new Kullanici()
            {
                Ad = "Mustafa",
                Soyad = "Döver",
                Email = "mustafa@dover.co",
                KullaniciAdi = "mustafa",
                Sifre = "123"
            };
            var model = new UyeSayfasiViewModel
            {
                Kullanici = kullanici,
                Adres = new Adres() { Ilce = "Merkez", Sehir = "Nevşehir", AcikAdres = "Güzelyurt Mh. 209 Sk. no: 2 D:2" }
            };
            return View(model); 
        }
    }
}
