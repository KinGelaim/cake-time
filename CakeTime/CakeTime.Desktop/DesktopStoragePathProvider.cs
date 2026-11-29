using System;
using System.IO;
using CakeTime.Domain;

namespace CakeTime.Desktop;

public sealed class DesktopStoragePathProvider : IStoragePathProvider
{
    public string GetDataDirectory()
    {
        var dataDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "CakeTime");
        Directory.CreateDirectory(dataDirectory);
        return dataDirectory;
    }
}
