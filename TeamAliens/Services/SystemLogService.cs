using TeamAliens.Data;
using TeamAliens.Models;
using System.IO;
using System.Text.Json;
using TeamAliens.Interfaces;
namespace TeamAliens.Services
{
    public class SystemLogService : ISystemLogService
    {

        private readonly SpaceContext _db;

        public SystemLogService(SpaceContext db)
        {
            _db = db;
        }

        public bool AddLog(SystemLog newLog)
        {
            try
            {
                _db.SystemLogs.Add(newLog);
                _db.SaveChanges();

                string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "logs");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string filePath = Path.Combine(folderPath, "system_logs.json");

                var jsonString = JsonSerializer.Serialize(newLog, new JsonSerializerOptions
                {
                    WriteIndented = false, // Tek satıra yazsın
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });

                File.AppendAllText(filePath, jsonString + Environment.NewLine);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
