using System.Collections.Generic;

namespace Mentorias.Domain
{
    public class Carrera
    {
        public int IdCarrera { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool Estado { get; set; }
        public int IdEscuela { get; set; }

        public Escuela Escuela { get; set; } = null!;
        public ICollection<Alumno> Alumnos { get; set; } = new List<Alumno>();
        public ICollection<CarreraMentor> CarreraMentores { get; set; } = new List<CarreraMentor>();
    }
}