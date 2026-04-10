using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BindingsAndCommandsLab.Common;

/// <summary>
/// Provides a base implementation of property change notifications.
/// </summary>
public abstract class ObservableObject : INotifyPropertyChanged
{
    /// <summary>
    /// Occurs when a property value changes.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Assigns a field and raises a property changed notification when required.
    /// </summary>
    /// <typeparam name="T">Contains the property value type.</typeparam>
    /// <param name="field">Contains the storage location.</param>
    /// <param name="value">Contains the incoming value.</param>
    /// <param name="propertyName">Contains the caller member name.</param>
    /// <returns>Returns true when the value was changed.</returns>
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    /// <summary>
    /// Raises a property change notification.
    /// </summary>
    /// <param name="propertyName">Contains the changed property name.</param>
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
