using BindingsAndCommandsLab.ViewModels;
using System.Windows;

namespace BindingsAndCommandsLab;

/// <summary>
/// Hosts the second laboratory work user interface.
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>
    /// Initializes the main window and assigns the root view model.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}
