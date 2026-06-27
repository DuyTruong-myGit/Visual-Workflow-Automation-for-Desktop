using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace FlowClick.UI.Views
{
    public partial class CoordinatePickerOverlay : Window
    {
        public int? SelectedX { get; private set; }
        public int? SelectedY { get; private set; }

        public CoordinatePickerOverlay()
        {
            InitializeComponent();
        }

        private void Window_MouseMove(object sender, MouseEventArgs e)
        {
            Point p = e.GetPosition(this);
            Point screenPos = PointToScreen(p);

            int x = (int)screenPos.X;
            int y = (int)screenPos.Y;

            CoordText.Text = $"X: {x}, Y: {y} (Click to select, Esc to cancel)";

            Canvas.SetLeft(CoordTooltip, p.X + 15);
            Canvas.SetTop(CoordTooltip, p.Y + 15);
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                Point screenPos = PointToScreen(e.GetPosition(this));
                SelectedX = (int)screenPos.X;
                SelectedY = (int)screenPos.Y;
                DialogResult = true;
                Close();
            }
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                DialogResult = false;
                Close();
            }
        }
    }
}
