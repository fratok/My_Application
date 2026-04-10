namespace BindingsAndCommandsLab.ViewModels;

/// <summary>
/// Aggregates all demonstrations shown in the main window tabs.
/// </summary>
public sealed class MainWindowViewModel
{
    /// <summary>
    /// Gets the main window title.
    /// </summary>
    public string WindowTitle => "ЛР2. Привязки и команды";

    /// <summary>
    /// Gets the default binding demonstration view model.
    /// </summary>
    public DefaultBindingViewModel DefaultBindingDemo { get; } = new();

    /// <summary>
    /// Gets the two-way binding demonstration view model.
    /// </summary>
    public TwoWayBindingViewModel TwoWayBindingDemo { get; } = new();

    /// <summary>
    /// Gets the one-time binding demonstration view model.
    /// </summary>
    public OneTimeBindingViewModel OneTimeBindingDemo { get; } = new();

    /// <summary>
    /// Gets the one-way binding demonstration view model.
    /// </summary>
    public OneWayBindingViewModel OneWayBindingDemo { get; } = new();

    /// <summary>
    /// Gets the triggers demonstration view model.
    /// </summary>
    public TriggersDemoViewModel TriggersDemo { get; } = new();
}
