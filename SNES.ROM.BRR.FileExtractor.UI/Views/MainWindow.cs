using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using SNES.ROM.BRR.FileExtractor.UI.Models;
using static SNES.ROM.BRR.FileExtractor.UI.Models.UIConstants;

namespace SNES.ROM.BRR.FileExtractor.UI.Views;

public class MainWindow : Window
{
    public MainWindow()
    {
        Title = UserInterface.Title;
        Width = 1100;
        Height = 750;
        MinWidth = 800;
        MinHeight = 550;

        BuildLayout();
    }
    
    private readonly RomFileInfoView _romFileInfoView = new();

    #region Private Methods
    private void BuildLayout()
    {
        var root = new Grid
        {
            RowDefinitions = RowDefinitions.Parse("Auto,*,Auto"),
            Background =  new SolidColorBrush(Color.Parse(UserInterface.CustomColors.Base))
        };

        var header = BuildHeader();
        var content = BuildContent();
        var statusBar = BuildStatusBar();

        Grid.SetRow(header, 0);
        Grid.SetRow(content, 1);
        Grid.SetRow(statusBar, 2);

        root.Children.Add(header);
        root.Children.Add(content);
        root.Children.Add(statusBar);

        Content = root;
    }

    private static Border BuildHeader()
    {
        return new Border
        {
            Padding = new Thickness(16),
            Child = new TextBlock
            {
                Text = UserInterface.Title,
                FontSize = 24,
                FontWeight = FontWeight.SemiBold,
                VerticalAlignment = VerticalAlignment.Center
            }
        };
    }

    private Grid BuildContent()
    {
        var content = new Grid
        {
            ColumnDefinitions = ColumnDefinitions.Parse("250,*"),
            Margin = new Thickness(16),
            ColumnSpacing = 16
        };

        var fileBrowser = new FileBrowserView();

        fileBrowser.RomSelected += OnRomSelected;
        
        Grid.SetColumn(fileBrowser, 0);
        Grid.SetColumn(_romFileInfoView, 1);

        content.Children.Add(fileBrowser);
        content.Children.Add(_romFileInfoView);

        return content;
    }

    private static Border BuildStatusBar()
    {
        return new Border
        {
            Padding = new Thickness(12, 8),
            Child = new TextBlock
            {
                Text = "Ready",
                FontSize = 12
            }
        };
    }
    
    private void OnRomSelected(RomFileInfo rom) => _romFileInfoView.DisplayRom(rom);
    #endregion
}