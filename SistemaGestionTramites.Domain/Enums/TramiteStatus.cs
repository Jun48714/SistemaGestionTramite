namespace SistemaGestionTramites.Domain.Enums;

public enum TramiteStatus : byte
{
    CREADO = 1,
    EN_PROCESO = 2,
    EN_SUBSANACION = 3,
    RECHAZADO = 4,
    FINALIZADO = 5,
    CANCELADO = 6
}

