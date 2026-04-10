using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Controls;

namespace BindingsAndCommandsLab.ViewModels;

/// <summary>
/// Demonstrates two-way bindings and UpdateSourceTrigger behavior.
/// </summary>
public partial class TwoWayBindingViewModel : ObservableObject
{
    /// <summary>
    /// Stores the shared notification flag.
    /// </summary>
    [ObservableProperty]
    private bool notificationsEnabled = true;

    /// <summary>
    /// Stores the shared draft text.
    /// </summary>
    [ObservableProperty]
    private string sharedDraft = "Исходный текст модели";

    /// <summary>
    /// Toggles the shared boolean state.
    /// </summary>
    [RelayCommand]
    private void ToggleNotifications()
    {
        NotificationsEnabled = !NotificationsEnabled;
    }

    /// <summary>
    /// Loads a sample draft.
    /// </summary>
    [RelayCommand]
    private void LoadDraft()
    {
        SharedDraft = "Новая фраза из команды";
    }

    /// <summary>
    /// Forces the explicit text binding to update the source.
    /// </summary>
    /// <param name="parameter">Contains the bound text box.</param>
    [RelayCommand]
    private void ApplyExplicitUpdate(object? parameter)
    {
        if (parameter is TextBox textBox)
        {
            textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
        }
    }
}
