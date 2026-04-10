using BindingsAndCommandsLab.Common;
using System.Windows.Input;

namespace BindingsAndCommandsLab.ViewModels;

/// <summary>
/// Demonstrates one-way and one-way-to-source bindings.
/// </summary>
public sealed class OneWayBindingViewModel : ObservableObject
{
    /// <summary>
    /// Stores the completion percentage.
    /// </summary>
    private double _completion = 35;

    /// <summary>
    /// Stores the text collected with one-way-to-source mode.
    /// </summary>
    private string _sourceOnlyText = "Текст пока не передан";

    /// <summary>
    /// Initializes a new one-way binding demo instance.
    /// </summary>
    public OneWayBindingViewModel()
    {
        LoadDashboardCommand = new RelayCommand(_ => Completion = 88);
        ReplaceSourceOnlyTextCommand = new RelayCommand(_ => SourceOnlyText = "Модель изменила строку, но TextBox ее не примет обратно");
    }

    /// <summary>
    /// Gets or sets the completion percentage.
    /// </summary>
    public double Completion
    {
        get => _completion;
        set => SetProperty(ref _completion, value);
    }

    /// <summary>
    /// Gets or sets the one-way-to-source text.
    /// </summary>
    public string SourceOnlyText
    {
        get => _sourceOnlyText;
        set => SetProperty(ref _sourceOnlyText, value);
    }

    /// <summary>
    /// Gets the command that loads a new dashboard state.
    /// </summary>
    public ICommand LoadDashboardCommand { get; }

    /// <summary>
    /// Gets the command that replaces the one-way-to-source value.
    /// </summary>
    public ICommand ReplaceSourceOnlyTextCommand { get; }
}
