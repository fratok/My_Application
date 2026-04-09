namespace HabitTrackerLab.Models;

/// <summary>
/// Represents a daily summary row displayed inside the statistics list.
/// </summary>
public sealed class DailyStatistic
{
    /// <summary>
    /// Gets or sets the localized day name.
    /// </summary>
    public string DayName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the completed habits count for the day.
    /// </summary>
    public int CompletedCount { get; set; }

    /// <summary>
    /// Gets or sets the planned habits count for the day.
    /// </summary>
    public int PlannedCount { get; set; }

    /// <summary>
    /// Gets or sets the completion rate in percent.
    /// </summary>
    public int CompletionRate { get; set; }

    /// <summary>
    /// Gets the formatted completed count text.
    /// </summary>
    public string CompletedDisplay => $"{CompletedCount}/{PlannedCount}";

    /// <summary>
    /// Gets the formatted completion rate text.
    /// </summary>
    public string CompletionRateDisplay => $"{CompletionRate}%";
}
