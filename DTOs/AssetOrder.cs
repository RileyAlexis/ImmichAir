using System.Text.Json.Serialization;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum AssetOrder
{
    Asc,
    Desc
}