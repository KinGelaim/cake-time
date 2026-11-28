using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using CakeTime.Presentation.ViewModels;

namespace CakeTime.Presentation.Views;

public partial class EventFormView : UserControl
{
    private readonly EventViewModelBase _viewModel;

    public EventFormView(EventViewModelBase viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        _viewModel = viewModel;

        // После выбора аватара (из набора или из файла) — закрываем popup
        _viewModel.OnAvatarSelected += OnAvatarSelected;
    }

    private void OnAvatarSelected()
    {
        AvatarPopup.Close();
    }

    private void OnAvatarButtonClick(object? sender, RoutedEventArgs e)
    {
        AvatarPopup.Open();
    }

    private async void OnPickFileClick(object? sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel is null)
        {
            return;
        }

        try
        {
            var options = new FilePickerOpenOptions
            {
                Title = "Выберите фото для аватара",
                FileTypeFilter =
                [
                    new FilePickerFileType("Изображения")
                    {
                        Patterns =
                        [
                            "*.png", "*.jpg", "*.jpeg", "*.bmp", "*.webp",
                        ],
                    },
                ],
            };

            var files = await topLevel.StorageProvider.OpenFilePickerAsync(options);
            if (files is not { Count: > 0 })
            {
                return;
            }

            await _viewModel.SetAvatarFromFileAsync(files[0].Path.LocalPath);
        }
        catch
        {
            // Диалог отменён или системный пикер недоступен — игнорируем
        }
    }

    private async void OnDeleteButtonClick(object? sender, RoutedEventArgs e)
    {
        var owner = TopLevel.GetTopLevel(this);
        if (owner is not Window window)
        {
            return;
        }

        var confirmed = await new ConfirmDeleteDialog().ShowDialog<bool?>(window);
        if (confirmed == true)
        {
            _viewModel.DeleteEventCommand.Execute();
        }
    }
}
