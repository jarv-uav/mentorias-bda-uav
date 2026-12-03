using System;

namespace Mentorias.Domain
{
    public class HorarioDisponible
    {
        public int IdHorario { get; set; }
        public string DiaSemana { get; set; } = string.Empty;
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
        public DateOnly Fecha { get; set; }
        public int Periodo { get; set; }
        public bool Estado { get; set; }
        public string IdMentor { get; set; } = string.Empty;

        public Mentor Mentor { get; set; } = null!;
    }
}