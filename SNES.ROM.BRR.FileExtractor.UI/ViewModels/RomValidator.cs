using System.IO;
using SNES.ROM.BRR.FileExtractor.UI.Models;
using static SNES.ROM.BRR.FileExtractor.UI.Models.UIConstants;

namespace SNES.ROM.BRR.FileExtractor.UI.ViewModels;

public static class RomValidator
{
    public static bool IsValid(string filePath)
    {
        if (!File.Exists(filePath))
            return false;

        var fileInfo = new FileInfo(filePath);

        if (fileInfo.Length == 0)
            return false;

        var extension = fileInfo.Extension.ToLowerInvariant();

        return extension is FileBrowser.Extensions.SfcNoWildcard or FileBrowser.Extensions.SmcNoWildcard;
    }
}