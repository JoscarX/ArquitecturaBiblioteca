using SIGEBI.Domain.Base;

namespace SIGEBI.Domain.Entities.Loans;

public class Penalizacion : AuditEntity
{
    public Guid UsuarioId { get; set; }

    public string Motivo { get; set; } = string.Empty;

    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    public bool Activa { get; set; }
}