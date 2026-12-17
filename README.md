# TeamAliens — Uzay Görev ve Ekip Yönetim Platformu

**ASP.NET Core MVC (.NET 8)**, **Entity Framework Core** ve **SQL Server** kullanılarak geliştirilmiş; katmanlı mimari, Dependency Injection, Session tabanlı rol yönetimi ve REST API desteği sunan web uygulaması.

---

## 1. Proje Amacı

Uzay görevleri, astronotlar, kaptanlar, takımlar ve uzay akademisi süreçlerinin uçtan uca yönetilmesini sağlayan bir kurumsal yönetim platformudur.

- **Katmanlı Mimari & DI:** İş mantığı `Interfaces/` ve `Services/` katmanlarında soyutlanmış, `Program.cs` üzerinden Dependency Injection (`AddScoped`) ile controller'lara bağlanmıştır.
- **Rol & Oturum Yönetimi:** `AccountController` ve Session tabanlı oturum kontrolü (`BaseController`) ile kullanıcı/kaptan/yönetici yetkilendirmesi sağlanır.
- **Veri & API:** `SpaceContext` (EF Core Code-First + Migrations) ile SQL Server üzerinde çalışır; `ApiController` üzerinden dış istemcilere veri sunar.

---

## 2. Kullanılan Teknolojiler

- **Backend & Framework:** C#, ASP.NET Core MVC (.NET 8.0)
- **ORM & Veritabanı:** Entity Framework Core 8.0.22, SQL Server (`Microsoft.EntityFrameworkCore.SqlServer`)
- **Mimari & Güvenlik:** Dependency Injection, Repository/Service katmanı, Session-based Auth
- **Frontend:** Razor Views (`.cshtml`), Bootstrap, HTML/CSS/JS

---

## 3. Mimari Yapı

- `Controllers/` — `Account`, `Api`, `Astronaut`, `Base`, `Captain`, `Home`, `Mission`, `SpaceAcademy`, `Team`
- `Interfaces/` & `Services/` — `AccountService`, `AstronautService`, `CaptainService`, `MissionService`, `SpaceAcademyService`, `SystemLogService`, `TeamService`
- `Models/` & `ViewModels/` — Veritabanı varlıkları ve görünüm modelleri
- `Data/SpaceContext.cs` & `Migrations/` — EF Core veritabanı bağlamı ve şema geçmişi

---

## 4. Kurulum ve Çalıştırma

> **Not:** `appsettings.json` içindeki bağlantı dizesi varsayılan olarak Visual Studio ile birlikte gelen `(localdb)\mssqllocaldb` örneğine ayarlıdır. Farklı bir SQL Server / SQL Express örneği kullanıyorsanız `TeamAliens/appsettings.json` dosyasındaki `DefaultConnection` değerini güncelleyin.

```bash
# 1. Repoyu klonlayın
git clone https://github.com/erdalturk/TeamAliens.git
cd TeamAliens

# 2. Veritabanı migration'larını uygulayın
cd TeamAliens
dotnet ef database update

# 3. Uygulamayı başlatın
dotnet run
```
