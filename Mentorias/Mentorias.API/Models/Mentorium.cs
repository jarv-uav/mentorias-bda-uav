using System;
using System.Collections.Generic;

namespace Mentorias.API.Models;

public partial class Mentorium
{
    public int Idmentoria { get; set; }

    public DateOnly FechaPropuesta { get; set; }

    public TimeOnly HoraPropuesta { get; set; }

    public int? Motivo { get; set; }

    public bool Presencial { get; set; }

    public string? Observaciones { get; set; }

    public int Idestado { get; set; }

    public int Idsemaforo { get; set; }

    public int Idalumno { get; set; }

    public int Idmentor { get; set; }

    public virtual Alumno IdalumnoNavigation { get; set; } = null!;

    public virtual EstadoMentorium IdestadoNavigation { get; set; } = null!;

    public virtual Mentor IdmentorNavigation { get; set; } = null!;

    public virtual Semaforo IdsemaforoNavigation { get; set; } = null!;
}
