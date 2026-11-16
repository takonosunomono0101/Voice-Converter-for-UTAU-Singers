namespace UTAUVoiceConverter.Services
{
    public sealed class UpdateRelease
    {
        public required string TagName { get; init; }
        public required Uri DownloadUri { get; init; }
        public required string Sha256 { get; init; }
    }
}
