using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Data;

namespace Semi.Avalonia.Demo.Controls;

/// <summary>
/// The header of a navigation section, toggling the section's page list.
/// </summary>
public partial class NavSectionHeader : ToggleButton
{
    [GeneratedStyledProperty(DefaultBindingMode = BindingMode.TwoWay)]
    public partial bool IsExpanded { get; set; }

    static NavSectionHeader()
    {
        IsExpandedProperty.Changed.AddClassHandler<NavSectionHeader>((o, e) => o.OnIsExpandedChanged(e));
        IsCheckedProperty.Changed.AddClassHandler<NavSectionHeader>((o, e) => o.OnIsCheckedChanged(e));
    }

    private void OnIsExpandedChanged(AvaloniaPropertyChangedEventArgs args)
    {
        SetCurrentValue(IsCheckedProperty, args.GetNewValue<bool>());
    }

    private void OnIsCheckedChanged(AvaloniaPropertyChangedEventArgs args)
    {
        SetCurrentValue(IsExpandedProperty, args.GetNewValue<bool?>() == true);
    }
}
