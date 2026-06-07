using SIGEBI.Domain.Base;

namespace SIGEBI.Domain.Entities.Books;

public class Ejemplar : Entity
{
    public Guid LibroId { get; set; }

    public bool Disponible { get; set; }
}