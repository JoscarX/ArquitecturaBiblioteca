using SIGEBI.Domain.Base;

namespace SIGEBI.Domain.Entities.Loans;

public class Prestamo : Entity
{
    public Guid UsuarioId { get; set; }

    public Guid EjemplarId { get; set; }

    public DateTime FechaPrestamo { get; set; }

    public DateTime FechaLimite { get; set; }
}