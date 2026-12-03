using System;
using System.Collections.Generic;

namespace Mentorias.API.Models;

public partial class Coordinacion
{
    public int Idcoordinador { get; set; }

    public string Nombre { get; set; } = null!;

    public string ApellidoPaterno { get; set; } = null!;

    public string? ApellidoMaterno { get; set; }

    public string CorreoInstitucional { get; set; } = null!;
}
