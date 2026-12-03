namespace Mentorias.Domain
{
    public class Coordinacion
    {
        public string IdCoordinador { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string ApellidoPaterno { get; set; } = string.Empty;
        public string? ApellidoMaterno { get; set; }
        public string CorreoInstitucional { get; set; } = string.Empty;
        public bool Estado { get; set; }
    }
}