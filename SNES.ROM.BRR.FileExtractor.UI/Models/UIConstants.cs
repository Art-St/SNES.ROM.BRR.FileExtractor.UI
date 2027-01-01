namespace SNES.ROM.BRR.FileExtractor.UI.Models;

public static class UIConstants
{
    public struct UserInterface
    {
        public const string Title = "SNES BRR File Extractor";

        public struct CustomColors
        {
            public const string Base = "#121212";
            public const string PrimarySurfaces = "#1E1E1E";
            public const string SecondarySurfaces = "#2E2E2E";
            public const string PrimaryAccent = "#8AB4F8";
            public const string SecondaryAccent = "#BB86FC";
            public const string Red = "#FF0000";
        }
    }

    public struct FileBrowser
    {
        public const string Title = "ROM File";
        public const string Default = "No ROM selected";
        public const string FileSelect = "Select a SNES ROM";
        public const string Smc = "Super Nintendo Entertainment System ROM";
        public const string Sfc = "Super Famicom ROM";
        public const string OpenButton = "Open ROM";
        public const string InvalidRom = "Invalid ROM file";
        public const string RomLoaded = "ROM loaded successfully!";

        public struct Extensions
        {
            public const string SfcWildcard = "*.sfc";
            public const string SmcWildcard = "*.smc";
            public const string SfcNoWildcard = ".sfc";
            public const string SmcNoWildcard = ".smc";
        }
    }

    public struct RomInformation
    {
        public const string GeneralInfo = "General ROM Information";
        public const string SnesDetailedInfo = "Detailed Header Information";

        public struct GeneralFields
        {
            public const string FileName = "File Name";
            public const string FileSize = "File Size (Actual)";
            public const string FileType = "File Type";
            public const string Location = "Location";
        }
        public struct HeaderFields
        {
            public const string InternalTitle = "Internal Title";
            public const string MappingMode = "Mapping Mode";
            public const string CartridgeType = "Cartridge Type";
            public const string RomSize = "ROM Size (Reported)";
            public const string SramRize = "SRAM Size (Reported)";
            public const string Region = $"Region";
            public const string Version = $"Version";
            public const string Checksum = $"Checksum";
            public const string ChecksumComplement = $"Checksum Complement";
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