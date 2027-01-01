using System.ComponentModel;

namespace SNES.ROM.BRR.FileExtractor.UI.Models;

public class Enums
{
    public enum Region
    {
        Japan = 0,
        NorthAmerica = 1,
        Europe = 2,
        Sweden = 3,
        Finland = 4,
        Denmark = 5,
        France = 6,
        Netherlands = 7,
        Spain = 8,
        Germany = 9,
        Italy = 10,
        China = 11,
        Indonesia = 12,
        SouthKorea = 13,
        Common = 14,
        Canada = 15,
        Brazil = 16,
        Australia = 17,
        Other = 18
    }

    public enum RomType
    {
        [Description("Super Famicom ROM")]Sfc,
        [Description("Super Nintendo Entertainment System ROM")]Smw
    }
}