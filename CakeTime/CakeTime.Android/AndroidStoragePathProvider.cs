using System.IO;
using Android.App;
using CakeTime.Domain;

namespace CakeTime.Android;

public sealed class AndroidStoragePathProvider : IStoragePathProvider
{
    public string GetDataDirectory()
    {
        var filesDir = global::Android.App.Application.Context!.FilesDir!;
        var dataDirectory = filesDir.AbsolutePath;
        Directory.CreateDirectory(dataDirectory);
        return dataDirectory;
    }
}
