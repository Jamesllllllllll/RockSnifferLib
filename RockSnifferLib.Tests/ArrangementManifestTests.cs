using System.Text;
using Newtonsoft.Json;
using RockSnifferLib.RSHelpers;
using Xunit;

namespace RockSnifferLib.Tests;

public sealed class ArrangementManifestTests
{
    private static ArrangementManifestAsset Read(string name, string type)
    {
        string manifest = $$$"""
            {"Entries":{"id":{"Attributes":{
                "ArrangementName":"{{{name}}}", "SongKey":"fixture",
                "SongXml":"urn:application:xml:fixture_vocals",
                "ArrangementType":{{{type}}}, "CentOffset":null, "SongLength":null
            }
            }
            }}
            """;
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(manifest));
        var asset = new ArrangementManifestAsset();
        asset.ReadFrom(stream);
        return asset;
    }

    [Fact]
    public void VocalsCanOmitInstrumentValues()
    {
        var attributes = Read("Vocals", "null").JsonObject!.Attributes;
        Assert.Equal("fixture", attributes.SongKey);
        Assert.Equal("urn:application:xml:fixture_vocals", attributes.SongXml);
        Assert.Equal("Vocals", attributes.ArrangementName);
    }

    [Fact]
    public void InvalidInstrumentValuesStillFail() =>
        Assert.Throws<JsonSerializationException>(() => Read("Lead", "null"));

    [Fact]
    public void WrongTypesStillFailForVocals() =>
        Assert.ThrowsAny<JsonException>(() => Read("Vocals", "\"invalid\""));
}
