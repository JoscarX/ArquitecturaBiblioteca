using SIGEBI.Domain.Base;

namespace SIGEBI.Domain.Entities.Audit;

public class Auditoria : AuditEntity
{
    public string Entidad { get; set; } = string.Empty;

    public Guid EntidadId { get; set; }

    public string Accion { get; set; } = string.Empty;

    public string Usuario { get; set; } = string.Empty;

    public string Detalle { get; set; } = string.Empty;

    public DateTime FechaEvento { get; set; } = DateTime.Now;
}