using Azure;
using Azure.Storage.Blobs;

namespace Capstone2026.Server.Services
{
    public sealed class AzureBlobFileStorage : IFileStorage
    {
        private readonly BlobContainerClient _container;

        /// <summary>
        /// Initializes a new instance of the <see cref="AzureBlobFileStorage"/> class.
        /// </summary>
        /// <param name="blobServiceClient">The client used to access Azure Blob Storage.</param>
        /// <param name="configuration">The configuration containing the Azure Blob container name.</param>
        /// <exception cref="InvalidOperationException">The Azure Blob container name is not configured.</exception>
        public AzureBlobFileStorage(BlobServiceClient blobServiceClient, IConfiguration configuration)
        {
            var containerName = configuration["Storage:Azure:ContainerName"];

            if (string.IsNullOrWhiteSpace(containerName))
            {
                throw new InvalidOperationException("Azure Blob container name is not configured.");
            }

            _container = blobServiceClient.GetBlobContainerClient(containerName);
        }

        /// <summary>
        /// Uploads content to blob storage under the specified key.
        /// </summary>
        /// <remarks>The upload does not overwrite an existing blob.</remarks>
        /// <param name="content">The content to upload.</param>
        /// <param name="storageKey">The key identifying the blob.</param>
        /// <param name="cancellationToken">A token to cancel the upload.</param>
        /// <returns>A task that represents the asynchronous upload operation.</returns>
        public async Task SaveAsync(Stream content, string storageKey, CancellationToken cancellationToken = default)
        {
            var blob = _container.GetBlobClient(storageKey);

            await blob.UploadAsync(content, overwrite: false, cancellationToken: cancellationToken);
        }

        /// <summary>
        /// Opens a readable stream for the blob identified by the storage key.
        /// </summary>
        /// <param name="storageKey">The key identifying the blob to open.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A stream containing the blob's content.</returns>
        /// <exception cref="FileNotFoundException">The blob identified by <paramref name="storageKey"/> was not found.</exception>
        public async Task<Stream> OpenAsync(string storageKey, CancellationToken cancellationToken = default)
        {
            var blob = _container.GetBlobClient(storageKey);

            try
            {
                var response = await blob.DownloadStreamingAsync(cancellationToken: cancellationToken);

                return response.Value.Content;
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                throw new FileNotFoundException("Attachment not found in Azure Blob Storage.", storageKey, ex);
            }
        }

        /// <summary>
        /// Deletes the blob identified by the storage key, if it exists.
        /// </summary>
        /// <param name="storageKey">The key identifying the blob to delete.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A task that represents the asynchronous delete operation.</returns>
        public async Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default)
        {
            var blob = _container.GetBlobClient(storageKey);

            await blob.DeleteIfExistsAsync(cancellationToken: cancellationToken);
        }
    }
}
