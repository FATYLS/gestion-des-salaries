using Avalonia;
using Avalonia.Controls;
using System.Linq;

namespace GestionSalaries.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        Opened += (_, _) =>
        {
            var screen = Screens.Primary ?? Screens.All.FirstOrDefault();
            if (screen != null)
            {
                var workArea = screen.WorkingArea;
                Position = new PixelPoint(
                    workArea.X + (workArea.Width - (int)Width) / 2,
                    workArea.Y + (workArea.Height - (int)Height) / 2);
            }
            Activate();
            Focus();
        };
    }
}
