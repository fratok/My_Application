using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BindingsAndCommandsLab.ViewModels;

/// <summary>
/// Demonstrates bindings that rely on default WPF metadata.
/// </summary>
public partial class DefaultBindingViewModel : ObservableObject
{
    /// <summary>
    /// Stores the editable user name.
    /// </summary>
    [ObservableProperty]
    private string personName = "Марина";

    /// <summary>
    /// Stores the current readiness percentage.
    /// </summary>
    [ObservableProperty]
    private double readiness = 56;

    /// <summary>
    /// Loads sample values into the visual model.
    /// </summary>
    [RelayCommand]
    private void LoadSample()
    {
        PersonName = "Иван Петров";
        Readiness = 82;
    }

    /// <summary>
    /// Resets the demonstration values.
    /// </summary>
    [RelayCommand]
    private void Reset()
    {
        PersonName = "Марина";
        Readiness = 56;
    }
}
