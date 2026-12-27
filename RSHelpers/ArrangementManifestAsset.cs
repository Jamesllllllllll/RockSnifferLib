using System.IO;
using Newtonsoft.Json;
using Rocksmith2014PsarcLib.Psarc.Asset;
using Rocksmith2014PsarcLib.Psarc.Models.Json;

namespace RockSnifferLib.RSHelpers
{
    internal sealed class ArrangementManifestAsset : PsarcAsset
    {
        public SongArrangement? JsonObject { get; private set; }

        public override void ReadFrom(MemoryStream stream)
        {
            var start = stream.Position;
            var manifest = new JsonObjectAsset<SongArrangement>();
            try
            {
                manifest.ReadFrom(stream);
                JsonObject = manifest.JsonObject;
            }
            catch (JsonSerializationException)
            {
                // Some vocal charts explicitly set instrument-only numeric fields to null.
                // Keep the normal parser and its strict validation for every instrument.
                using var copy = new MemoryStream(stream.ToArray());
                copy.Position = start;
                using var reader = new StreamReader(copy);
                using var json = new JsonTextReader(reader);
                var serializer = new JsonSerializer
                {
                    TypeNameHandling = TypeNameHandling.None,
                    MetadataPropertyHandling = MetadataPropertyHandling.Ignore,
                    NullValueHandling = NullValueHandling.Ignore
                };
                var recovered = serializer.Deserialize<SongArrangement>(json);
                if (recovered?.Attributes?.ArrangementName != "Vocals")
                    throw;
                JsonObject = recovered;
            }
        }
    }
}
