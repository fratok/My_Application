using HabitTrackerLab.Models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace HabitTrackerLab;

/// <summary>
/// Implements the laboratory user interface without using the MVVM pattern.
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>
    /// Stores JSON formatting rules for file operations.
    /// </summary>
    private readonly JsonSerializerOptions _jsonSerializerOptions = new() { WriteIndented = true };

    /// <summary>
    /// Stores the default path for automatic file saving.
    /// </summary>
    private readonly string _defaultSavePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        "habit-tracker-data.json");

    /// <summary>
    /// Stores the current user profile instance.
    /// </summary>
    private UserProfile _currentProfile = new();

    /// <summary>
    /// Stores the current theme mode.
    /// </summary>
    private bool _isDarkThemeEnabled;

    /// <summary>
    /// Gets the habits displayed in the data grid.
    /// </summary>
    public ObservableCollection<HabitEntry> Habits { get; } = [];

    /// <summary>
    /// Gets the daily statistics displayed in the list view.
    /// </summary>
    public ObservableCollection<DailyStatistic> DailyStatistics { get; } = [];

    /// <summary>
    /// Initializes the main laboratory window.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
        InitializeDefaultState();
        ApplyTheme(false);
        UpdateProgressIndicators();
        UpdateStatistics();
        UpdateProfileSummary();
        UpdateDateStatus();
        UpdateStatusBar("Приложение готово к работе.");
    }

    /// <summary>
    /// Populates the application with default values and sample habits.
    /// </summary>
    private void InitializeDefaultState()
    {
        foreach (HabitEntry habit in CreateDefaultHabits())
        {
            AddHabitInternal(habit);
        }

        EducationComboBox.SelectedIndex = 2;
        BirthDatePicker.SelectedDate = DateTime.Today.AddYears(-20);
        MediumActivityRadioButton.IsChecked = true;
        NotificationsCheckBox.IsChecked = true;
        AutoSaveCheckBox.IsChecked = false;
        PublicStatisticsCheckBox.IsChecked = false;
        HabitCalendar.SelectedDate = DateTime.Today;
        HabitCalendar.DisplayDate = DateTime.Today;
        ProductivitySlider.Value = 62;
        SatisfactionSlider.Value = 74;
        SetNotesText("Сегодня планирую уделить внимание спорту, чтению и вечернему обзору дня.");
        AdditionalPanelBorder.Visibility = Visibility.Collapsed;
    }

    /// <summary>
    /// Creates the initial set of habits for the laboratory demo.
    /// </summary>
    /// <returns>Returns a list of sample habits.</returns>
    private static IEnumerable<HabitEntry> CreateDefaultHabits()
    {
        return
        [
            new HabitEntry { Name = "Утренняя зарядка", PlannedTime = "07:30", IsCompleted = true, Category = "Здоровье" },
            new HabitEntry { Name = "Чтение 20 минут", PlannedTime = "13:00", IsCompleted = false, Category = "Саморазвитие" },
            new HabitEntry { Name = "Практика C#", PlannedTime = "18:30", IsCompleted = true, Category = "Обучение" },
            new HabitEntry { Name = "Прогулка вечером", PlannedTime = "20:00", IsCompleted = false, Category = "Баланс" },
        ];
    }

    /// <summary>
    /// Adds a habit to the collection and subscribes to change tracking.
    /// </summary>
    /// <param name="habit">Contains the habit that should be added.</param>
    private void AddHabitInternal(HabitEntry habit)
    {
        habit.PropertyChanged += Habit_PropertyChanged;
        Habits.Add(habit);
        BuildHabitTree();
    }

    /// <summary>
    /// Handles property changes inside habit rows.
    /// </summary>
    /// <param name="sender">Contains the changed habit object.</param>
    /// <param name="e">Contains the changed property metadata.</param>
    private void Habit_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        BuildHabitTree();
        UpdateStatistics();
        UpdateProgressIndicators();
    }

    /// <summary>
    /// Saves the form values into the user profile object after validation.
    /// </summary>
    /// <param name="sender">Contains the source control.</param>
    /// <param name="e">Contains routed event data.</param>
    private void SaveProfileButton_Click(object sender, RoutedEventArgs e)
    {
        if (!TryValidateProfile(out string validationMessage))
        {
            MessageBox.Show(validationMessage, "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
            UpdateStatusBar("Сохранение профиля отменено: форма содержит ошибки.");
            return;
        }

        _currentProfile = CreateProfileFromForm();
        UpdateProfileSummary();
        UpdateStatusBar("Профиль сохранен в объект UserProfile.");

        if (AutoSaveCheckBox.IsChecked == true)
        {
            SaveStateToFile(_defaultSavePath, false);
        }
    }

    /// <summary>
    /// Resets the input controls to an empty or default state.
    /// </summary>
    /// <param name="sender">Contains the source control.</param>
    /// <param name="e">Contains routed event data.</param>
    private void ResetButton_Click(object sender, RoutedEventArgs e)
    {
        FirstNameTextBox.Clear();
        LastNameTextBox.Clear();
        PasswordInput.Password = string.Empty;
        BirthDatePicker.SelectedDate = null;
        EducationComboBox.SelectedIndex = -1;
        NewHabitTextBox.Clear();
        ProductivitySlider.Value = 0;
        SatisfactionSlider.Value = 0;
        SetNotesText(string.Empty);
        LowActivityRadioButton.IsChecked = false;
        MediumActivityRadioButton.IsChecked = false;
        HighActivityRadioButton.IsChecked = false;
        NotificationsCheckBox.IsChecked = false;
        PublicStatisticsCheckBox.IsChecked = false;
        AutoSaveCheckBox.IsChecked = false;
        EditModeToggleButton.IsChecked = false;
        AvatarImage.Source = null;
        AvatarStatusTextBlock.Text = "Аватар пока не загружен";
        _currentProfile = new UserProfile();

        foreach (object selectedItem in HobbyListBox.SelectedItems.Cast<object>().ToList())
        {
            HobbyListBox.SelectedItems.Remove(selectedItem);
        }

        UpdateProfileSummary();
        UpdateProgressIndicators();
        UpdateStatusBar("Форма очищена.");
    }

    /// <summary>
    /// Adds a new habit from the text box into the data grid.
    /// </summary>
    /// <param name="sender">Contains the source control.</param>
    /// <param name="e">Contains routed event data.</param>
    private void AddHabitButton_Click(object sender, RoutedEventArgs e)
    {
        string habitName = NewHabitTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(habitName))
        {
            MessageBox.Show("Введите название новой привычки.", "Пустое значение", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        HabitEntry habit = new()
        {
            Name = habitName,
            PlannedTime = DateTime.Today.AddHours(7 + Habits.Count).ToString("HH:mm"),
            IsCompleted = false,
            Category = DetermineCategory(habitName),
        };

        AddHabitInternal(habit);
        NewHabitTextBox.Clear();
        UpdateStatistics();
        UpdateProgressIndicators();
        UpdateStatusBar($"Добавлена привычка: {habit.Name}.");
    }

    /// <summary>
    /// Decreases the productivity slider value by five points.
    /// </summary>
    /// <param name="sender">Contains the source control.</param>
    /// <param name="e">Contains routed event data.</param>
    private void DecreaseProductivityRepeatButton_Click(object sender, RoutedEventArgs e)
    {
        ProductivitySlider.Value = Math.Max(ProductivitySlider.Minimum, ProductivitySlider.Value - 5);
    }

    /// <summary>
    /// Increases the productivity slider value by five points.
    /// </summary>
    /// <param name="sender">Contains the source control.</param>
    /// <param name="e">Contains routed event data.</param>
    private void IncreaseProductivityRepeatButton_Click(object sender, RoutedEventArgs e)
    {
        ProductivitySlider.Value = Math.Min(ProductivitySlider.Maximum, ProductivitySlider.Value + 5);
    }

    /// <summary>
    /// Increases the satisfaction slider value by five points.
    /// </summary>
    /// <param name="sender">Contains the source control.</param>
    /// <param name="e">Contains routed event data.</param>
    private void IncreaseSatisfactionRepeatButton_Click(object sender, RoutedEventArgs e)
    {
        SatisfactionSlider.Value = Math.Min(SatisfactionSlider.Maximum, SatisfactionSlider.Value + 5);
    }

    /// <summary>
    /// Updates progress values when the productivity slider changes.
    /// </summary>
    /// <param name="sender">Contains the source control.</param>
    /// <param name="e">Contains slider event data.</param>
    private void ProductivitySlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        UpdateProgressIndicators();
    }

    /// <summary>
    /// Updates progress values when the satisfaction slider changes.
    /// </summary>
    /// <param name="sender">Contains the source control.</param>
    /// <param name="e">Contains slider event data.</param>
    private void SatisfactionSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        UpdateProgressIndicators();
    }

    /// <summary>
    /// Handles calendar date selection changes.
    /// </summary>
    /// <param name="sender">Contains the source control.</param>
    /// <param name="e">Contains selected dates metadata.</param>
    private void HabitCalendar_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
    {
        UpdateDateStatus();
        UpdateStatusBar("Дата в календаре обновлена.");
    }

    /// <summary>
    /// Rebuilds statistics after data grid editing ends.
    /// </summary>
    /// <param name="sender">Contains the data grid.</param>
    /// <param name="e">Contains editing metadata.</param>
    private void HabitsDataGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
    {
        Dispatcher.BeginInvoke(new Action(() =>
        {
            BuildHabitTree();
            UpdateStatistics();
            UpdateProgressIndicators();
        }));
    }

    /// <summary>
    /// Rebuilds statistics when the active data grid cell changes.
    /// </summary>
    /// <param name="sender">Contains the data grid.</param>
    /// <param name="e">Contains event metadata.</param>
    private void HabitsDataGrid_CurrentCellChanged(object? sender, EventArgs e)
    {
        BuildHabitTree();
        UpdateStatistics();
        UpdateProgressIndicators();
    }

    /// <summary>
    /// Updates the status bar when the selected tab changes.
    /// </summary>
    /// <param name="sender">Contains the tab control.</param>
    /// <param name="e">Contains selection metadata.</param>
    private void NavigationTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.Source != NavigationTabControl || NavigationTabControl.SelectedItem is not TabItem selectedTab)
        {
            return;
        }

        UpdateStatusBar($"Открыт раздел: {selectedTab.Header}.");
    }

    /// <summary>
    /// Saves the current state through the File menu.
    /// </summary>
    /// <param name="sender">Contains the source control.</param>
    /// <param name="e">Contains routed event data.</param>
    private void SaveDataMenuItem_Click(object sender, RoutedEventArgs e)
    {
        SaveFileDialog dialog = new()
        {
            Filter = "JSON files (*.json)|*.json",
            FileName = "habit-tracker-data.json",
        };

        if (dialog.ShowDialog() == true)
        {
            SaveStateToFile(dialog.FileName, true);
        }
    }

    /// <summary>
    /// Loads a previously saved state through the File menu.
    /// </summary>
    /// <param name="sender">Contains the source control.</param>
    /// <param name="e">Contains routed event data.</param>
    private void LoadDataMenuItem_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dialog = new()
        {
            Filter = "JSON files (*.json)|*.json",
        };

        if (dialog.ShowDialog() == true)
        {
            LoadStateFromFile(dialog.FileName);
        }
    }

    /// <summary>
    /// Closes the current application window.
    /// </summary>
    /// <param name="sender">Contains the source control.</param>
    /// <param name="e">Contains routed event data.</param>
    private void ExitMenuItem_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    /// <summary>
    /// Copies text from the focused editable control.
    /// </summary>
    /// <param name="sender">Contains the source control.</param>
    /// <param name="e">Contains routed event data.</param>
    private void CopyMenuItem_Click(object sender, RoutedEventArgs e)
    {
        if (Keyboard.FocusedElement is TextBoxBase textBoxBase)
        {
            textBoxBase.Copy();
            UpdateStatusBar("Текст скопирован.");
            return;
        }

        NotesRichTextBox.Copy();
        UpdateStatusBar("Фрагмент заметки скопирован.");
    }

    /// <summary>
    /// Pastes text into the focused editable control.
    /// </summary>
    /// <param name="sender">Contains the source control.</param>
    /// <param name="e">Contains routed event data.</param>
    private void PasteMenuItem_Click(object sender, RoutedEventArgs e)
    {
        if (Keyboard.FocusedElement is TextBoxBase textBoxBase)
        {
            textBoxBase.Paste();
            UpdateStatusBar("Текст вставлен.");
            return;
        }

        NotesRichTextBox.Paste();
        UpdateStatusBar("Текст вставлен в заметки.");
    }

    /// <summary>
    /// Applies the light theme to the window.
    /// </summary>
    /// <param name="sender">Contains the source control.</param>
    /// <param name="e">Contains routed event data.</param>
    private void LightThemeMenuItem_Click(object sender, RoutedEventArgs e)
    {
        ApplyTheme(false);
        UpdateStatusBar("Включена светлая тема.");
    }

    /// <summary>
    /// Applies the dark theme to the window.
    /// </summary>
    /// <param name="sender">Contains the source control.</param>
    /// <param name="e">Contains routed event data.</param>
    private void DarkThemeMenuItem_Click(object sender, RoutedEventArgs e)
    {
        ApplyTheme(true);
        UpdateStatusBar("Включена темная тема.");
    }

    /// <summary>
    /// Shows the additional panel when edit mode is enabled.
    /// </summary>
    /// <param name="sender">Contains the source control.</param>
    /// <param name="e">Contains routed event data.</param>
    private void EditModeToggleButton_Checked(object sender, RoutedEventArgs e)
    {
        AdditionalPanelBorder.Visibility = Visibility.Visible;
        UpdateStatusBar("Режим редактирования включен.");
    }

    /// <summary>
    /// Hides the additional panel when edit mode is disabled.
    /// </summary>
    /// <param name="sender">Contains the source control.</param>
    /// <param name="e">Contains routed event data.</param>
    private void EditModeToggleButton_Unchecked(object sender, RoutedEventArgs e)
    {
        AdditionalPanelBorder.Visibility = Visibility.Collapsed;
        UpdateStatusBar("Режим редактирования выключен.");
    }

    /// <summary>
    /// Loads an avatar image from disk using an open file dialog.
    /// </summary>
    /// <param name="sender">Contains the source control.</param>
    /// <param name="e">Contains routed event data.</param>
    private void LoadAvatarButton_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dialog = new()
        {
            Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp",
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        SetAvatar(dialog.FileName);
        UpdateProfileSummary();
        UpdateStatusBar("Аватар пользователя обновлен.");
    }

    /// <summary>
    /// Creates a profile object from the current form state.
    /// </summary>
    /// <returns>Returns a filled profile object.</returns>
    private UserProfile CreateProfileFromForm()
    {
        return new UserProfile
        {
            FirstName = FirstNameTextBox.Text.Trim(),
            LastName = LastNameTextBox.Text.Trim(),
            Password = PasswordInput.Password,
            BirthDate = BirthDatePicker.SelectedDate,
            Education = GetSelectedEducation(),
            Hobbies = HobbyListBox.SelectedItems
                .OfType<ListBoxItem>()
                .Select(item => item.Content?.ToString() ?? string.Empty)
                .Where(item => !string.IsNullOrWhiteSpace(item))
                .ToList(),
            ReceiveNotifications = NotificationsCheckBox.IsChecked == true,
            ShowStatisticsPublicly = PublicStatisticsCheckBox.IsChecked == true,
            AutoSaveEnabled = AutoSaveCheckBox.IsChecked == true,
            ActivityLevel = GetSelectedActivityLevel(),
            Productivity = (int)Math.Round(ProductivitySlider.Value),
            Satisfaction = (int)Math.Round(SatisfactionSlider.Value),
            Notes = GetNotesText(),
            AvatarPath = _currentProfile.AvatarPath,
        };
    }

    /// <summary>
    /// Validates the profile form before saving.
    /// </summary>
    /// <param name="message">Returns the validation result text.</param>
    /// <returns>Returns true when the form is valid.</returns>
    private bool TryValidateProfile(out string message)
    {
        if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text))
        {
            message = "Поле имени не должно быть пустым.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
        {
            message = "Поле фамилии не должно быть пустым.";
            return false;
        }

        if (BirthDatePicker.SelectedDate is DateTime birthDate && birthDate.Date > DateTime.Today)
        {
            message = "Дата рождения не может быть больше текущей даты.";
            return false;
        }

        message = string.Empty;
        return true;
    }

    /// <summary>
    /// Gets the current education text from the combo box.
    /// </summary>
    /// <returns>Returns the selected education label.</returns>
    private string GetSelectedEducation()
    {
        return (EducationComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? string.Empty;
    }

    /// <summary>
    /// Returns the selected activity level text.
    /// </summary>
    /// <returns>Returns the selected radio button caption.</returns>
    private string GetSelectedActivityLevel()
    {
        if (LowActivityRadioButton.IsChecked == true)
        {
            return "Низкий";
        }

        if (MediumActivityRadioButton.IsChecked == true)
        {
            return "Средний";
        }

        if (HighActivityRadioButton.IsChecked == true)
        {
            return "Высокий";
        }

        return "Не выбран";
    }

    /// <summary>
    /// Sets the selected activity level radio button.
    /// </summary>
    /// <param name="activityLevel">Contains the activity level text.</param>
    private void SetSelectedActivityLevel(string activityLevel)
    {
        LowActivityRadioButton.IsChecked = activityLevel == "Низкий";
        MediumActivityRadioButton.IsChecked = activityLevel == "Средний";
        HighActivityRadioButton.IsChecked = activityLevel == "Высокий";
    }

    /// <summary>
    /// Sets the selected education combo box item.
    /// </summary>
    /// <param name="education">Contains the education text.</param>
    private void SetSelectedEducation(string education)
    {
        foreach (ComboBoxItem item in EducationComboBox.Items.OfType<ComboBoxItem>())
        {
            if (string.Equals(item.Content?.ToString(), education, StringComparison.Ordinal))
            {
                EducationComboBox.SelectedItem = item;
                return;
            }
        }

        EducationComboBox.SelectedIndex = -1;
    }

    /// <summary>
    /// Updates the progress bar and indicator text values.
    /// </summary>
    private void UpdateProgressIndicators()
    {
        int productivity = (int)Math.Round(ProductivitySlider.Value);
        int satisfaction = (int)Math.Round(SatisfactionSlider.Value);
        int completedHabits = Habits.Count(habit => habit.IsCompleted);
        int plannedHabits = Math.Max(Habits.Count, 1);
        int habitCompletionRate = (int)Math.Round(completedHabits * 100.0 / plannedHabits);
        int overallProgress = (int)Math.Round((productivity + satisfaction + habitCompletionRate) / 3.0);

        ProductivityValueTextBlock.Text = $"{productivity}%";
        SatisfactionValueTextBlock.Text = $"{satisfaction}%";
        DailyProgressBar.Value = overallProgress;
        ProgressDescriptionTextBlock.Text =
            $"Прогресс дня: {overallProgress}% | Выполнено привычек: {completedHabits} из {Habits.Count}.";
    }

    /// <summary>
    /// Rebuilds the list of daily statistics.
    /// </summary>
    private void UpdateStatistics()
    {
        int totalHabits = Math.Max(Habits.Count, 1);
        int completedToday = Habits.Count(habit => habit.IsCompleted);
        int completionRate = (int)Math.Round(completedToday * 100.0 / totalHabits);
        CultureInfo culture = CultureInfo.GetCultureInfo("ru-RU");

        DailyStatistics.Clear();

        for (int offset = -6; offset <= 0; offset++)
        {
            DateTime currentDate = DateTime.Today.AddDays(offset);
            int rate = offset == 0
                ? completionRate
                : Math.Clamp(completionRate + (offset * 4), 20, 100);
            int completedCount = offset == 0
                ? completedToday
                : (int)Math.Round(totalHabits * rate / 100.0);

            DailyStatistics.Add(new DailyStatistic
            {
                DayName = culture.TextInfo.ToTitleCase(currentDate.ToString("dddd", culture)),
                PlannedCount = totalHabits,
                CompletedCount = completedCount,
                CompletionRate = rate,
            });
        }

        BuildHabitTree();
    }

    /// <summary>
    /// Rebuilds the tree view of habit categories and subcategories.
    /// </summary>
    private void BuildHabitTree()
    {
        HabitCategoriesTreeView.Items.Clear();

        foreach (IGrouping<string, HabitEntry> habitGroup in Habits
                     .GroupBy(habit => string.IsNullOrWhiteSpace(habit.Category) ? "Без категории" : habit.Category)
                     .OrderBy(group => group.Key))
        {
            TreeViewItem categoryNode = new() { Header = habitGroup.Key };
            TreeViewItem completedNode = new() { Header = "Выполнено" };
            TreeViewItem activeNode = new() { Header = "В процессе" };

            foreach (HabitEntry habit in habitGroup.OrderBy(item => item.Name))
            {
                TreeViewItem targetNode = habit.IsCompleted ? completedNode : activeNode;
                targetNode.Items.Add(new TreeViewItem { Header = $"{habit.Name} ({habit.PlannedTime})" });
            }

            categoryNode.Items.Add(completedNode);
            categoryNode.Items.Add(activeNode);
            HabitCategoriesTreeView.Items.Add(categoryNode);
        }
    }

    /// <summary>
    /// Updates the profile summary block on the statistics tab.
    /// </summary>
    private void UpdateProfileSummary()
    {
        UserProfile previewProfile = CreateProfileFromForm();
        string hobbies = previewProfile.Hobbies.Count > 0 ? string.Join(", ", previewProfile.Hobbies) : "не выбраны";
        string birthDate = previewProfile.BirthDate?.ToString("dd.MM.yyyy") ?? "не указана";
        string avatarState = string.IsNullOrWhiteSpace(previewProfile.AvatarPath) ? "не загружен" : "загружен";

        ProfileSummaryTextBlock.Text =
            $"Пользователь: {previewProfile.FirstName} {previewProfile.LastName}\n" +
            $"Дата рождения: {birthDate}\n" +
            $"Образование: {previewProfile.Education}\n" +
            $"Активность: {previewProfile.ActivityLevel}\n" +
            $"Хобби: {hobbies}\n" +
            $"Уведомления: {(previewProfile.ReceiveNotifications ? "включены" : "выключены")}\n" +
            $"Публичная статистика: {(previewProfile.ShowStatisticsPublicly ? "да" : "нет")}\n" +
            $"Аватар: {avatarState}";
    }

    /// <summary>
    /// Applies a light or dark theme to the main controls.
    /// </summary>
    /// <param name="isDarkTheme">Contains the theme mode flag.</param>
    private void ApplyTheme(bool isDarkTheme)
    {
        _isDarkThemeEnabled = isDarkTheme;

        SolidColorBrush pageBrush = CreateBrush(isDarkTheme ? "#FF222831" : "#FFF7F7F7");
        SolidColorBrush cardBrush = CreateBrush(isDarkTheme ? "#FF2F3640" : "#FFFFFFFF");
        SolidColorBrush borderBrush = CreateBrush(isDarkTheme ? "#FF596273" : "#FFD9D9D9");
        SolidColorBrush textBrush = CreateBrush(isDarkTheme ? "#FFF3F3F3" : "#FF1E1E1E");
        SolidColorBrush subtleBrush = CreateBrush(isDarkTheme ? "#FF39414C" : "#FFF1F1F1");

        RootDockPanel.Background = pageBrush;
        MainMenu.Background = cardBrush;
        MainMenu.Foreground = textBrush;
        MainStatusBar.Background = cardBrush;
        MainStatusBar.Foreground = textBrush;
        LeftPanelBorder.Background = cardBrush;
        LeftPanelBorder.BorderBrush = borderBrush;
        CenterPanelBorder.Background = cardBrush;
        CenterPanelBorder.BorderBrush = borderBrush;
        RightPanelBorder.Background = cardBrush;
        RightPanelBorder.BorderBrush = borderBrush;
        AdditionalPanelBorder.Background = subtleBrush;
        AdditionalPanelBorder.BorderBrush = borderBrush;
        NotesRichTextBox.Background = cardBrush;
        NotesRichTextBox.Foreground = textBrush;
        HabitsDataGrid.Background = cardBrush;
        HabitsDataGrid.Foreground = textBrush;
        StatisticsListView.Background = cardBrush;
        StatisticsListView.Foreground = textBrush;
        HabitCategoriesTreeView.Background = cardBrush;
        HabitCategoriesTreeView.Foreground = textBrush;
        HabitCalendar.Background = cardBrush;
        HabitCalendar.Foreground = textBrush;
        DateStatusTextBlock.Foreground = textBrush;
        StatusTextBlock.Foreground = textBrush;
        Foreground = textBrush;
    }

    /// <summary>
    /// Creates a solid color brush from a hexadecimal color string.
    /// </summary>
    /// <param name="hexColor">Contains a hex color string.</param>
    /// <returns>Returns a brush instance for the specified color.</returns>
    private static SolidColorBrush CreateBrush(string hexColor)
    {
        return (SolidColorBrush)new BrushConverter().ConvertFrom(hexColor)!;
    }

    /// <summary>
    /// Updates the status bar date section.
    /// </summary>
    private void UpdateDateStatus()
    {
        DateTime displayedDate = HabitCalendar.SelectedDate ?? DateTime.Today;
        DateStatusTextBlock.Text = $"Дата: {displayedDate:dd.MM.yyyy}";
    }

    /// <summary>
    /// Updates the main status bar text.
    /// </summary>
    /// <param name="message">Contains the message that should be displayed.</param>
    private void UpdateStatusBar(string message)
    {
        string themeCaption = _isDarkThemeEnabled ? "Темная тема" : "Светлая тема";
        StatusTextBlock.Text = $"{message} | {themeCaption}";
    }

    /// <summary>
    /// Returns note text from the rich text box.
    /// </summary>
    /// <returns>Returns the plain text note value.</returns>
    private string GetNotesText()
    {
        TextRange textRange = new(NotesRichTextBox.Document.ContentStart, NotesRichTextBox.Document.ContentEnd);
        return textRange.Text.Trim();
    }

    /// <summary>
    /// Replaces the content of the rich text box.
    /// </summary>
    /// <param name="text">Contains the text that should be inserted.</param>
    private void SetNotesText(string text)
    {
        NotesRichTextBox.Document.Blocks.Clear();
        NotesRichTextBox.Document.Blocks.Add(new Paragraph(new Run(text)));
    }

    /// <summary>
    /// Determines the category for a habit by using its title.
    /// </summary>
    /// <param name="habitName">Contains the habit name.</param>
    /// <returns>Returns a category name for the habit.</returns>
    private static string DetermineCategory(string habitName)
    {
        string lowerCaseName = habitName.ToLowerInvariant();

        if (lowerCaseName.Contains("спорт") || lowerCaseName.Contains("заряд"))
        {
            return "Здоровье";
        }

        if (lowerCaseName.Contains("читать") || lowerCaseName.Contains("книг") || lowerCaseName.Contains("обуч"))
        {
            return "Саморазвитие";
        }

        if (lowerCaseName.Contains("код") || lowerCaseName.Contains("c#") || lowerCaseName.Contains("программ"))
        {
            return "Обучение";
        }

        return "Баланс";
    }

    /// <summary>
    /// Saves the current application state to a JSON file.
    /// </summary>
    /// <param name="filePath">Contains the destination file path.</param>
    /// <param name="showDialogResult">Determines whether the method should show a message box.</param>
    private void SaveStateToFile(string filePath, bool showDialogResult)
    {
        try
        {
            ApplicationState state = BuildApplicationState();
            string json = JsonSerializer.Serialize(state, _jsonSerializerOptions);
            File.WriteAllText(filePath, json);

            if (showDialogResult)
            {
                MessageBox.Show("Данные успешно сохранены.", "Сохранение", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            UpdateStatusBar($"Данные сохранены: {filePath}");
        }
        catch (Exception exception)
        {
            MessageBox.Show($"Не удалось сохранить файл.\n{exception.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            UpdateStatusBar("Ошибка сохранения данных.");
        }
    }

    /// <summary>
    /// Loads the application state from a JSON file.
    /// </summary>
    /// <param name="filePath">Contains the source file path.</param>
    private void LoadStateFromFile(string filePath)
    {
        try
        {
            string json = File.ReadAllText(filePath);
            ApplicationState? state = JsonSerializer.Deserialize<ApplicationState>(json, _jsonSerializerOptions);

            if (state is null)
            {
                throw new InvalidOperationException("Файл не содержит корректных данных.");
            }

            ApplyLoadedState(state);
            MessageBox.Show("Данные успешно загружены.", "Загрузка", MessageBoxButton.OK, MessageBoxImage.Information);
            UpdateStatusBar($"Данные загружены: {filePath}");
        }
        catch (Exception exception)
        {
            MessageBox.Show($"Не удалось загрузить файл.\n{exception.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            UpdateStatusBar("Ошибка загрузки данных.");
        }
    }

    /// <summary>
    /// Builds the serializable application state from the current controls.
    /// </summary>
    /// <returns>Returns the complete state object.</returns>
    private ApplicationState BuildApplicationState()
    {
        _currentProfile = CreateProfileFromForm();
        return new ApplicationState
        {
            Profile = _currentProfile,
            Habits = Habits.Select(habit => new HabitEntry
            {
                Name = habit.Name,
                PlannedTime = habit.PlannedTime,
                IsCompleted = habit.IsCompleted,
                Category = habit.Category,
            }).ToList(),
        };
    }

    /// <summary>
    /// Applies a loaded state to the user interface.
    /// </summary>
    /// <param name="state">Contains the deserialized application state.</param>
    private void ApplyLoadedState(ApplicationState state)
    {
        _currentProfile = state.Profile;
        FirstNameTextBox.Text = _currentProfile.FirstName;
        LastNameTextBox.Text = _currentProfile.LastName;
        PasswordInput.Password = _currentProfile.Password;
        BirthDatePicker.SelectedDate = _currentProfile.BirthDate;
        SetSelectedEducation(_currentProfile.Education);
        SetSelectedActivityLevel(_currentProfile.ActivityLevel);
        NotificationsCheckBox.IsChecked = _currentProfile.ReceiveNotifications;
        PublicStatisticsCheckBox.IsChecked = _currentProfile.ShowStatisticsPublicly;
        AutoSaveCheckBox.IsChecked = _currentProfile.AutoSaveEnabled;
        ProductivitySlider.Value = _currentProfile.Productivity;
        SatisfactionSlider.Value = _currentProfile.Satisfaction;
        SetNotesText(_currentProfile.Notes);
        ApplyHobbySelection(_currentProfile.Hobbies);

        foreach (HabitEntry existingHabit in Habits.ToList())
        {
            existingHabit.PropertyChanged -= Habit_PropertyChanged;
        }

        Habits.Clear();
        foreach (HabitEntry habit in state.Habits)
        {
            AddHabitInternal(habit);
        }

        if (!string.IsNullOrWhiteSpace(_currentProfile.AvatarPath) && File.Exists(_currentProfile.AvatarPath))
        {
            SetAvatar(_currentProfile.AvatarPath);
        }
        else
        {
            AvatarImage.Source = null;
            AvatarStatusTextBlock.Text = "Аватар пока не загружен";
        }

        UpdateProgressIndicators();
        UpdateStatistics();
        UpdateProfileSummary();
    }

    /// <summary>
    /// Applies hobby selections from the loaded profile.
    /// </summary>
    /// <param name="hobbies">Contains the selected hobby list.</param>
    private void ApplyHobbySelection(IEnumerable<string> hobbies)
    {
        HobbyListBox.UnselectAll();

        foreach (ListBoxItem item in HobbyListBox.Items.OfType<ListBoxItem>())
        {
            string itemText = item.Content?.ToString() ?? string.Empty;
            item.IsSelected = hobbies.Contains(itemText, StringComparer.Ordinal);
        }
    }

    /// <summary>
    /// Loads and displays the avatar image.
    /// </summary>
    /// <param name="filePath">Contains the image file path.</param>
    private void SetAvatar(string filePath)
    {
        BitmapImage bitmap = new();
        bitmap.BeginInit();
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.UriSource = new Uri(filePath);
        bitmap.EndInit();

        AvatarImage.Source = bitmap;
        AvatarStatusTextBlock.Text = Path.GetFileName(filePath);
        _currentProfile.AvatarPath = filePath;
    }
}
