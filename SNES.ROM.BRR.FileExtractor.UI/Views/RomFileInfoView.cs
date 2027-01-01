using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using SNES.ROM.BRR.FileExtractor.UI.Models;
using SNES.ROM.BRR.FileExtractor.UI.ViewModels;

namespace SNES.ROM.BRR.FileExtractor.UI.Views;

public class RomFileInfoView : UserControl
{
    private readonly TextBlock _fileName;
    private readonly TextBlock _fileExtension;
    private readonly TextBlock _fileSize;
    private readonly TextBlock _filePath;
    private readonly TextBlock _romTitle;
    private readonly TextBlock _mappingMode;
    private readonly TextBlock _cartridgeType;
    private readonly TextBlock _romSize;
    private readonly TextBlock _sramSize;
    private readonly TextBlock _region;
    private readonly TextBlock _version;
    private readonly TextBlock _checksum;
    private readonly TextBlock _checksumComplement;
    private readonly RomFileInfoViewModel _viewModel = new();

    public RomFileInfoView()
    {
        _fileName = new TextBlock();
        _fileExtension = new TextBlock();
        _fileSize = new TextBlock();
        _filePath = new TextBlock
        {
            TextWrapping = Avalonia.Media.TextWrapping.Wrap
        };
        _romTitle = new TextBlock();
        _mappingMode = new TextBlock();
        _cartridgeType = new TextBlock();
        _romSize = new TextBlock();
        _sramSize = new TextBlock();
        _region = new TextBlock();
        _version = new TextBlock();
        _checksum = new TextBlock();
        _checksumComplement = new TextBlock();

        Content = BuildLayout();
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    public void DisplayRom(RomFileInfo rom) => _viewModel.LoadRom(rom);

    #region Private Methods

    private StackPanel BuildLayout()
    {
        var panel = new StackPanel
        {
            Spacing = 12,
            Margin = new Thickness(16)
        };

        panel.Children.Add(new TextBlock
        {
            Text = "ROM Information",
            FontSize = 20
        });

        panel.Children.Add(_fileName);
        panel.Children.Add(_fileExtension);
        panel.Children.Add(_fileSize);
        panel.Children.Add(_filePath);
        panel.Children.Add(new Separator());
        panel.Children.Add(new TextBlock
        {
            Text = "SNES Header",
            FontSize = 18
        });

        panel.Children.Add(_romTitle);
        panel.Children.Add(_mappingMode);
        panel.Children.Add(_cartridgeType);
        panel.Children.Add(_romSize);
        panel.Children.Add(_sramSize);
        panel.Children.Add(_region);
        panel.Children.Add(_version);
        panel.Children.Add(_checksum);
        panel.Children.Add(_checksumComplement);

        return panel;
    }

    private static string FormatFileSize(long bytes)
    {
        const double kb = 1024;
        const double mb = kb * 1024;

        if (bytes >= mb)
            return $"{bytes / mb:F2} MB";

        if (bytes >= kb)
            return $"{bytes / kb:F2} KB";

        return $"{bytes} bytes";
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(RomFileInfoViewModel.FileInfo):
                if (_viewModel.FileInfo is not { } rom)
                    break;

                _fileName.Text = $"Filename: {rom.FileName}";
                _fileExtension.Text = $"Extension: {rom.FileExtension}";
                _fileSize.Text = $"File size: {FormatFileSize(rom.FileSizeBytes)}";
                _filePath.Text = $"Location: {rom.FilePath}";
                break;

            case nameof(RomFileInfoViewModel.HeaderInfo):
                if (_viewModel.HeaderInfo is not { } header)
                    break;
                if (_viewModel.HeaderInfo is null)
                {
                    _romTitle.Text = "No valid SNES header found.";
                    _mappingMode.Text = string.Empty;
                    _cartridgeType.Text = string.Empty;
                    _romSize.Text = string.Empty;
                    _sramSize.Text = string.Empty;
                    _region.Text = string.Empty;
                    _version.Text = string.Empty;
                    _checksum.Text = string.Empty;
                    _checksumComplement.Text = string.Empty;
                    break;
                }

                _romTitle.Text = $"Title: {header.Title}";
                _mappingMode.Text = $"Mapping: {header.MappingMode}";
                _cartridgeType.Text = $"Cartridge type: {header.CartridgeType}";
                _romSize.Text = $"ROM size: {header.RomSizeInKiloBytes:N0} KB";
                _sramSize.Text = $"SRAM size: {header.SramSizeInKiloBytes:N0} KB";
                _region.Text = $"Region: {header.Region}";
                _version.Text = $"Version: {header.Version}";
                _checksum.Text = $"Checksum: {header.Checksum:X4}";
                _checksumComplement.Text = $"Checksum complement: {header.ChecksumComplement:X4}";
                break;
        }
    }

    #endregion
}