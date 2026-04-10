using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BindingsAndCommandsLab.ViewModels;

/// <summary>
/// Demonstrates one-time bindings.
/// </summary>
public partial class OneTimeBindingViewModel : ObservableObject
{
    /// <summary>
    /// Stores the snapshot source text.
    /// </summary>
    [ObservableProperty]
    private string snapshotSourceText = "Начальное значение модели";

    /// <summary>
    /// Stores the snapshot version.
    /// </summary>
    [ObservableProperty]
    private int version = 1;

    /// <summary>
    /// Updates the source to a new value.
    /// </summary>
    [RelayCommand]
    private void ChangeSource()
    {
        Version++;
        SnapshotSourceText = $"Значение модели обновлено #{Version}";
    }

    /// <summary>
    /// Restores the initial values.
    /// </summary>
    [RelayCommand]
    private void Reset()
    {
        SnapshotSourceText = "Начальное значение модели";
        Version = 1;
    }
}
