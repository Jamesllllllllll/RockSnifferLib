using System.Reflection;
using System.Runtime.CompilerServices;
using RockSnifferLib.Cache;
using RockSnifferLib.RSHelpers;
using RockSnifferLib.Sniffing;
using Xunit;

namespace RockSnifferLib.Tests;

public sealed class MidSongAttachTests
{
    private static SongDetails Song(string id) => new()
    {
        songID = id, songName = id, songLength = 240,
        arrangements = [new ArrangementDetails
        {
            arrangementID = "rhythm",
            type = "Rhythm",
            tuning = new ArrangementTuning(0, 0, 0, 0, 0, 0, 0, 0),
        }],
    };

    private static MemoryCache Catalog()
    {
        var cache = new MemoryCache();
        cache.Add("first.psarc", new() { ["first"] = Song("first") });
        return cache;
    }

    private static RSMemoryReadout Frame() => new()
    {
        gameStage = "las_game", songTimer = 123, arrangementID = "RHYTHM",
    };

    [Theory]
    [InlineData("las_game", false)]
    [InlineData("las_pause", true)]
    [InlineData("las_pause", false)]
    public void RecoversFromExactArrangementAfterScan(string stage, bool paused)
    {
        var frame = Frame();
        frame.gameStage = stage;
        frame.isPaused = paused;
        RSMemoryReader.RecoverMissingPreview(frame, null);
        Assert.Empty(frame.songID);
        RSMemoryReader.RecoverMissingPreview(frame, Catalog());
        Assert.Equal("first", frame.songID);
        Assert.Equal(paused, frame.isPaused);
        Assert.Equal(123f, frame.songTimer);
    }

    [Theory]
    [InlineData("las_songs", 123)]
    [InlineData("las_songreview", 123)]
    [InlineData("split_game", 123)]
    [InlineData("las_game", 0)]
    [InlineData("las_game", 300)]
    [InlineData("las_game", float.NaN)]
    public void RejectsStaleOrInvalidGameplay(string stage, float timer)
    {
        var frame = Frame();
        frame.gameStage = stage;
        frame.songTimer = timer;
        RSMemoryReader.RecoverMissingPreview(frame, Catalog());
        Assert.Empty(frame.songID);
    }

    [Fact]
    public void NeverOverridesAPreviewOrGuessesBetweenSongs()
    {
        var frame = Frame();
        var cache = Catalog();
        frame.songID = "preview";
        RSMemoryReader.RecoverMissingPreview(frame, cache);
        Assert.Equal("preview", frame.songID);
        frame.songID = "";
        cache.Add("second.psarc", new() { ["second"] = Song("second") });
        RSMemoryReader.RecoverMissingPreview(frame, cache);
        Assert.Empty(frame.songID);
    }

    [Fact]
    public void PausedAttachCanSeekAndResumeWithoutStartingTwice()
    {
        var sniffer = (Sniffer)RuntimeHelpers.GetUninitializedObject(typeof(Sniffer));
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        void Set(string name, object value) =>
            typeof(Sniffer).GetField(name, flags)!.SetValue(sniffer, value);
        void Update() => typeof(Sniffer).GetMethod("UpdateState", flags)!.Invoke(sniffer, null);

        var frame = Frame();
        frame.gameStage = "las_pause";
        frame.songID = "first";
        frame.arrangementID = "rhythm";
        Set("currentMemoryReadout", frame);
        Set("currentCDLCDetails", Song("first"));
        Set("initTime", 123.101f);
        sniffer.currentState = SnifferState.SONG_SELECTED;
        int starts = 0;
        sniffer.OnActualSongStart += (_, _) => starts++;
        Update();
        Assert.Equal(SnifferState.SONG_SELECTED, sniffer.currentState);

        frame.pauseMenuMode = 2;
        frame.isPaused = true;
        Update();
        Assert.Equal(SnifferState.SONG_PAUSED, sniffer.currentState);
        frame.songTimer = 51;
        Update();
        Assert.Equal(SnifferState.SONG_PAUSED, sniffer.currentState);
        frame.pauseMenuMode = 0;
        frame.isPaused = false;
        frame.songTimer = 48;
        Update();
        Assert.Equal(SnifferState.SONG_PLAYING, sniffer.currentState);
        Assert.Equal(1, starts);
    }
}
