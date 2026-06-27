using System.Threading.Tasks;

namespace FlowClick.UI.Services
{
    public interface ICoordinatePicker
    {
        Task<(int X, int Y)?> PickCoordinateAsync();
    }
}
