using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BindingsAndCommandsLab.ViewModels;

/// <summary>
/// Demonstrates one-way and one-way-to-source bindings.
/// </summary>
public partial class OneWayBindingViewModel : ObservableObject
{
    /// <summary>
    /// Stores the completion percentage.
    /// </summary>
    [ObservableProperty]
    private double completion = 35;

    /// <summary>
    /// Stores the text collected with one-way-to-source mode.
    /// </summary>
    [ObservableProperty]
    private string sourceOnlyText = "Текст пока не передан";

    /// <summary>
    /// Loads a new dashboard state.
    /// </summary>
    [RelayCommand]
    private void LoadDashboard()
    {
        Completion = 88;
    }

    /// <summary>
    /// Replaces the one-way-to-source value from code.
    /// </summary>
    [RelayCommand]
    private void ReplaceSourceOnlyText()
    {
        SourceOnlyText = "Модель изменила строку, но TextBox ее не примет обратно";
    }
}
