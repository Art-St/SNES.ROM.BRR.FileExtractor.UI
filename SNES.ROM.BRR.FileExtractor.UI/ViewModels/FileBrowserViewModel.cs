using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using SNES.ROM.BRR.FileExtractor.UI.Models;
using static SNES.ROM.BRR.FileExtractor.UI.Models.UIConstants;

namespace SNES.ROM.BRR.FileExtractor.UI.ViewModels;

public class FileBrowserViewModel : INotifyPropertyChanged
{
    private string _fileSelection = FileBrowser.Default;
    private string? _filePath;
    private RomFileInfo? _selectedRom;

    public RomFileInfo? SelectedRom
    {
        get => _selectedRom;
        private set
        {
            _selectedRom = value;
            OnPropertyChanged();
        }
    }
    
    public string FileSelection
    {
        get => _fileSelection;
        private set
        {
            _fileSelection = value;
            OnPropertyChanged();
        }
    }

    public string? FilePath
    {
        get => _filePath;
        private set
        {
            _filePath = value;
            OnPropertyChanged();
        }
    }

    public async Task OpenRomAsync(TopLevel topLevel)
    {
        var files = await topLevel.StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions
            {
                Title = FileBrowser.FileSelect,
                AllowMultiple = false,
                FileTypeFilter =
                [
                    new FilePickerFileType(FileBrowser.Smc)
                    {
                        Patterns = [FileBrowser.Extensions.SfcWildcard, FileBrowser.Extensions.SmcWildcard]
                    }
                ]
            });

        if (files.Count is 0)
            return;

        var file = files[0];
        var filePath = file.Path.LocalPath;

        if (!RomValidator.IsValid(filePath))
        {
            FileSelection = FileBrowser.InvalidRom;
            FilePath = null;
            SelectedRom = null;
            return;
        }

        SelectedRom = new RomFileInfo(filePath);
        FileSelection = FileBrowser.RomLoaded;
        FilePath = SelectedRom.FilePath;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    
}