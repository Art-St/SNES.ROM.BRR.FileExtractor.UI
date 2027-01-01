using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using SNES.ROM.BRR.FileExtractor.UI.Models;
using SNES.ROM.BRR.FileExtractor.UI.ViewModels;
using static SNES.ROM.BRR.FileExtractor.UI.Models.UIConstants;

namespace SNES.ROM.BRR.FileExtractor.UI.Views;

public class RomFileInfoView : UserControl
{
    private readonly TextBlock _generalInfoHeader;
    private readonly TextBlock _snesInfoHeader;
    private readonly TextBlock _fileName;
    private readonly TextBlock _fileType;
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
    private readonly Separator _separator;
    private readonly Grid _generalInfoTable;
    private readonly Grid _headerDetailsTable;
    private readonly Border _generalInfoTableBorder;
    private readonly Border _headerDetailsTableBorder;
    private readonly RomFileInfoViewModel _viewModel = new();

    public RomFileInfoView()
    {
        _generalInfoHeader = new TextBlock{ Text = FileBrowser.Default, FontSize = 20 };
        _snesInfoHeader = new  TextBlock{ FontSize = 18 };
        _fileName = new TextBlock();
        _fileType = new TextBlock();
        _fileSize = new TextBlock();
        _filePath = new TextBlock
        {
            TextWrapping = TextWrapping.Wrap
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
        _separator = new Separator
            { Background = new SolidColorBrush(Color.Parse(UserInterface.CustomColors.PrimarySurfaces)) };
        _generalInfoTable = new Grid();
        _headerDetailsTable = new Grid();
        _generalInfoTableBorder = new Border();
        _headerDetailsTableBorder = new Border();

        Content = BuildLayout();
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
        
    }

    public void DisplayRom(RomFileInfo rom) => _viewModel.LoadRom(rom);

    #region Private Methods

    private Border BuildLayout()
    {
        var border = new Border
        {
            Background = new SolidColorBrush(Color.Parse(UserInterface.CustomColors.PrimarySurfaces)),
            BorderBrush = new SolidColorBrush(Color.Parse(UserInterface.CustomColors.SecondaryAccent)),
            BorderThickness =  new Thickness(1),
            CornerRadius = new CornerRadius(12),
        };
        
        var panel = new StackPanel
        {
            Spacing = 12,
            Margin = new Thickness(16),
            Background = new SolidColorBrush(Color.Parse(UserInterface.CustomColors.PrimarySurfaces))
        };
        _generalInfoTableBorder.Child = _generalInfoTable;
        panel.Children.Add(_generalInfoHeader);
        panel.Children.Add(_generalInfoTableBorder);
        
        panel.Children.Add(_separator);
        
        _headerDetailsTableBorder.Child = _headerDetailsTable;
        panel.Children.Add(_snesInfoHeader);
        panel.Children.Add(_headerDetailsTableBorder);
        
        border.Child = panel;
        return border;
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
                
                _generalInfoTableBorder.Background = new SolidColorBrush(Color.Parse(UserInterface.CustomColors.SecondarySurfaces));
                _generalInfoTableBorder.BorderBrush = new SolidColorBrush(Color.Parse(UserInterface.CustomColors.PrimaryAccent));
                _generalInfoTableBorder.BorderThickness = new Thickness(1);
                _generalInfoTableBorder.CornerRadius = new CornerRadius(12);
                
                _generalInfoHeader.Text = RomInformation.GeneralInfo;
                PopulateGrid(_generalInfoTable, 2, 4, 
                    new TextBlock { Text = RomInformation.GeneralFields.FileName }, _fileName,
                    new TextBlock { Text = RomInformation.GeneralFields.FileType }, _fileType,
                    new TextBlock { Text = RomInformation.GeneralFields.FileSize }, _fileSize,
                    new TextBlock { Text = RomInformation.GeneralFields.Location }, _filePath
                );
                _fileName.Text = rom.FileName;
                _fileType.Text = rom.FileType;
                _fileSize.Text = FormatFileSize(rom.FileSizeBytes);
                _filePath.Text = rom.FilePath;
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
                    _separator.Background = new SolidColorBrush(Color.Parse(UserInterface.CustomColors.SecondaryAccent));
                    break;
                }
                
                _headerDetailsTableBorder.Background = new SolidColorBrush(Color.Parse(UserInterface.CustomColors.SecondarySurfaces));
                _headerDetailsTableBorder.BorderBrush = new SolidColorBrush(Color.Parse(UserInterface.CustomColors.PrimaryAccent));
                _headerDetailsTableBorder.BorderThickness = new Thickness(1);
                _headerDetailsTableBorder.CornerRadius = new CornerRadius(12);
                
                _snesInfoHeader.Text = RomInformation.SnesDetailedInfo;
                PopulateGrid(_headerDetailsTable, 2, 9 
                    ,new  TextBlock { Text = RomInformation.HeaderFields.InternalTitle }, _romTitle
                    , new TextBlock{ Text = RomInformation.HeaderFields.MappingMode}, _mappingMode
                    , new TextBlock{ Text = RomInformation.HeaderFields.CartridgeType}, _cartridgeType
                    , new TextBlock{ Text = RomInformation.HeaderFields.RomSize}, _romSize
                    , new TextBlock{ Text = RomInformation.HeaderFields.SramRize}, _sramSize
                    , new TextBlock{ Text = RomInformation.HeaderFields.Region}, _region
                    , new TextBlock{ Text = RomInformation.HeaderFields.Version}, _version
                    , new TextBlock{ Text = RomInformation.HeaderFields.Checksum}, _checksum
                    , new TextBlock{ Text = RomInformation.HeaderFields.ChecksumComplement}, _checksumComplement);
                _romTitle.Text = header.Title;
                _mappingMode.Text = header.MappingMode;
                _cartridgeType.Text = header.CartridgeType;
                _romSize.Text = $"{header.RomSizeInKiloBytes:N0} KB";
                _sramSize.Text = header.SramSizeInKiloBytes is 0 ? "No SRAM" : $"{header.SramSizeInKiloBytes:N0} KB";
                _region.Text = $"{header.Region}";
                _version.Text = $"{header.Version}";
                _checksum.Text = $"{header.Checksum:X4}";
                _checksumComplement.Text = $"{header.ChecksumComplement:X4}";
                _separator.Background = new SolidColorBrush(Color.Parse(UserInterface.CustomColors.SecondaryAccent));
                break;
        }
    }
    
    private static void PopulateGrid(Grid grid, int columns, int rows, params Control[] controls)
    {
        if (columns <= 0 || rows <= 0)
            throw new ArgumentOutOfRangeException();

        if (controls.Length > columns * rows)
            throw new ArgumentException(
                "The number of controls exceeds the grid capacity.");

        grid.ColumnDefinitions = ColumnDefinitions.Parse(
            string.Join(", ", Enumerable.Repeat("Auto", columns)));

        grid.RowDefinitions = RowDefinitions.Parse(
            string.Join(", ", Enumerable.Repeat("*", rows)));

        grid.Children.Clear();
        grid.Background = new SolidColorBrush(Color.Parse(UserInterface.CustomColors.SecondarySurfaces));
        grid.ColumnSpacing = 10;
        grid.RowSpacing = 5;
        grid.Margin = new Thickness(5, 2, 5, 2);

        for (var i = 0; i < controls.Length; i++)
        {
            var row = i / columns;
            var column = i % columns;

            Grid.SetRow(controls[i], row);
            Grid.SetColumn(controls[i], column);

            grid.Children.Add(controls[i]);
        }
    }
    #endregion
}