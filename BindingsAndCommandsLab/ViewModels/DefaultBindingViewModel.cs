using BindingsAndCommandsLab.Common;
using System.Windows.Input;

namespace BindingsAndCommandsLab.ViewModels;

/// <summary>
/// Demonstrates bindings that rely on default WPF metadata.
/// </summary>
public sealed class DefaultBindingViewModel : ObservableObject
{
    /// <summary>
    /// Stores the editable user name.
    /// </summary>
    private string _personName = "Марина";

    /// <summary>
    /// Stores the current readiness percentage.
    /// </summary>
    private double _readiness = 56;

    /// <summary>
    /// Initializes a new default binding demo instance.
    /// </summary>
    public DefaultBindingViewModel()
    {
        LoadSampleCommand = new RelayCommand(_ => LoadSample());
        ResetCommand = new RelayCommand(_ => ResetValues());
    }

    /// <summary>
    /// Gets or sets the editable user name.
    /// </summary>
    public string PersonName
    {
        get => _personName;
        set => SetProperty(ref _personName, value);
    }

    /// <summary>
    /// Gets or sets the readiness percentage.
    /// </summary>
    public double Readiness
    {
        get => _readiness;
        set => SetProperty(ref _readiness, value);
    }

    /// <summary>
    /// Gets the command that fills the controls with sample values.
    /// </summary>
    public ICommand LoadSampleCommand { get; }

    /// <summary>
    /// Gets the command that resets the demonstration values.
    /// </summary>
    public ICommand ResetCommand { get; }

    /// <summary>
    /// Loads sample values into the visual model.
    /// </summary>
    private void LoadSample()
    {
        PersonName = "Иван Петров";
        Readiness = 82;
    }

    /// <summary>
    /// Resets the demonstration values.
    /// </summary>
    private void ResetValues()
    {
        PersonName = "Марина";
        Readiness = 56;
    }
}
