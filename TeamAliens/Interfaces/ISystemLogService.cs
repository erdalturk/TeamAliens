using TeamAliens.Models;
using TeamAliens.ViewModels;

namespace TeamAliens.Interfaces
{
    public interface ISystemLogService
    {
        bool AddLog(SystemLog newLog);
    }
}
