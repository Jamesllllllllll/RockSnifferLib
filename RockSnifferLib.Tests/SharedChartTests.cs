using Newtonsoft.Json;
using Rocksmith2014PsarcLib.Psarc;
using Rocksmith2014PsarcLib.Psarc.Models.Json;
using Xunit;

namespace RockSnifferLib.Tests;

public sealed class SharedChartTests
{
    [Fact]
    public void UsesTerrainAssetInsteadOfShowlightsForSharedCharts()
    {
        var manifest = JsonConvert.DeserializeObject<SongArrangement>("""
            {"Entries":{"id":{"Attributes":{
                "ExtendedRange":{"Version":1},
                "SongXml":"urn:application:xml:showlights",
                "SongAsset":"urn:application:physx-terrain:lead",
                "Tuning":{"string0":0,"string1":0,"string2":0,"string3":0,
                          "string4":0,"string5":0,"string6":-1,"string7":2}
            }}}}
            """)!;
        var attributes = manifest.Attributes;
        Assert.Equal("songs/bin/generic/lead.tpx", PsarcFile.GetArrangementSngPath(attributes));
        Assert.Equal(1, attributes.ExtendedRange?.Version);
        Assert.Equal(-1, attributes.Tuning.Offsets[6]);
        Assert.Equal(2, attributes.Tuning.Offsets[7]);
    }

    [Fact]
    public void ReadsFiveStringBassInStringOrder()
    {
        var tuning = JsonConvert.DeserializeObject<SongArrangement.ArrangementAttributes.ArrangementTuning>(
            """{"stringCount":5,"string4":0,"string2":1,"string0":-2,"string3":0,"string1":0}""")!;
        Assert.Equal(new[] { -2, 0, 1, 0, 0 }, tuning.Offsets);
    }

    [Theory]
    [InlineData("{\"string0\":0,\"string2\":0}")]
    [InlineData("{\"string0\":0.5}")]
    public void RejectsMissingOrFractionalOffsets(string json)
    {
        Assert.Throws<JsonSerializationException>(() =>
            JsonConvert.DeserializeObject<SongArrangement.ArrangementAttributes.ArrangementTuning>(json));
    }

    [Fact]
    public void StockChartStillUsesSongXml()
    {
        var attributes = new SongArrangement.ArrangementAttributes { SongXml = "urn:application:xml:bass" };
        Assert.Equal("songs/bin/generic/bass.sng", PsarcFile.GetArrangementSngPath(attributes));
        Assert.Null(attributes.ExtendedRange);
    }
}
