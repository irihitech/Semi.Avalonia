using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Data;

namespace Semi.Avalonia.Demo.Controls;

/// <summary>
/// A page entry of the navigation drawer. Selection is tracked by <see cref="IsSelected"/>,
/// not by the checked state, so clicking never changes the entry's look by itself.
/// </summary>
[PseudoClasses(":selected")]
public partial class NavItem : ToggleButton
{
    [GeneratedStyledProperty(DefaultBindingMode = BindingMode.TwoWay)]
    public partial bool IsSelected { get; set; }

    static NavItem()
    {
        IsSelectedProperty.Changed.AddClassHandler<NavItem>((o, e) => o.OnIsSelectedChanged(e));
    }

    public NavItem()
    {
        UpdatePseudoClasses(IsSelected);
    }

    private void OnIsSelectedChanged(AvaloniaPropertyChangedEventArgs args)
    {
        UpdatePseudoClasses(args.GetNewValue<bool>());
    }

    private void UpdatePseudoClasses(bool isSelected)
    {
        PseudoClasses.Set(":selected", isSelected);
    }
}
