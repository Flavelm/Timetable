using System.Threading.Tasks;

namespace TimetableTelegramBot.Action;

public interface IAction
{
    Task ExecuteAsync();
}