using BindingsAndCommandsLab.Common;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace BindingsAndCommandsLab.ViewModels;

/// <summary>
/// Demonstrates two-way bindings and UpdateSourceTrigger behavior.
/// </summary>
public sealed class TwoWayBindingViewModel : ObservableObject
{
    /// <summary>
    /// Stores the shared notification flag.
    /// </summary>
    private bool _notificationsEnabled = true;

    /// <summary>
    /// Stores the shared draft text.
    /// </summary>
    private string _sharedDraft = "Исходный текст модели";

    /// <summary>
    /// Initializes a new two-way binding demo instance.
    /// </summary>
    public TwoWayBindingViewModel()
    {
        ToggleNotificationsCommand = new RelayCommand(_ => NotificationsEnabled = !NotificationsEnabled);
        LoadDraftCommand = new RelayCommand(_ => SharedDraft = "Новая фраза из команды");
        ApplyExplicitUpdateCommand = new RelayCommand(ApplyExplicitUpdate);
    }

    /// <summary>
    /// Gets or sets a value indicating whether notifications are enabled.
    /// </summary>
    public bool NotificationsEnabled
    {
        get => _notificationsEnabled;
        set => SetProperty(ref _notificationsEnabled, value);
    }

    /// <summary>
    /// Gets or sets the shared draft text.
    /// </summary>
    public string SharedDraft
    {
        get => _sharedDraft;
        set => SetProperty(ref _sharedDraft, value);
    }

    /// <summary>
    /// Gets the command that toggles the shared boolean state.
    /// </summary>
    public ICommand ToggleNotificationsCommand { get; }

    /// <summary>
    /// Gets the command that loads a sample draft.
    /// </summary>
    public ICommand LoadDraftCommand { get; }

    /// <summary>
    /// Gets the command that explicitly pushes text into the binding source.
    /// </summary>
    public ICommand ApplyExplicitUpdateCommand { get; }

    /// <summary>
    /// Forces the explicit text binding to update the source.
    /// </summary>
    /// <param name="parameter">Contains the bound text box.</param>
    private void ApplyExplicitUpdate(object? parameter)
    {
        if (parameter is TextBox textBox)
        {
            textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
        }
    }
}
