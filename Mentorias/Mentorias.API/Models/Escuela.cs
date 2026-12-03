using System;
using System.Collections.Generic;

namespace Mentorias.API.Models;

public partial class Escuela
{
    public int Idescuela { get; set; }

    public string Nombre { get; set; } = null!;

    public bool Estado { get; set; }

    public virtual ICollection<Carrera> Carreras { get; set; } = new List<Carrera>();
}
