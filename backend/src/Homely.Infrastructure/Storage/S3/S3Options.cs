namespace Homely.Infrastructure.Storage.S3;

public sealed class S3Options
{
    public const string SectionName = "AWSBucket";
    public string Bucket { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string AccessKey { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
}