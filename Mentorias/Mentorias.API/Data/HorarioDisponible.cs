using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mentorias.API.Data;

[Table("HorarioDisponible")]
public class HorarioDisponible
{
    [Key]
    [Column("idhorario")]
    public int IdHorario { get; set; }

    [Column("dia_semana")]
    public byte DiaSemana { get; set; }

    [Column("hora_inicio")]
    public TimeOnly HoraInicio { get; set; }

    [Column("hora_fin")]
    public TimeOnly HoraFin { get; set; }

    [Column("activo")]
    public bool Activo { get; set; } = true;

    [Required]
    [MaxLength(10)]
    [Column("idmentor")]
    public string IdMentor { get; set; } = string.Empty;
}
