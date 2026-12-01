using Avalonia;
using Avalonia.Controls;
using Avalonia.Styling;

namespace Semi.Avalonia.Demo.Controls;

// Hosts the managed file dialogs in a window with Semi's drawn decorations
// (the ManagedFileChooserWindow theme from the theme library). The app builder
// passes this factory through ManagedFileDialogOptions.ContentRootFactory.
public class ManagedFileChooserWindow : Window
{
    public ManagedFileChooserWindow()
    {
        Theme = (ControlTheme)Application.Current!.FindResource("ManagedFileChooserWindow")!;
    }
}
