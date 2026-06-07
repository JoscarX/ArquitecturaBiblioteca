using SIGEBI.Domain.Base;

namespace SIGEBI.Domain.Entities.Books;

public class Categoria : Entity
{
    public string Nombre { get; set; } = string.Empty;
}