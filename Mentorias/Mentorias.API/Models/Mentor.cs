using System;
using System.Collections.Generic;

namespace Mentorias.API.Models;

public partial class Mentor
{
    public int Idmentor { get; set; }

    public string Nombre { get; set; } = null!;

    public string ApellidoPaterno { get; set; } = null!;

    public string? ApellidoMaterno { get; set; }

    public string CorreoInstitucional { get; set; } = null!;

    public string? Telefono { get; set; }

    public bool Estado { get; set; }

    public int Idcarrera { get; set; }

    public virtual ICollection<HorarioDisponible> HorarioDisponibles { get; set; } = new List<HorarioDisponible>();

    public virtual Carrera IdcarreraNavigation { get; set; } = null!;

    public virtual ICollection<Mentorium> Mentoria { get; set; } = new List<Mentorium>();

    public virtual ICollection<Carrera> Carreraidcarreras { get; set; } = new List<Carrera>();
}
