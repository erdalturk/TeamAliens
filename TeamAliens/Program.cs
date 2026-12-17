using Microsoft.EntityFrameworkCore;
using TeamAliens.Data;
using TeamAliens.Interfaces;
using TeamAliens.Models;
using TeamAliens.Services;

namespace TeamAliens
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(60); // oturum süresini 60 dakika yaptýk
            });

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<TeamAliens.Data.SpaceContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Servis Tanýmlamasý (Dependency Injection)
            builder.Services.AddScoped<IAstronautService, AstronautService>();
            builder.Services.AddScoped<ISystemLogService, SystemLogService>();
            builder.Services.AddScoped<IAccountService, AccountService>();
            builder.Services.AddScoped<ICaptainService, CaptainService>();
            builder.Services.AddScoped<ITeamService, TeamService>();
            builder.Services.AddScoped<IMissionService, MissionService>();
            builder.Services.AddScoped<ISpaceAcademyService, SpaceAcademyService>();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", builder =>
                    builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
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

            app.UseSession();

            app.UseCors("AllowAll");

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}



//Home
//---------
//Index - kaptan da astronot da buraya girebilsin
//__________________________

//Account
//------------------
//* login - her iki rol de bu ekraný görebilmeli.
//* register - her iki rol de bu ekraný görebilmeli.
//* settings - her iki rol de eriþebilsin çünkü kendi hesap silme iþlemleri falan var içinde.
//* verifycaptain - buraya kaptanlar giremesin. kaptanlarýn tekrardan kaptanlýklarýný doðrulatmaya ihtihyacý yok.
//____________________________________
//Team
//------------
//*MyFleet - bu ekrana sadece kaptan girebilir.
//*Create - yalnýzca kaptan eriþebilmeli
//*TeamDetails - sadece kaptan eriþebilmeli.
//*ChooseAstronaut - sadece kaptan eriþebilmeli.
//__________________________________
//Mission
//--------------
//*Index - bu sayfa da yalnýzca kaptanlara görünmeli.
//*Create - sadece kaptanlar eriþebilmeli.
//__________________________________________
//Astronaut
//---------------
//*MyProfile - sadece astronotlar için  my profile sayfasý var bu yüzden yalnýzca astronotlar eriþebilmeli.
//*Create - register sonrasý yönleniyor yani bir daha o sayfaya gitmenin anlamý yok. login sonrasý eriþimi herkese kýsýtlayabiliriz.
//*EditProfile - sadece astronotlar eriþebilmeli.
//________________________________________________________
//Captain
//------------------
//*Create - register sonrasý verify captain ekranýndan sonra geliyor. yine loginden sonra herkese eriþim kýsýtý getirebiliriz.
//*Edit - astronotlarýn bu sayfaya giriþ yetkisi olmayacak. sadaece kaptanlar.
//________________________________________________________________
//SpaceAcademy
//--------------------
//*AbilityTest - yalnýzca astronotlar eriþecek.
//*RankTest - yalnýzca kaptanlar eriþecek.
//______________________________________________________________________


//----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------



//þöyle bir durum var: astronotlarým zaten sisteme kendisi kaydoluyordu kaptanýn astronotlarý sisteme eklemek veya çýkarmak gibi bir yyetkisi yok. ancak takýmlarýna ekleyip çýkarabilirler. 

//ben þimdi yapmak istediklerimi fotoðraflarla beraber anlatacaðým sen ona göre bir yol haritasý çizerek beni yönlendir.

//1 - ilk görselde team ýnfo sayfasý açýk ama denemek için kaptana ikinci takýmý kurdurmuþtum o gözükmüyor bu yüzden orada önce kaptanýn takýmlarý listelenmeli. Kaptanlar buradaki listeden takýmlarý isterse silebilmeli ve create your team butonu da buraya taþýnmalý. Buradan kaptan bir takýma týklayýnca o takýma ait detaylar þu anki ekrandaki gibi karþýmýza çýkmalý ve astronot takýmdan silme iþlemi yapýlabilmeli ki zaten dismiss butonu þu an yapýyor bunu.

//2 - Ýkinci görselde mürettebat seçimi ekraný var burada iki yöntem kullanabiliriz. Takýmlarý listeleyip mürettebat seçeceðimiz takýma týklayýp astronotlarý listeleyerek ekle diyebiliriz. Ya da yine müsait astronotlarý(zaten sadece müsaitler listeleniyor) listeleyip ekle dediðimizde eklemek istediðimiz takýmý sormalý. Burada kaptanlarýn tercihlerine göre astronot seçebilmelerini kolaylaþtýrmak için detaylý arama ekraný da yapacaðýz filtrele butonu(pencere açýlacak) yapabiliriz ya da filtreleme seçeneklerini gösterip filtreleye týklayýnca aþaðýdaki liste filtreye göre deðiþebilir. Tek fark filtreleme seçeneklerinin pencerede mi yoksa mevcut sayfada mý görüneceðini belirlemek.

//3 - Üçüncü görselde create your team ekraný var bunu da team info içine taþýyacaðýmýzý zaten söylemiþtik.

//4 - Astronotlarýn puanlarýný arttýrabilmek için girecekleri Ability Test sayfasýný oluþturup içine sorularý eklemek ve alýnan puana göre ability score'u otomatik arttýrmak. (baþta default 0'dý)

//5 - Kaptanlar için rütbe sýnavý oluþturup aldýklarý puana göre rank bilgilerini deðiþtirmek. (baþta default teðmendi). Rütbelere hakim olmadýðým için 3 farklý rütbe seviyesini sen seçebilirsin.

//6 - Astronotlar için Bilgilerim sayfasý oluþturup burada mevcut takým, görev, idaresi altýnda olduklarý komutan ve ability skor bilgilerini göstereceðiz.

//7 - Kaptanlar için bilgilerim sayfasýna gerek olduðunu sanmýyorum ama rank bilgilerini rütbe sýnavýna girip girmeyeceklerine karar vermeleri için göstermemiz lazým bir yerde. Bu konuda tavsiyeni alabilirim.

//8 - Son olarak kaptanlarýn ve astronotlarýn ayný sayfalara eriþim yetkisi olmamasý lazým. Yani authorization yapacaðýz. Sadece Home Index sayfasý hem astronota hem kaptana ayný görünecek. Ancak navbar, menü ismi her ne ise o kýsým farklý olacak. 

//Bonus: Bir tane ayarlar sayfasý yapýp hem kaptanýn hem de astronotun kendi kullanýcý hesabýný silebilmesine izin vermeliyiz. Dolayýsýyla astronot kendi hesabýný silerse takýmdan vs. otomatik atýlmýþ olmalý. Kaptan kendi hesabýný silerse de astronotlar müsait duruma düþmeli yani takýmsýz hale gelmeli ve takýmlar da otomatik silinmeli. Bu arada sign out butonunu ayarlarýn içine koyabiliriz.

//mantýðý sen anlamýþsýndýr triklerini gerektiði yerde bana söylersin. 