using System.ComponentModel;
using System.IO;

namespace RecurFolder.Models;

public sealed class FavoriteFolder : INotifyPropertyChanged
{
    private bool _missing;

    public FavoriteFolder(string fullPath)
    {
        FullPath = fullPath;
        var trimmed = Path.TrimEndingDirectorySeparator(fullPath);
        var name = Path.GetFileName(trimmed);
        if (string.IsNullOrEmpty(name))
        {
            Name = fullPath;
            ParentPath = "";
        }
        else
        {
            Name = name;
            ParentPath = Path.GetDirectoryName(trimmed) ?? "";
        }
    }

    public string Name { get; }

    public string ParentPath { get; }

    public string FullPath { get; }

    public bool HasParent => ParentPath.Length > 0;

    public bool Missing => _missing;

    public string Tip => _missing
        ? FullPath + Environment.NewLine + "This folder is not available."
        : FullPath;

    public void SetMissing(bool missing)
    {
        if (_missing == missing)
            return;

        _missing = missing;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Missing)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Tip)));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
