namespace Capstone2026.Server.Services
{
    public interface IFileStorage
    {
        Task SaveAsync(Stream content, string storageKey, CancellationToken cancellationToken = default);

        Task<Stream> OpenAsync(string storageKey, CancellationToken cancellationToken = default);

        Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default);
    }
}