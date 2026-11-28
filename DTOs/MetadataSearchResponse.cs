public class MetadataSearchResponse
{
    public SearchAlbumResponse Albums { get; set; }
    public SearchAssetResponse Assets { get; set; }
}

// Asset Responses
public class SearchAssetResponse
{
    public int Count { get; set; }
    public List<SearchFacetResponse> Facets { get; set; }
    public List<AssetResponse> Items { get; set; }
    public string NextCursor { get; set; }
}

public class AssetResponse
{
    public string Checksum { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public Guid? DuplicateId { get; set; }
    public double? Duration { get; set; }
    public ExifResponseDto? ExifInfo { get; set; }
    public DateTime FileCreatedAt { get; set; }
    public DateTime FileModifiedAt { get; set; }
    public bool HasMetadata { get; set; }
    public double? Height { get; set; }
    public Guid Id { get; set; }
    public bool IsArchived { get; set; }
    public bool IsEdited { get; set; }
    public bool IsFavorite { get; set; }
    public bool IsOffline { get; set; }
    public bool IsTrashed { get; set; }
    public Guid? LibraryId { get; set; }
    public string? LivePhotoVideoId { get; set; }
    public DateTime LocalDateTime { get; set; }
    public string OriginalFileName { get; set; } = "";
    public string? OriginalMimeType { get; set; }
    public string OriginalPath { get; set; } = "";
    public UserResponse Owner { get; set; }
    public Guid OwnerId { get; set; }
    public List<dynamic>? People { get; set; }
    public bool? Resized { get; set; }
    public AssetStackResponseDto? Stack { get; set; }
    public List<TagResponseDto>? Tags { get; set; }
    public string? Thumbhash { get; set; }
    public AssetTypeEnum Type { get; set; }
    public DateTime UpdatedAt { get; set; }
    public AssetVisibility Visibility { get; set; }
    public double? Width { get; set; }
}

public class ExifResponseDto
{
    public string? City { get; set; }
    public string? Country { get; set; }
    public DateTime? DateTimeOriginal { get; set; }
    public string? Description { get; set; }
    public double? ExifImageHeight { get; set; }
    public double? ExifImageWidth { get; set; }
    public string? ExposureTime { get; set; }
    public double? FNumber { get; set; }
    public double? FileSizeInByte { get; set; }
    public double? FocalLength { get; set; }
    public double? Iso { get; set; }
    public double? Latitude { get; set; }
    public string? LensModel { get; set; }
    public double? Longitude { get; set; }
    public string? Make { get; set; }
    public string? Model { get; set; }
    public DateTime? ModifyDate { get; set; }
    public string? Orientation { get; set; }
    public string? ProjectionType { get; set; }
    public double? Rating { get; set; }
    public string? State { get; set; }
    public string? TimeZone { get; set; }
}

public class AssetStackResponseDto
{
    public int AssetCount { get; set; }
    public Guid Id { get; set; }
    public Guid PrimaryAssetId { get; set; }
}

public class TagResponseDto
{
    public string Color { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ParentId { get; set; }
    public DateTime UpdatredAt { get; set; }
    public string Value { get; set; }
}



// Album Responses
public class SearchAlbumResponse
{
    public int Count { get; set; }
    public List<SearchFacetResponse> Facets { get; set; }
    public List<AlbumResponse> Items { get; set; }
    public int Total { get; set; }
}

public class SearchFacetResponse
{
    public List<SearchFacetCountResponse> Counts { get; set; }
    public string FieldName { get; set; }
}

public class SearchFacetCountResponse
{
    public int Count { get; set; }
    public string Value { get; set; }
}