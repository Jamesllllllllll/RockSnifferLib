using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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
        Assert.Equal("songs/bin/generic/lead.tpx", attributes.ChartPath);
        Assert.Equal(1, attributes.ExtendedRange?.Version);
        Assert.Equal(-1, attributes.Tuning.String6);
        Assert.Equal(2, attributes.Tuning.String7);
    }

    [Fact]
    public void FiveStringBassDoesNotGainAnExtraStringOnRoundTrip()
    {
        var tuning = JsonConvert.DeserializeObject<SongArrangement.ArrangementAttributes.ArrangementTuning>(
            """{"string0":-2,"string1":0,"string2":0,"string3":0,"string4":0}""")!;
        Assert.Equal(5, JObject.FromObject(tuning).Count);
    }

    [Fact]
    public void StockChartStillUsesSongXml()
    {
        var attributes = new SongArrangement.ArrangementAttributes { SongXml = "urn:application:xml:bass" };
        Assert.Equal("songs/bin/generic/bass.sng", attributes.ChartPath);
        Assert.Null(attributes.ExtendedRange);
    }
}
