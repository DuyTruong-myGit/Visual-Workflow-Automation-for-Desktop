using System.Threading.Tasks;

namespace FlowClick.Core.Interfaces
{
    public interface IInputSimulator
    {
        Task MoveMouseAsync(int x, int y);
        Task ClickLeftAsync(int x, int y);
        Task DoubleClickLeftAsync(int x, int y);
        Task ClickRightAsync(int x, int y);
        Task SendKeyPressAsync(string keyCombination); // e.g. "ctrl+a", "ctrl+v", "enter", "tab"
        Task SetClipboardTextAsync(string text);
        Task<string> GetClipboardTextAsync();
    }
}
