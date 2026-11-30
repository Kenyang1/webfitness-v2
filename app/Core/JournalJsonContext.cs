using System.Text.Json.Serialization;
namespace WebFitness.Core;
[JsonSerializable(typeof(List<Workout>))]
internal partial class JournalJsonContext : JsonSerializerContext { }
