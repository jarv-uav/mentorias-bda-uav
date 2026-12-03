using System;
using System.Collections.Generic;

namespace Mentorias.Domain
{
    public class Alumno
    {
        public string IdAlumno { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string ApellidoPaterno { get; set; } = string.Empty;
        public string ApellidoMaterno { get; set; } = string.Empty;
        public DateOnly FechaNacimiento { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public string CorreoInstitucional { get; set; } = string.Empty;
        public int Semestre { get; set; }
        public bool Foraneo { get; set; }
        public bool Becado { get; set; }
        public bool Estado { get; set; }
        public int IdCarrera { get; set; }

        public Carrera Carrera { get; set; } = null!;
        public ICollection<Mentoria> Mentorias { get; set; } = new List<Mentoria>();
    }
}