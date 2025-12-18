using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Infrastructure.Services;

/// <summary>
/// Generador de códigos de ticket únicos usando tabla TicketSequence
/// Formato: T-{YYYY}-{000000}
/// </summary>
public class TicketCodeGenerator
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly ILogger<TicketCodeGenerator> _logger;

    public TicketCodeGenerator(
        SistemaGestionTramitesDbContext context,
        ILogger<TicketCodeGenerator> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Genera un código de ticket único en una transacción con UPDLOCK/HOLDLOCK
    /// </summary>
    public async Task<string> GenerateTicketCodeAsync(CancellationToken cancellationToken = default)
    {
        var year = DateTime.UtcNow.Year;

        // Evitar transacciones anidadas: si ya hay una transacción activa, reutilizarla
        var hasAmbientTransaction = _context.Database.CurrentTransaction != null;
        await using var transaction = hasAmbientTransaction
            ? null
            : await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            // SELECT con UPDLOCK/HOLDLOCK usando FromSqlRaw
            var sequence = await _context.TicketSequences
                .FromSqlRaw(
                    "SELECT * FROM TicketSequence WITH (UPDLOCK, HOLDLOCK) WHERE SequenceYear = {0}",
                    year)
                .FirstOrDefaultAsync(cancellationToken);

            if (sequence == null)
            {
                // Si no existe, crear nuevo registro
                sequence = new TicketSequence
                {
                    SequenceYear = year,
                    NextValue = 1
                };
                _context.TicketSequences.Add(sequence);
            }
            else
            {
                // Incrementar NextValue
                sequence.NextValue++;
            }

            await _context.SaveChangesAsync(cancellationToken);

            if (transaction != null)
                await transaction.CommitAsync(cancellationToken);

            // Formatear: T-{YYYY}-{000000}
            var ticketCode = $"T-{year}-{sequence.NextValue:000000}";
            
            _logger.LogInformation("Ticket code generado: {TicketCode}", ticketCode);
            return ticketCode;
        }
        catch (Exception ex)
        {
            if (transaction != null)
                await transaction.RollbackAsync(cancellationToken);

            _logger.LogError(ex, "Error al generar ticket code");
            throw;
        }
    }
}

