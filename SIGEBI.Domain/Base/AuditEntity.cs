using System;
using System.Collections.Generic;
using System.Text;

namespace SIGEBI.Domain.Base
{
    public abstract class AuditEntity : Entity
    {
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime? FechaModificacion { get; set; }

        public string CreadoPor { get; set; } = string.Empty;

        public string? ModificadoPor { get; set; }
    }
}
