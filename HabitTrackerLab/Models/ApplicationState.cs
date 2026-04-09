using System.Collections.Generic;

namespace HabitTrackerLab.Models;

/// <summary>
/// Represents the serializable state of the laboratory application.
/// </summary>
public sealed class ApplicationState
{
    /// <summary>
    /// Gets or sets the saved user profile.
    /// </summary>
    public UserProfile Profile { get; set; } = new();

    /// <summary>
    /// Gets or sets the list of habits.
    /// </summary>
    public List<HabitEntry> Habits { get; set; } = [];
}
