using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();
builder.Services.AddMvc();

// --- GÜVENLİK DUVARI: Cookie Authentication ---
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "AhlatciWebApp.Auth";
        options.LoginPath = "/Giris"; // Yetkisiz kullanıcılar Giriş sayfasına yönlendirilecek
        options.AccessDeniedPath = "/hata"; // Yetersiz rolü olanlar Hata sayfasına düşecek
        options.ExpireTimeSpan = TimeSpan.FromHours(8); // Oturum 8 saat sürecek
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

using (var scope = app.Services.CreateScope())
{
    var context = new ahlatciapp.Context.AhlContext();
    var adminUser = context.Personel.FirstOrDefault(p => p.PrAdı == "admin");
    if (adminUser == null)
    {
        context.Personel.Add(new ahlatciapp.Models.Personel { PrAdı = "admin", PrSifre = "1234", Role = "Admin" });
        context.SaveChanges();
    }
    else if (adminUser.Role != "Admin") 
    {
        // Önceden "Personel" rolüyle kaydedilmişse Admin'e çekelim
        adminUser.Role = "Admin";
        context.SaveChanges();
    }
}


app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
