using SIGEBI.Domain.Base;

namespace SIGEBI.Domain.Entities.Books;

public class Autor : Entity
{
    public string Nombre { get; set; } = string.Empty;
}