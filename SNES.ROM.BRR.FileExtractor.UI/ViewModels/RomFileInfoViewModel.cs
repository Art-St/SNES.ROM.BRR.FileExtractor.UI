using System.ComponentModel;
using System.Runtime.CompilerServices;
using SNES.ROM.BRR.FileExtractor.UI.Models;

namespace SNES.ROM.BRR.FileExtractor.UI.ViewModels;

public class RomFileInfoViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    
    private RomFileInfo? _fileInfo;
    public RomFileInfo? FileInfo
    {
        get => _fileInfo;
        private set
        {
            _fileInfo = value;
            OnPropertyChanged();
        }
    }

    private RomHeaderInfo? _headerInfo;
    public RomHeaderInfo? HeaderInfo
    {
        get => _headerInfo;
        private set
        {
            _headerInfo = value;
            OnPropertyChanged();
        }
    }
    
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
    
    public void LoadRom(RomFileInfo fileInfo)
    {
        FileInfo = fileInfo;
        HeaderInfo = RomHeaderReader.ReadHeader(fileInfo.FilePath);
    }
}