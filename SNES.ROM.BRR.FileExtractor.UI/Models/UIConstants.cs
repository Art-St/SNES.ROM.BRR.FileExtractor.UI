namespace SNES.ROM.BRR.FileExtractor.UI.Models;

public static class UIConstants
{
    public struct UserInterface
    {
        public const string Title = "SNES BRR File Extractor";
    }

    public struct FileBrowser
    {
        public const string Title = "ROM File";
        public const string Default = "No ROM selected";
        public const string FileSelect = "Select a SNES ROM";
        public const string FileType = "SNES ROM";
        public const string OpenButton = "Open ROM";
        public const string InvalidRom = "Invalid ROM file";

        public struct Extensions
        {
            public const string Sfc = "*.sfc";
            public const string Smc = "*.smc";
            public const string SfcNoWildcard = ".sfc";
            public const string SmcNoWildcard = ".smc";
        }
    }

    public struct RomHeader
    {
        public const int CopierHeaderSize = 0x200;
        public const int LoRomHeaderOffset = 0x7FC0;
        public const int HiRomHeaderOffset = 0xFFC0;
        public const int ExLoRomHeaderOffset = 0x407FC0;
        public const int ExHiRomHeaderOffset = 0x40FFC0;
        public const int BankSize = 0x8000;
        public const int HeaderLength = 0x40; // 64 bytes

        // Header field offsets
        public const int MapModeOffset = 0x15;
        public const int RomSizeOffset = 0x17;
        public const int SramSizeOffset = 0x18;
        public const int ChecksumComplementOffset = 0x1C;
        public const int ChecksumOffset = 0x1E;
        public const int ResetVectorOffset = 0x3C;

        // Header scoring
        public const int ChecksumScore = 4;
        public const int MapModeScore = 2;
        public const int RomSizeScore = 1;
        public const int SramSizeScore = 1;
        public const int ResetVectorScore = 2;
        public const int MinimumHeaderScore = 6;

        // Header values
        public const int ValidChecksumXor = 0xFFFF;
        public const int MinimumRomSizeExponent = 7;
        public const int MaximumRomSizeExponent = 13;
        public const int MaximumSramSizeExponent = 8;
        public const int MinimumResetVector = 0x8000;
        
        public static readonly byte[] ValidMapModes =
        [
            0x20, 0x21, 0x30, 0x31, 0x35
        ];

        public const string LoRom = "LoROM";
        public const string HiRom = "HiROM";
        public const string ExLoRom = "ExLoROM";
        public const string ExHiRom = "ExHiROM";
        
        public const int TitleOffset = 0x00;
        public const int TitleLength = 0x15;
        public const int CartridgeTypeOffset = 0x16;
        public const int RegionOffset = 0x19;
        public const int VersionOffset = 0x1B;
    }
}