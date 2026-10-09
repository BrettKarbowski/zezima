namespace Capstone2026.Server.Services
{
    public sealed class LocalFileStorage : IFileStorage
    {
        private readonly string _rootPath;

        public LocalFileStorage(IConfiguration configuration)
        {
            var configuredPath =
                configuration["Storage:Local:RootPath"];

            _rootPath = Path.GetFullPath(
                string.IsNullOrWhiteSpace(configuredPath)
                    ? Path.Combine(
                        AppContext.BaseDirectory,
                        "storage")
                    : configuredPath);

            Directory.CreateDirectory(_rootPath);
        }

        public async Task SaveAsync(
            Stream content,
            string storageKey,
            CancellationToken cancellationToken = default)
        {
            var path = GetSafePath(storageKey);

            Directory.CreateDirectory(
                Path.GetDirectoryName(path)!);

            await using var output = new FileStream(
                path,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 81920,
                useAsync: true);

            await content.CopyToAsync(
                output,
                cancellationToken);
        }

        public Task<Stream> OpenAsync(
            string storageKey,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            Stream stream = new FileStream(
                GetSafePath(storageKey),
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 81920,
                useAsync: true);

            return Task.FromResult(stream);
        }

        public Task DeleteAsync(
            string storageKey,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var path = GetSafePath(storageKey);

            if (File.Exists(path))
            {
                File.Delete(path);
            }

            return Task.CompletedTask;
        }

        private string GetSafePath(string storageKey)
        {
            var normalizedKey = storageKey
                .Replace('/', Path.DirectorySeparatorChar)
                .Replace('\\', Path.DirectorySeparatorChar);

            var fullPath = Path.GetFullPath(
                Path.Combine(_rootPath, normalizedKey));

            var rootWithSeparator =
                _rootPath.TrimEnd(
                    Path.DirectorySeparatorChar,
                    Path.AltDirectorySeparatorChar)
                + Path.DirectorySeparatorChar;

            if (!fullPath.StartsWith(
                    rootWithSeparator,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Invalid storage key.");
            }

            return fullPath;
        }
    }
}