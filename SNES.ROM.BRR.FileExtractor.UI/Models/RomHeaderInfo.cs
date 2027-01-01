using static SNES.ROM.BRR.FileExtractor.UI.Models.Enums;
namespace SNES.ROM.BRR.FileExtractor.UI.Models;

public class RomHeaderInfo
{
    public string Title { get; set; } = string.Empty;
    public string MappingMode { get; set; } = string.Empty;
    public string CartridgeType { get; set; } = string.Empty;
    public int RomSizeInKiloBytes { get; set; }
    public int SramSizeInKiloBytes { get; set; }
    public Region Region { get; set; } = Region.Japan;
    public int Version { get; set; }
    public ushort Checksum { get; set; }
    public ushort ChecksumComplement { get; set; }
}