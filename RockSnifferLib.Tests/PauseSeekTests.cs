using System.Reflection;
using System.Runtime.CompilerServices;
using RockSnifferLib.RSHelpers;
using RockSnifferLib.Sniffing;
using Xunit;

namespace RockSnifferLib.Tests;

public class PauseSeekTests
{
    [Theory]
    [InlineData(13.158f, SnifferState.SONG_PAUSED)]
    [InlineData(12.658f, SnifferState.SONG_PLAYING)]
    [InlineData(13.658f, SnifferState.SONG_PLAYING)]
    public void ResumeRequiresMovementFromTheLastPausedSeek(float timer, SnifferState expected)
    {
        // Only exercise the state machine. The normal constructor needs a game process.
        var sniffer = (Sniffer)RuntimeHelpers.GetUninitializedObject(typeof(Sniffer));
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        void Set(string name, object value) =>
            typeof(Sniffer).GetField(name, flags)!.SetValue(sniffer, value);
        var update = typeof(Sniffer).GetMethod("UpdateState", flags)!;
        var readout = new RSMemoryReadout { songTimer = 7.311f, isPaused = true, pauseMenuMode = 2 };
        Set("currentMemoryReadout", readout);
        Set("currentCDLCDetails", new SongDetails { songLength = 206 });
        Set("initTime", 2f);
        sniffer.currentState = SnifferState.SONG_PLAYING;
        update.Invoke(sniffer, null);
        Assert.Equal(SnifferState.SONG_PAUSED, sniffer.currentState);

        foreach (var seek in new[] { 25.869f, 13.158f })
        {
            readout.songTimer = seek;
            update.Invoke(sniffer, null);
            Assert.Equal(SnifferState.SONG_PAUSED, sniffer.currentState);
        }

        readout.isPaused = false;
        readout.pauseMenuMode = 0;
        readout.songTimer = timer;
        update.Invoke(sniffer, null);
        Assert.Equal(expected, sniffer.currentState);
    }
}
