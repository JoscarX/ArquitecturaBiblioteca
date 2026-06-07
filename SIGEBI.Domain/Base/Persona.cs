
using SIGEBI.Domain.Base;

namespace SIGEBI.Domain.Entities.Users;

public abstract class Persona : Entity
{
    public string Nombre { get; set; } = string.Empty;

    public string Apellido { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;
}
