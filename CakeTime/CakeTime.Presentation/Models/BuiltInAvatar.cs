using Avalonia.Media;
using System.Windows.Input;

namespace CakeTime.Presentation.Models;

/// <summary>
/// Встроенный аватар (ресурс из Assets/Avatars) и команда его выбора.
/// </summary>
public sealed class BuiltInAvatar(
    string key,
    IImage image,
    ICommand selectCommand)
{
    public string Key { get; } = key;
    public IImage Image { get; } = image;
    public ICommand SelectCommand { get; } = selectCommand;
}
