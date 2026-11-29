using Avalonia.Controls;
using Avalonia.Interactivity;
using CakeTime.Presentation.Models;
using CakeTime.Presentation.ViewModels;

namespace CakeTime.Presentation.Views;

public partial class EventListView : UserControl
{
    private readonly EventsListViewModel _viewModel;

    public EventListView()
    {
        InitializeComponent();
        _viewModel = null!;
    }

    public EventListView(EventsListViewModel viewModel) : this()
    {
        _viewModel = viewModel;
        DataContext = viewModel;

        // Клик по элементу списка (Button-обёртка) — открыть редактирование.
        AddHandler(Button.ClickEvent, OnItemClicked, RoutingStrategies.Bubble);
    }

    private void OnItemClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: EventDataView view })
        {
            _viewModel.EditEventCommand.Execute(view.Id);
        }
    }
}
