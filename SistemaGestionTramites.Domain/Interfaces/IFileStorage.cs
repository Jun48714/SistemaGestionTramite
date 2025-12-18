namespace SistemaGestionTramites.Domain.Interfaces;

public interface IFileStorage
{
    Task<(string StoragePath, string Sha256)> SaveFileAsync(
        Guid tramiteId,
        Guid documentId,
        string fileName,
        Stream fileStream,
        CancellationToken cancellationToken = default);

    Task<Stream> GetFileAsync(string storagePath, CancellationToken cancellationToken = default);

    Task<bool> DeleteFileAsync(string storagePath, CancellationToken cancellationToken = default);
}

