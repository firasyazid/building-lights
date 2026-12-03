using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BuildingLights.Desktop.ViewModels;

namespace BuildingLights.Desktop;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }

    private void OnClearSearch(object sender, RoutedEventArgs e)
    {
        ClearRoomSearch();
        RoomSearch.Focus();
    }

    private void OnRoomSearchKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape && RoomSearch.Text.Length > 0)
        {
            ClearRoomSearch();
            e.Handled = true;
        }
    }

    private void ClearRoomSearch()
    {
        RoomSearch.SetCurrentValue(TextBox.TextProperty, string.Empty);
    }

    private void OnTurnOnFloorLights(object sender, RoutedEventArgs e)
    {
        (DataContext as MainViewModel)?.SetFloorLights(turnOn: true);
    }

    private void OnTurnOffFloorLights(object sender, RoutedEventArgs e)
    {
        (DataContext as MainViewModel)?.SetFloorLights(turnOn: false);
    }

    private void OnTurnOnBuildingLights(object sender, RoutedEventArgs e)
    {
        (DataContext as MainViewModel)?.SetBuildingLights(turnOn: true);
    }

    private void OnTurnOffBuildingLights(object sender, RoutedEventArgs e)
    {
        (DataContext as MainViewModel)?.SetBuildingLights(turnOn: false);
    }
}
