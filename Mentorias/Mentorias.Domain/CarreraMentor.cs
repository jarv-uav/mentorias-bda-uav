namespace Mentorias.Domain
{
    public class CarreraMentor
    {
        public int CarreraIdCarrera { get; set; }
        public string MentorIdMentor { get; set; } = string.Empty;

        public Carrera Carrera { get; set; } = null!;
        public Mentor Mentor { get; set; } = null!;
    }
}