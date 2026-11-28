using System.Text.Json.Serialization;


[JsonConverter(typeof(JsonStringEnumConverter))]
public enum AlbumUserRole
{
    Editor,
    Owner,
    Viewer
}