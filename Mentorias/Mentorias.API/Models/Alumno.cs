using System;
using System.Collections.Generic;

namespace Mentorias.API.Models;

public partial class Alumno
{
    public int Idalumno { get; set; }

    public string Nombre { get; set; } = null!;

    public string ApellidoPaterno { get; set; } = null!;

    public string? ApellidoMaterno { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    public string? Telefono { get; set; }

    public string CorreoInstitucional { get; set; } = null!;

    public string Semestre { get; set; } = null!;

    public bool Foraneo { get; set; }

    public bool Becado { get; set; }

    public bool Estado { get; set; }

    public int Idcarrera { get; set; }

    public virtual Carrera IdcarreraNavigation { get; set; } = null!;

    public virtual ICollection<Mentorium> Mentoria { get; set; } = new List<Mentorium>();
}
