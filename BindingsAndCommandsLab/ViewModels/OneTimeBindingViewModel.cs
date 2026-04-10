using BindingsAndCommandsLab.Common;
using System.Windows.Input;

namespace BindingsAndCommandsLab.ViewModels;

/// <summary>
/// Demonstrates one-time bindings.
/// </summary>
public sealed class OneTimeBindingViewModel : ObservableObject
{
    /// <summary>
    /// Stores the snapshot source text.
    /// </summary>
    private string _snapshotSourceText = "Начальное значение модели";

    /// <summary>
    /// Stores the snapshot version.
    /// </summary>
    private int _version = 1;

    /// <summary>
    /// Initializes a new one-time binding demo instance.
    /// </summary>
    public OneTimeBindingViewModel()
    {
        ChangeSourceCommand = new RelayCommand(_ => ChangeSource());
        ResetCommand = new RelayCommand(_ => ResetValues());
    }

    /// <summary>
    /// Gets or sets the snapshot source text.
    /// </summary>
    public string SnapshotSourceText
    {
        get => _snapshotSourceText;
        set => SetProperty(ref _snapshotSourceText, value);
    }

    /// <summary>
    /// Gets or sets the snapshot version.
    /// </summary>
    public int Version
    {
        get => _version;
        set => SetProperty(ref _version, value);
    }

    /// <summary>
    /// Gets the command that changes the source text.
    /// </summary>
    public ICommand ChangeSourceCommand { get; }

    /// <summary>
    /// Gets the command that resets the source text.
    /// </summary>
    public ICommand ResetCommand { get; }

    /// <summary>
    /// Updates the source to a new value.
    /// </summary>
    private void ChangeSource()
    {
        Version++;
        SnapshotSourceText = $"Значение модели обновлено #{Version}";
    }

    /// <summary>
    /// Restores the initial values.
    /// </summary>
    private void ResetValues()
    {
        SnapshotSourceText = "Начальное значение модели";
        Version = 1;
    }
}
