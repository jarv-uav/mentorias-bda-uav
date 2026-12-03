using System;

namespace Mentorias.Domain
{
    public class Mentoria
    {
        public int IdMentoria { get; set; }
        public DateOnly FechaPropuesta { get; set; }
        public TimeOnly HoraPropuesta { get; set; }
        public int? Motivo { get; set; }
        public bool Presencial { get; set; }
        public string? Observaciones { get; set; }
        public int IdEstado { get; set; }
        public int IdSemaforo { get; set; }
        public string IdAlumno { get; set; } = string.Empty;
        public string IdMentor { get; set; } = string.Empty;

        public EstadoMentoria EstadoMentoria { get; set; } = null!;
        public Semaforo Semaforo { get; set; } = null!;
        public Alumno Alumno { get; set; } = null!;
        public Mentor Mentor { get; set; } = null!;
    }
}