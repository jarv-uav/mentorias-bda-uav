using System.Collections.Generic;

namespace Mentorias.Domain
{
    public class Semaforo
    {
        public int IdSemaforo { get; set; }
        public string SemaforoNombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string? Color { get; set; }

        public ICollection<Mentoria> Mentorias { get; set; } = new List<Mentoria>();
    }
}