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
    private string _fileName = FileBrowser.Default;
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
    
    public string FileName
    {
        get => _fileName;
        private set
        {
            _fileName = value;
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
                    new FilePickerFileType(FileBrowser.FileType)
                    {
                        Patterns = [FileBrowser.Extensions.Sfc, FileBrowser.Extensions.Smc]
                    }
                ]
            });

        if (files.Count is 0)
            return;

        var file = files[0];
        var filePath = file.Path.LocalPath;

        if (!RomValidator.IsValid(filePath))
        {
            FileName = FileBrowser.InvalidRom;
            FilePath = null;
            SelectedRom = null;
            return;
        }

        SelectedRom = new RomFileInfo(filePath);
        FileName = SelectedRom.FileName;
        FilePath = SelectedRom.FilePath;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}