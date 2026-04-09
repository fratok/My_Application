using System;
using System.Collections.Generic;

namespace HabitTrackerLab.Models;

/// <summary>
/// Represents the saved personal information for the current user.
/// </summary>
public sealed class UserProfile
{
    /// <summary>
    /// Gets or sets the user's first name.
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user's last name.
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the password imitation value.
    /// </summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user's birth date.
    /// </summary>
    public DateTime? BirthDate { get; set; }

    /// <summary>
    /// Gets or sets the education level selected in the form.
    /// </summary>
    public string Education { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the selected hobbies.
    /// </summary>
    public List<string> Hobbies { get; set; } = [];

    /// <summary>
    /// Gets or sets a value indicating whether notifications are enabled.
    /// </summary>
    public bool ReceiveNotifications { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether statistics are public.
    /// </summary>
    public bool ShowStatisticsPublicly { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether auto save is enabled.
    /// </summary>
    public bool AutoSaveEnabled { get; set; }

    /// <summary>
    /// Gets or sets the selected activity level.
    /// </summary>
    public string ActivityLevel { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the productivity value.
    /// </summary>
    public int Productivity { get; set; }

    /// <summary>
    /// Gets or sets the satisfaction value.
    /// </summary>
    public int Satisfaction { get; set; }

    /// <summary>
    /// Gets or sets the notes related to habits.
    /// </summary>
    public string Notes { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the avatar file path.
    /// </summary>
    public string AvatarPath { get; set; } = string.Empty;
}
