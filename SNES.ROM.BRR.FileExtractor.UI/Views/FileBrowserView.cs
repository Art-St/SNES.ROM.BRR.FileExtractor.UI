using System;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia;
using SNES.ROM.BRR.FileExtractor.UI.Models;
using SNES.ROM.BRR.FileExtractor.UI.ViewModels;
using static SNES.ROM.BRR.FileExtractor.UI.Models.UIConstants;

namespace SNES.ROM.BRR.FileExtractor.UI.Views;

public class FileBrowserView : UserControl
{
    private readonly FileBrowserViewModel _viewModel;

    public FileBrowserView()
    {
        _viewModel = new FileBrowserViewModel();
        DataContext = _viewModel;

        BuildLayout();
    }

    public event Action<RomFileInfo>? RomSelected;

    #region Private Methods
    
    private void BuildLayout()
    {
        var panel = new StackPanel
        {
            Spacing = 12,
            Margin = new Thickness(12)
        };

        var title = new TextBlock
        {
            Text = UIConstants.FileBrowser.Title,
            FontSize = 18
        };

        var openButton = new Button
        {
            Content = UIConstants.FileBrowser.OpenButton,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };
        
        openButton.Click += async (_, _) =>
        {
            var topLevel = TopLevel.GetTopLevel(this);

            if (topLevel != null)
                await _viewModel.OpenRomAsync(topLevel);

            if (_viewModel.SelectedRom != null)
                RomSelected?.Invoke(_viewModel.SelectedRom);
        };

        var fileName = new TextBlock();
        fileName.Bind(
            TextBlock.TextProperty,
            new Avalonia.Data.Binding(nameof(FileBrowserViewModel.FileName)));

        panel.Children.Add(title);
        panel.Children.Add(openButton);
        panel.Children.Add(fileName);

        Content = panel;
    }
    
    #endregion
}