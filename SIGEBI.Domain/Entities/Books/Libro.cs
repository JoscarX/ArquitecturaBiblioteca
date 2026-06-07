using SIGEBI.Domain.Base;

namespace SIGEBI.Domain.Entities.Books;

public class Libro : Entity
{
    public string Titulo { get; set; } = string.Empty;

    public string ISBN { get; set; } = string.Empty;

    public Autor Autor { get; set; }

    public Categoria Categoria { get; set; }
}