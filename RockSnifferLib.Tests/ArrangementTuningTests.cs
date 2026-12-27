using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RockSnifferLib.Sniffing;
using Xunit;
using ManifestTuning = Rocksmith2014PsarcLib.Psarc.Models.Json.SongArrangement.ArrangementAttributes.ArrangementTuning;

namespace RockSnifferLib.Tests;

public sealed class ArrangementTuningTests
{
    private static ArrangementTuning RoundTrip(ArrangementTuning tuning) =>
        JsonConvert.DeserializeObject<ArrangementTuning>(JsonConvert.SerializeObject(tuning))!;

    [Theory]
    [InlineData(false, 7, "B E A D G B E")]
    [InlineData(false, 8, "F# B E A D G B E")]
    [InlineData(true, 5, "B E A D G")]
    [InlineData(true, 6, "B E A D G C")]
    public void CachedTuningKeepsItsStrings(bool bass, int count, string expected)
    {
        var manifest = new ManifestTuning { String4 = 0 };
        if (count > 5) manifest.String5 = 0;
        if (count > 6) manifest.String6 = 0;
        if (count > 7) manifest.String7 = 0;
        var tuning = new ArrangementTuning(manifest, 0, 0, bass, true);
        var cached = RoundTrip(tuning);
        Assert.Equal(count, cached.ExtendedRangeStringCount);
        Assert.Equal(expected, cached.TuningName);
        Assert.Equal(tuning, cached);
        Assert.Equal(tuning.GetHashCode(), cached.GetHashCode());
    }

    [Fact]
    public void UsesTheSameSpellingForStockAndExtendedRawTunings()
    {
        var stock = new ArrangementTuning(-6, -6, -6, -6, -5, -6, 0, 0);
        var manifest = new ManifestTuning {
            String0 = -1, String1 = -1, String2 = -1, String3 = -1, String4 = -1, String5 = -1, String6 = -1
        };
        var extended = new ArrangementTuning(manifest, 0, 0, false, true);
        Assert.Equal("BbEbAbDbGbBb", stock.TuningName);
        Assert.Null(stock.ExtendedRangeStringCount);
        Assert.Equal("Bb Eb Ab Db Gb Bb Eb", extended.TuningName);
        Assert.Equal(7, extended.ExtendedRangeStringCount);
    }

    [Fact]
    public void InstrumentAndAllOffsetsDetermineIdentity()
    {
        var manifest = new ManifestTuning { String6 = 0, String7 = 0 };
        var guitar = new ArrangementTuning(manifest, 0, 0, false);
        var bass = new ArrangementTuning(new ManifestTuning { String5 = 0 }, 0, 0, true, true);
        var eight = new ArrangementTuning(manifest, 0, 0, false, true);
        manifest.String7 = -2;
        var changed = new ArrangementTuning(manifest, 0, 0, false, true);
        Assert.NotEqual(guitar, bass);
        Assert.NotEqual(eight, changed);
        Assert.Equal("E Standard", guitar.TuningName);
        Assert.Equal("B E A D G C", bass.TuningName);
        Assert.Equal("F# B E A D G B D", RoundTrip(changed).TuningName);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void StockCacheAndHashIgnoreCapoAndCents(bool bass)
    {
        var original = new ArrangementTuning(-2, 0, 0, 0, 0, 0, 0, 0, bass);
        var cached = JsonConvert.DeserializeObject<ArrangementTuning>(
            """{"String0":-2,"String1":0,"String2":0,"String3":0,"String4":0,"String5":0,"CapoFret":2,"CentsOffset":100,"IsBass":BASS}"""
                .Replace("BASS", bass ? "true" : "false"))!;
        Assert.Equal("Drop D: A466 (Capo Fret 2)", cached.TuningName);
        Assert.Contains(cached, new HashSet<ArrangementTuning> { original });
        Assert.Equal(original.GetHashCode(), cached.GetHashCode());
        var json = JObject.FromObject(cached);
        Assert.Equal(0, (int)json["String5"]!);
        Assert.Null(json["StringOffsets"]);
    }

    [Fact]
    public void LegacyChartsMoveTheLowStringsBeforeTheStockPositions()
    {
        var guitar = new ManifestTuning { Rs7String6 = 0, Rs7String7 = -2 };
        var bass = new ManifestTuning { Rs7String4 = -2, Rs7String5 = 1 };
        Assert.Equal("E B E A D G B E", RoundTrip(new ArrangementTuning(guitar, 0, 0, false)).TuningName);
        Assert.Equal("A E A D G C#", RoundTrip(new ArrangementTuning(bass, 0, 0, true)).TuningName);
    }

    [Fact]
    public void OlderDesktopCacheKeepsItsLabelWithoutMatchingStock()
    {
        var cached = JsonConvert.DeserializeObject<ArrangementTuning>(
            """{"IsBass":false,"ExtendedRangeName":"F# B E A D G B E","ExtendedRangeStringCount":8}""")!;
        Assert.Equal("F# B E A D G B E", RoundTrip(cached).TuningName);
        Assert.Equal(8, RoundTrip(cached).ExtendedRangeStringCount);
        Assert.NotEqual(new ArrangementTuning(0, 0, 0, 0, 0, 0, 0, 0), cached);
    }
}
