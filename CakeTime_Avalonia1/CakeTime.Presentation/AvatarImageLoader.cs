using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace CakeTime.Presentation;

public static class AvatarImageLoader
{
    private const string DefaultAvatarKey = "Avatars/human1.png";
    private const string AresPrefix = "avares://CakeTime.Presentation/Assets/";

    /// <summary>
    /// Набор встроенных аватаров. Для добавления вложите PNG в
    /// CakeTime.Presentation/Assets/Avatars/ и добавьте сюда ключ вида "Avatars/имя.png".
    /// </summary>
    public static readonly string[] BuiltInAvatarKeys =
    [
        "Avatars/human1.png",
    ];

    /// <summary>
    /// null/пусто — дефолтный аватар; "avatars/..." — файл в <paramref name="dataDirectory"/>;
    /// "Avatars/..." — встроенный ресурс.
    /// </summary>
    public static IImage Load(string? avatarKey, string dataDirectory)
    {
        if (string.IsNullOrWhiteSpace(avatarKey))
        {
            return OpenEmbedded(DefaultAvatarKey);
        }

        if (avatarKey.StartsWith("avatars/", StringComparison.OrdinalIgnoreCase))
        {
            var path = Path.Combine(
                dataDirectory,
                avatarKey.Replace('/', Path.DirectorySeparatorChar));

            try
            {
                if (File.Exists(path))
                {
                    return new Bitmap(path);
                }
            }
            catch
            {
                // файл повреждён/занят — падаем на дефолт
            }

            return OpenEmbedded(DefaultAvatarKey);
        }

        try
        {
            return OpenEmbedded(avatarKey);
        }
        catch
        {
            return OpenEmbedded(DefaultAvatarKey);
        }
    }

    private static IImage OpenEmbedded(string key)
    {
        using var stream = AssetLoader.Open(new Uri(AresPrefix + key.Replace('\\', '/')));
        return new Bitmap(stream);
    }
}
