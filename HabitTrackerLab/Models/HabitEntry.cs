using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HabitTrackerLab.Models;

/// <summary>
/// Represents a single habit row displayed inside the data grid.
/// </summary>
public sealed class HabitEntry : INotifyPropertyChanged
{
    /// <summary>
    /// Stores the habit title.
    /// </summary>
    private string _name = string.Empty;

    /// <summary>
    /// Stores the planned time of the habit.
    /// </summary>
    private string _plannedTime = string.Empty;

    /// <summary>
    /// Stores whether the habit is completed.
    /// </summary>
    private bool _isCompleted;

    /// <summary>
    /// Stores the category used by the tree view.
    /// </summary>
    private string _category = string.Empty;

    /// <summary>
    /// Occurs when one of the public properties changes.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Gets or sets the habit title.
    /// </summary>
    public string Name
    {
        get => _name;
        set
        {
            _name = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// Gets or sets the planned time for the habit.
    /// </summary>
    public string PlannedTime
    {
        get => _plannedTime;
        set
        {
            _plannedTime = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the habit is completed.
    /// </summary>
    public bool IsCompleted
    {
        get => _isCompleted;
        set
        {
            _isCompleted = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// Gets or sets the category used for grouping.
    /// </summary>
    public string Category
    {
        get => _category;
        set
        {
            _category = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// Raises the change notification for data binding updates.
    /// </summary>
    /// <param name="propertyName">Contains the changed property name.</param>
    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
