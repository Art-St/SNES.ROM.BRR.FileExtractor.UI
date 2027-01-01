using System.IO;

namespace SNES.ROM.BRR.FileExtractor.UI.Models;

public class RomFileInfo
{
    public string FileName { get; }
    public string FilePath { get; }
    public string FileExtension { get; }
    public long FileSizeBytes { get; }

    public RomFileInfo(string filePath)
    {
        var fileInfo = new FileInfo(filePath);

        FileName = fileInfo.Name;
        FilePath = fileInfo.FullName;
        FileExtension = fileInfo.Extension;
        FileSizeBytes = fileInfo.Length;
    }
}