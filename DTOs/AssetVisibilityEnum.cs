using System.Text.Json.Serialization;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum AssetVisibility
{
    archive, timeline, hidden, locked
}