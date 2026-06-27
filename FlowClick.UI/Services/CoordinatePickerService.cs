using System.Threading.Tasks;
using System.Windows;
using FlowClick.UI.Views;

namespace FlowClick.UI.Services
{
    public class CoordinatePickerService : ICoordinatePicker
    {
        public async Task<(int X, int Y)?> PickCoordinateAsync()
        {
            var mainWindow = Application.Current.MainWindow;
            if (mainWindow != null)
            {
                mainWindow.Hide();
            }

            // Wait a moment for window hide animation/render to finish
            await Task.Delay(200);

            var overlay = new CoordinatePickerOverlay();
            bool? result = overlay.ShowDialog();

            if (mainWindow != null)
            {
                mainWindow.Show();
                mainWindow.Activate();
            }

            if (result == true && overlay.SelectedX.HasValue && overlay.SelectedY.HasValue)
            {
                return (overlay.SelectedX.Value, overlay.SelectedY.Value);
            }

            return null;
        }
    }
}
