namespace Capstone2026.Server.Models
{
    public class AttachmentMetadata
    {
        public Guid Id { get; set; }

        public string FileName { get; set; } = null!;

        public string ContentType { get; set; } = null!;

        public long Size { get; set; }

        public string StorageKey { get; set; } = null!;

        public int UploadedById { get; set; }

        public DateTime UploadedAt { get; set; }
    }
}
