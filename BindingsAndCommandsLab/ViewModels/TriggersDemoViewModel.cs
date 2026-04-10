using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BindingsAndCommandsLab.ViewModels;

/// <summary>
/// Demonstrates different trigger types.
/// </summary>
public partial class TriggersDemoViewModel : ObservableObject
{
    /// <summary>
    /// Stores whether the card is marked as important.
    /// </summary>
    [ObservableProperty]
    private bool isImportant;

    /// <summary>
    /// Stores whether focus mode is enabled.
    /// </summary>
    [ObservableProperty]
    private bool focusModeEnabled;

    /// <summary>
    /// Stores whether the user has premium mode.
    /// </summary>
    [ObservableProperty]
    private bool premiumEnabled;

    /// <summary>
    /// Stores the current intensity.
    /// </summary>
    [ObservableProperty]
    private int intensity = 35;

    /// <summary>
    /// Gets a value indicating whether the status is hot.
    /// </summary>
    public bool IsStatusHot => IsImportant && Intensity >= 70;

    /// <summary>
    /// Keeps the calculated property in sync after importance changes.
    /// </summary>
    /// <param name="value">Contains the new property value.</param>
    partial void OnIsImportantChanged(bool value)
    {
        OnPropertyChanged(nameof(IsStatusHot));
    }

    /// <summary>
    /// Keeps the calculated property in sync after intensity changes.
    /// </summary>
    /// <param name="value">Contains the new property value.</param>
    partial void OnIntensityChanged(int value)
    {
        OnPropertyChanged(nameof(IsStatusHot));
    }

    /// <summary>
    /// Toggles the importance state.
    /// </summary>
    [RelayCommand]
    private void ToggleImportant()
    {
        IsImportant = !IsImportant;
    }

    /// <summary>
    /// Toggles focus mode.
    /// </summary>
    [RelayCommand]
    private void ToggleFocusMode()
    {
        FocusModeEnabled = !FocusModeEnabled;
    }

    /// <summary>
    /// Toggles premium mode.
    /// </summary>
    [RelayCommand]
    private void TogglePremium()
    {
        PremiumEnabled = !PremiumEnabled;
    }

    /// <summary>
    /// Increases the intensity value.
    /// </summary>
    [RelayCommand]
    private void IncreaseIntensity()
    {
        Intensity = Intensity >= 100 ? 10 : Intensity + 15;
    }

    /// <summary>
    /// Restores the default trigger state.
    /// </summary>
    [RelayCommand]
    private void Reset()
    {
        IsImportant = false;
        FocusModeEnabled = false;
        PremiumEnabled = false;
        Intensity = 35;
    }
}
