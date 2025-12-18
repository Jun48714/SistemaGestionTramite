using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using SistemaGestionTramites.Domain.Interfaces;

namespace SistemaGestionTramites.Infrastructure.Storage;

public class LocalFileStorage : IFileStorage
{
    private readonly string _rootPath;

    public LocalFileStorage(IConfiguration configuration)
    {
        _rootPath = configuration["Storage:LocalRootPath"] ?? "./storage";
        if (!Directory.Exists(_rootPath))
        {
            Directory.CreateDirectory(_rootPath);
        }
    }

    public async Task<(string StoragePath, string Sha256)> SaveFileAsync(
        Guid tramiteId,
        Guid documentId,
        string fileName,
        Stream fileStream,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var year = now.Year;
        var month = now.Month.ToString("D2");
        
        var tramiteFolder = Path.Combine(_rootPath, tramiteId.ToString(), year.ToString(), month);
        Directory.CreateDirectory(tramiteFolder);

        var fileExtension = Path.GetExtension(fileName);
        var storageFileName = $"{documentId}_{fileName}";
        var storagePath = Path.Combine(tramiteFolder, storageFileName);
        var relativePath = Path.Combine(tramiteId.ToString(), year.ToString(), month, storageFileName);

        using var fileStreamOut = new FileStream(storagePath, FileMode.Create, FileAccess.Write);
        using var sha256 = SHA256.Create();
        
        var buffer = new byte[8192];
        int bytesRead;
        long totalBytesRead = 0;

        while ((bytesRead = await fileStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken)) > 0)
        {
            await fileStreamOut.WriteAsync(buffer, 0, bytesRead, cancellationToken);
            sha256.TransformBlock(buffer, 0, bytesRead, null, 0);
            totalBytesRead += bytesRead;
        }

        sha256.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
        var hashBytes = sha256.Hash ?? Array.Empty<byte>();
        var sha256String = BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();

        return (relativePath, sha256String);
    }

    public Task<Stream> GetFileAsync(string storagePath, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_rootPath, storagePath);
        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException($"File not found: {storagePath}");
        }

        var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        return Task.FromResult<Stream>(fileStream);
    }

    public Task<bool> DeleteFileAsync(string storagePath, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_rootPath, storagePath);
        if (!File.Exists(fullPath))
        {
            return Task.FromResult(false);
        }

        try
        {
            File.Delete(fullPath);
            return Task.FromResult(true);
        }
        catch
        {
            return Task.FromResult(false);
        }
    }
}

