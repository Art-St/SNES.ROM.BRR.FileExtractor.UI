using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SNES.ROM.BRR.FileExtractor.UI.Models;
using static SNES.ROM.BRR.FileExtractor.UI.Models.Enums;
using static SNES.ROM.BRR.FileExtractor.UI.Models.UIConstants;

namespace SNES.ROM.BRR.FileExtractor.UI.ViewModels;

public static class RomHeaderReader
{
    private record HeaderCandidate(
        int Offset,
        string MappingMode,
        byte[] Header,
        int Score);
    
    public static RomHeaderInfo? ReadHeader(string filePath)
    {
        
        var rom = ReadRom(filePath);
        var hasCopierHeader = HasCopierHeader(rom);

        var candidates = FindCandidates(rom, hasCopierHeader);
        var bestCandidate = SelectBestCandidate(candidates);

        return bestCandidate is null ? null : ParseHeader(bestCandidate);
    }

    private static byte[] ReadRom(string filePath)
    {
        return File.ReadAllBytes(filePath);
    }
    
    private static int GetHeaderOffset(int offset, bool hasCopierHeader)
    {
        return hasCopierHeader ? offset + RomHeader.CopierHeaderSize : offset;
    }
    
    private static bool HasCopierHeader(byte[] rom)
    {
        return rom.Length % RomHeader.BankSize is RomHeader.CopierHeaderSize;
    }
    
    private static byte[]? ExtractHeader(byte[] rom, int offset)
    {
        if (offset < 0 || offset + RomHeader.HeaderLength > rom.Length)
            return null;

        var header = new byte[RomHeader.HeaderLength];
        Array.Copy(rom, offset, header, 0, RomHeader.HeaderLength);

        return header;
    }
    
    private static int ScoreHeader(byte[] header)
    {
        var score = 0;

        // Checksum and complement should XOR to 0xFFFF.
        var complement = BitConverter.ToUInt16(header, RomHeader.ChecksumComplementOffset);
        var checksum = BitConverter.ToUInt16(header, RomHeader.ChecksumOffset);
        var mapMode = header[RomHeader.MapModeOffset];
        var romSize = header[RomHeader.RomSizeOffset];
        var sramSize = header[RomHeader.SramSizeOffset];
        var resetVector = BitConverter.ToUInt16(header, RomHeader.ResetVectorOffset);

        if ((complement ^ checksum) == RomHeader.ValidChecksumXor)
            score += RomHeader.ChecksumScore;

        if (RomHeader.ValidMapModes.Contains(mapMode))
            score += RomHeader.MapModeScore;

        if (romSize >= RomHeader.MinimumRomSizeExponent &&
            romSize <= RomHeader.MaximumRomSizeExponent)
            score += RomHeader.RomSizeScore;

        if (sramSize <= RomHeader.MaximumSramSizeExponent)
            score += RomHeader.SramSizeScore;

        if (resetVector >= RomHeader.MinimumResetVector)
            score += RomHeader.ResetVectorScore;
        
        return score;
    }
    
    private static List<HeaderCandidate> FindCandidates(
        byte[] rom,
        bool hasCopierHeader)
    {
        var candidates = new List<HeaderCandidate>();

        var headerLocations = new Dictionary<int, string>
        {
            { RomHeader.LoRomHeaderOffset, RomHeader.LoRom },
            { RomHeader.HiRomHeaderOffset, RomHeader.HiRom },
            { RomHeader.ExLoRomHeaderOffset, RomHeader.ExLoRom },
            { RomHeader.ExHiRomHeaderOffset, RomHeader.ExHiRom },
        };

        foreach (var (offset, mappingMode) in headerLocations)
        {
            var adjustedOffset = GetHeaderOffset(offset, hasCopierHeader);
            var header = ExtractHeader(rom, adjustedOffset);

            if (header is null)
                continue;

            var score = ScoreHeader(header);

            candidates.Add(new HeaderCandidate(
                adjustedOffset,
                mappingMode,
                header,
                score));
        }

        return candidates;
    }
    
    private static HeaderCandidate? SelectBestCandidate(
        List<HeaderCandidate> candidates)
    {
        return candidates
            .Where(candidate => candidate.Score >= RomHeader.MinimumHeaderScore)
            .OrderByDescending(candidate => candidate.Score)
            .FirstOrDefault();
    }
    
    private static RomHeaderInfo ParseHeader(HeaderCandidate candidate)
    {
        var header = candidate.Header;
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        return new RomHeaderInfo
        {
            Title = Encoding.GetEncoding(932)
                .GetString(header, RomHeader.TitleOffset, RomHeader.TitleLength)
                .TrimEnd('\0', ' '),
            // Title = System.Text.Encoding.ASCII
            //     .GetString(header, RomHeader.TitleOffset, RomHeader.TitleLength)
            //     .TrimEnd('\0', ' '),

            MappingMode = candidate.MappingMode,

            CartridgeType = header[RomHeader.CartridgeTypeOffset].ToString("X2"),

            RomSizeInKiloBytes = 1 << header[RomHeader.RomSizeOffset],

            SramSizeInKiloBytes = header[RomHeader.SramSizeOffset] == 0
                ? 0
                : 1 << (header[RomHeader.SramSizeOffset] - 3),

            Region = (Region)header[RomHeader.RegionOffset],

            Version = header[RomHeader.VersionOffset],

            ChecksumComplement = BitConverter.ToUInt16(
                header, RomHeader.ChecksumComplementOffset),

            Checksum = BitConverter.ToUInt16(
                header, RomHeader.ChecksumOffset)
        };
    }
}