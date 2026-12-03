using System.Collections.Generic;

namespace Mentorias.Domain
{
    public class EstadoMentoria
    {
        public int IdEstado { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;

        public ICollection<Mentoria> Mentorias { get; set; } = new List<Mentoria>();
    }
}