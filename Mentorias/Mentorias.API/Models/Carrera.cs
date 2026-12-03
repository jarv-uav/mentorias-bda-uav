using System;
using System.Collections.Generic;

namespace Mentorias.API.Models;

public partial class Carrera
{
    public int Idcarrera { get; set; }

    public string Nombre { get; set; } = null!;

    public bool Estado { get; set; }

    public int Idescuela { get; set; }

    public virtual ICollection<Alumno> Alumnos { get; set; } = new List<Alumno>();

    public virtual Escuela IdescuelaNavigation { get; set; } = null!;

    public virtual ICollection<Mentor> Mentors { get; set; } = new List<Mentor>();

    public virtual ICollection<Mentor> Mentoridmentors { get; set; } = new List<Mentor>();
}
