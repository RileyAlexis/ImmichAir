using System.Text.Json.Serialization;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum AssetTypeEnum
{
    IMAGE, VIDEO, AUDIO, OTHER
}