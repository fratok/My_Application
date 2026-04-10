using BindingsAndCommandsLab.Common;
using System.Windows.Input;

namespace BindingsAndCommandsLab.ViewModels;

/// <summary>
/// Demonstrates different trigger types.
/// </summary>
public sealed class TriggersDemoViewModel : ObservableObject
{
    /// <summary>
    /// Stores whether the card is marked as important.
    /// </summary>
    private bool _isImportant;

    /// <summary>
    /// Stores whether focus mode is enabled.
    /// </summary>
    private bool _focusModeEnabled;

    /// <summary>
    /// Stores whether the user has premium mode.
    /// </summary>
    private bool _premiumEnabled;

    /// <summary>
    /// Stores the current intensity.
    /// </summary>
    private int _intensity = 35;

    /// <summary>
    /// Initializes a new triggers demo instance.
    /// </summary>
    public TriggersDemoViewModel()
    {
        ToggleImportantCommand = new RelayCommand(_ => IsImportant = !IsImportant);
        ToggleFocusModeCommand = new RelayCommand(_ => FocusModeEnabled = !FocusModeEnabled);
        TogglePremiumCommand = new RelayCommand(_ => PremiumEnabled = !PremiumEnabled);
        IncreaseIntensityCommand = new RelayCommand(_ => Intensity = Intensity >= 100 ? 10 : Intensity + 15);
        ResetCommand = new RelayCommand(_ => ResetValues());
    }

    /// <summary>
    /// Gets or sets a value indicating whether the card is important.
    /// </summary>
    public bool IsImportant
    {
        get => _isImportant;
        set
        {
            if (SetProperty(ref _isImportant, value))
            {
                OnPropertyChanged(nameof(IsStatusHot));
            }
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether focus mode is enabled.
    /// </summary>
    public bool FocusModeEnabled
    {
        get => _focusModeEnabled;
        set => SetProperty(ref _focusModeEnabled, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether premium mode is enabled.
    /// </summary>
    public bool PremiumEnabled
    {
        get => _premiumEnabled;
        set => SetProperty(ref _premiumEnabled, value);
    }

    /// <summary>
    /// Gets or sets the current intensity.
    /// </summary>
    public int Intensity
    {
        get => _intensity;
        set
        {
            if (SetProperty(ref _intensity, value))
            {
                OnPropertyChanged(nameof(IsStatusHot));
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether the status is hot.
    /// </summary>
    public bool IsStatusHot => IsImportant && Intensity >= 70;

    /// <summary>
    /// Gets the command that toggles the importance state.
    /// </summary>
    public ICommand ToggleImportantCommand { get; }

    /// <summary>
    /// Gets the command that toggles focus mode.
    /// </summary>
    public ICommand ToggleFocusModeCommand { get; }

    /// <summary>
    /// Gets the command that toggles premium mode.
    /// </summary>
    public ICommand TogglePremiumCommand { get; }

    /// <summary>
    /// Gets the command that increases the intensity.
    /// </summary>
    public ICommand IncreaseIntensityCommand { get; }

    /// <summary>
    /// Gets the command that resets the trigger demonstration.
    /// </summary>
    public ICommand ResetCommand { get; }

    /// <summary>
    /// Restores the default trigger state.
    /// </summary>
    private void ResetValues()
    {
        IsImportant = false;
        FocusModeEnabled = false;
        PremiumEnabled = false;
        Intensity = 35;
    }
}
