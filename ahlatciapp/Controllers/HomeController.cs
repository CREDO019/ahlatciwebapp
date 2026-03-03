using ahlatciapp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net.Http;
using Newtonsoft.Json;
using System.IO;
using System;
using ahlatciapp.Data;
using ahlatciapp.Context;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using ahlatciapp.Models.ViewModel;
using Microsoft.EntityFrameworkCore.Metadata;

using System.Text.Json.Serialization;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace ahlatciapp.Controllers
{
	public class HomeController : Controller
	{
		public DataGet dataget { get; set; }
		public AhlContext context { get; set; }
        public HomeController(IWebHostEnvironment webHostEnvironment)
        {
			dataget= new DataGet(webHostEnvironment);
			context = new AhlContext();

        }


        [Route("/")]
		public IActionResult Index()
		{
			return View();
		}
		[Route("hata")]
		public IActionResult Hata()
		{
			return View();
		}
        [Route("hakkimizda")]
		public IActionResult About()
		{
			return View();
		}

		[Route("hizmetler")]
		public IActionResult Hizmetler()
		{
			return View();
		}

		[Route("borcsorgulama")]
		public IActionResult BorcSorgulama()
		{
			return View();
		}
       
		[Route("Giris")]
		public IActionResult Giris()
		{
			return View();
		}
        [Route("ÖdemeSayfası")]
        public IActionResult ÖdemeSayfası()
        {

            return başarılı();
        }
        [Route("Başarılı")]
        public IActionResult başarılı()
        {
            return View();
        }

        [Route("adres")]
		public IActionResult Adres()
		{
			return View();
		}
        [Route("Kbasarili")]
        public IActionResult kbasarili()
        {
            return View();
        }
        [Authorize(Roles = "Admin,Personel")] // <-- Güvenlik Duvarı
        [Route("KayitForm")]
		public async Task<IActionResult> KayitForm()
		{
			MainModel model = new MainModel();
			model.Ulkeler = dataget.countries();
			model.cities = dataget.cities();
			

			return View(model);
		}

        [Authorize(Roles = "Admin,Personel")] // <-- Güvenlik Duvarı
		[HttpPost]
		public async Task<IActionResult> Kayit(MainModel model)
		{
			bool result =dataget.saveImage(model);
			
			var saveUser= await context.AboneBilgi.AddAsync(new AboneKsBilgi
			{
				Ad = model.Abone.Ad,
				SoyAd = model.Abone.SoyAd,
				Cinsiyet = model.Abone.Cinsiyet,
				AnneKizlik = model.Abone.AnneKizlik,
				Sehir = model.Abone.Sehir,
				DoyTarihi = model.Abone.DoyTarihi,
				Meslek = model.Abone.Meslek,
				Uyruk = model.Abone.Uyruk,
				SağlıkDurum = model.Abone.SağlıkDurum,
				TcNo = model.Abone.TcNo,
				Tel = model.Abone.Tel,
				KmlFoto = model.Abone.KmlFoto?.FileName,
				KullaniciSifre = model.Abone.KullaniciSifre // Sisteme girmesi için eklendi
			});

			await context.SaveChangesAsync();

			await context.AboneAdres.AddAsync(new AboneAdres
			{
				Bina = model.Adres.Bina,
				CaddeSok = model.Adres.CaddeSok,
				Daire= model.Adres.Daire,
				Mahalle = model.Adres.Mahalle,
				İl = model.Adres.İl,
				İlce= model.Adres.İlce,
				AboneKsBilgiId = saveUser.Entity.Id
			});

            await context.SaveChangesAsync();


            return RedirectToAction("kbasarili", "Home");
           
		}


        [HttpPost]
        public async Task<IActionResult> borcSorgula([FromBody] BorcSorgulaViewModel model)
        {
            var selectedUser = await context.AboneBilgi.Include(item => item.faturalar).FirstOrDefaultAsync(item => item.TcNo == model.TcNo);

            if (selectedUser != null)
            {
                var options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve // Referansları koruyarak döngüleri kır
                };

                string userJson = System.Text.Json.JsonSerializer.Serialize(selectedUser, options);

                return Content(userJson, "application/json");
            }

            return Content(""); // Hata durumu için view'i döndür
        }



		[HttpPost]
		public async Task<IActionResult> login(LoginViewModel model)
		{
			// Personel veya Admin Girişi Kontrolü
			var response = await context.Personel.FirstOrDefaultAsync(item => item.PrAdı == model.UserName);

			if (response != null && response.PrSifre == model.Password)
			{
                // Çerez (Cookie) Bazlı Kimlik Başlatma Verileri
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, response.PrAdı),
                    new Claim(ClaimTypes.Role, response.Role), // Admin veya Personel
                    new Claim("UserId", response.Id.ToString())
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity));

				if (response.Role == "Admin")
				{
					return RedirectToAction("AdminPanel");
				}

				return RedirectToAction("PersonelPanel");
			}

			TempData["ErrorMessage"] = "Kullanıcı adı veya şifre hatalı!";
			return RedirectToAction("Giris", "Home");
        }

        [HttpGet("CikisYap")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        // --- PANELLER VE YETKİ KONTROLLÜ ROUTE'LAR ---

        [Authorize(Roles = "Admin")]
        [HttpGet("AdminPanel")]
        public IActionResult AdminPanel()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("PersonelKayit")]
        public IActionResult PersonelKayit()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("PersonelEkle")]
        public async Task<IActionResult> PersonelEkle(Personel personel)
        {
            // Default Personel yetkisi eziyoruz (Admin Formdan eklerken Personel rolünde olur genelde, dilerse Role dropdown yapılabilir ama biz standart personel olarak ekleyelim)
            personel.Role = "Personel"; 
            
            var existing = await context.Personel.FirstOrDefaultAsync(p => p.PrTcNo == personel.PrTcNo || p.PrAdı == personel.PrAdı);
            if(existing != null)
            {
                TempData["ErrorMessage"] = "Hata: Bu TC kimlik numarasına veya kullanıcı adına ait başka bir personel zaten var!";
                return RedirectToAction("PersonelKayit");
            }

            await context.Personel.AddAsync(personel);
            await context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Sistem Bilgisi: {personel.PrAdı} {personel.PrSoyAdı} isimli çalışan (Personel) sisteme başarıyla kaydedildi.";
            return RedirectToAction("AdminPanel", "Home");
        }

        [Authorize(Roles = "Admin,Personel")]
        [HttpGet("PersonelPanel")]
        public IActionResult PersonelPanel()
        {
            return View();
        }

        [Authorize(Roles = "Musteri")]
        [HttpGet("KullaniciPanel")]
        public IActionResult KullaniciPanel()
        {
            return View();
        }

		[HttpGet("borcsorgu")]
        public async Task<IActionResult> borcGetir([FromQuery] string tcno)
        {
            var abone = await context.AboneBilgi.FirstOrDefaultAsync(item => item.TcNo == tcno);
            var aboneId = abone.Id;

            var faturalar = await context.Faturalar
                .Where(item => item.AboneKsBilgiId == aboneId)
                .Select(fatura => new
                {
                    fatura.Id,
                    fatura.M3,
                    fatura.Fiyat
                })
                .ToListAsync();

            return Ok(faturalar);
        } 

        [Authorize(Roles = "Admin,Personel")]
        [HttpGet("FaturaGiris")]
        public IActionResult FaturaGiris()
        {
            return View();
        }

        [Authorize(Roles = "Admin,Personel")]
        [HttpPost("FaturaKaydet")]
        public async Task<IActionResult> FaturaKaydet(string tcNo, Fatura faturaModel)
        {
            // İlgili müşteriyi TC numarasından arıyoruz.
            var abone = await context.AboneBilgi.FirstOrDefaultAsync(x => x.TcNo == tcNo);

            if(abone == null)
            {
                TempData["ErrorMessage"] = "Hata: Girilen TC Kimlik numarasına ait bir abone (müşteri) bulunamadı. Lütfen önce kaydını oluşturun.";
                return View("FaturaGiris", faturaModel);
            }

            // Faturayı eşleştirip kaydetme
            var yeniFatura = new Fatura
            {
                M3 = faturaModel.M3,
                Fiyat = faturaModel.Fiyat,
                FaturaKesimTarih = faturaModel.FaturaKesimTarih ?? DateTime.Now,
                AboneKsBilgiId = abone.Id
            };

            await context.Faturalar.AddAsync(yeniFatura);
            await context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Başarılı: {abone.Ad} {abone.SoyAd} isimli aboneye {faturaModel.Fiyat} ₺ değerindeki fatura başarıyla eklendi.";
            
            // İşlem bitince formu temizlemek için boş view'a dön
            return RedirectToAction("FaturaGiris");
        }

        // --- ABONE (MÜŞTERİ) GİRİŞ İŞLEMLERİ ---
        [HttpGet("KullaniciGiris")]
        public IActionResult KullaniciGiris()
        {
            return View();
        }

        [HttpPost("KullaniciGirisIzni")]
        public async Task<IActionResult> KullaniciGirisIzni(string tcNo, string sifre)
        {
            var abone = await context.AboneBilgi.FirstOrDefaultAsync(item => item.TcNo == tcNo && item.KullaniciSifre == sifre);

            if (abone != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, abone.Ad + " " + abone.SoyAd),
                    new Claim(ClaimTypes.Role, "Musteri"),
                    new Claim("KullaniciTc", abone.TcNo),
                    new Claim("AboneId", abone.Id.ToString())
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity));

                return RedirectToAction("KullaniciPanel");
            }

            TempData["ErrorMessage"] = "TC Kimlik No veya Şifre hatalı!";
            return RedirectToAction("KullaniciGiris");
        }

    }
}