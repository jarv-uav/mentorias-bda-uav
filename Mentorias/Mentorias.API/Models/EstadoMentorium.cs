using System;
using System.Collections.Generic;

namespace Mentorias.API.Models;

public partial class EstadoMentorium
{
    public int Idestado { get; set; }

    public string Estado { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual ICollection<Mentorium> Mentoria { get; set; } = new List<Mentorium>();
}
