public class AlbumResponse
{
    public string AlbumName { get; set; }
    public string AlbumThumbnailAssetId { get; set; }
    public List<AlbumUserResponse> AlbumUsers { get; set; }
    public int AssetCount { get; set; }
    public List<ContributorCountResponse> ContributorCounts { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Description { get; set; }
    public DateTime EndDate { get; set; }
    public bool HasSharedLink { get; set; }
    public string Id { get; set; }
    public bool IsActivityEnabled { get; set; }
    public DateTime LastModifiedAssetTimestamp { get; set; }
    public AssetOrder Order { get; set; }
    public bool Shared { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime UpdatedAt { get; set; }


}