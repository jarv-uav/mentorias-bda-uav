using System;
using System.Collections.Generic;

namespace Mentorias.API.Models;

public partial class HorarioDisponible
{
    public int Idhorario { get; set; }

    public string DiaSemana { get; set; } = null!;

    public TimeOnly HoraInicio { get; set; }

    public TimeOnly HoraFin { get; set; }

    public DateOnly? Fecha { get; set; }

    public int? Periodo { get; set; }

    public bool Estado { get; set; }

    public int Idmentor { get; set; }

    public virtual Mentor IdmentorNavigation { get; set; } = null!;
}
