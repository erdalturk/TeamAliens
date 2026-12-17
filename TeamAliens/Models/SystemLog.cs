using System.ComponentModel.DataAnnotations;

namespace TeamAliens.Models
{
    public class SystemLog
    {
        [Key]
        public int Id { get; set; }

        // Kim yaptı? (Giriş yapmamış biri de hata alabilir, o yüzden boş geçilebilir '?' yaptık)
        public int? UserId { get; set; }
        
        // Log listesine bakınca hemen ismi görelim diye (Join ile uğraşmamak için)
        public string UserName { get; set; } 

        // Hangi sayfadaydı?
        public string Controller { get; set; }
        public string Action { get; set; }

        // Ne zaman?
        public DateTime Date { get; set; }

        // Nereden bağlandı?
        public string IpAddress { get; set; }
    }
}