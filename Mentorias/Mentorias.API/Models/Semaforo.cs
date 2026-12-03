using System;
using System.Collections.Generic;

namespace Mentorias.API.Models;

public partial class Semaforo
{
    public int Idsemaforo { get; set; }

    public string Semaforo1 { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? Color { get; set; }

    public virtual ICollection<Mentorium> Mentoria { get; set; } = new List<Mentorium>();
}
