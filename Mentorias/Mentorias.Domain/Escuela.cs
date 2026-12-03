using System.Collections.Generic;

namespace Mentorias.Domain
{
    public class Escuela
    {
        public int IdEscuela { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool Estado { get; set; }

        public ICollection<Carrera> Carreras { get; set; } = new List<Carrera>();
    }
}