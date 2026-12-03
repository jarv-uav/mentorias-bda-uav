using System.Collections.Generic;

namespace Mentorias.Domain
{
    public class Mentor
    {
        public string IdMentor { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string ApellidoPaterno { get; set; } = string.Empty;
        public string ApellidoMaterno { get; set; } = string.Empty;
        public string CorreoInstitucional { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public bool Estado { get; set; }

        public ICollection<CarreraMentor> CarreraMentores { get; set; } = new List<CarreraMentor>();
        public ICollection<HorarioDisponible> HorariosDisponibles { get; set; } = new List<HorarioDisponible>();
        public ICollection<Mentoria> Mentorias { get; set; } = new List<Mentoria>();
    }
}