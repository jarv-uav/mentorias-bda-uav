using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mentorias.API.Data;

[Table("HorarioDisponible")]
public class HorarioDisponible
{
    [Key]
    [Column("idhorario")]
    public int IdHorario { get; set; }

    [Required]
    [MaxLength(3)]
    [Column("dia_semana", TypeName = "varchar(3)")]
    public string DiaSemana { get; set; } = string.Empty;

    [Column("hora_inicio")]
    public TimeOnly HoraInicio { get; set; }

    [Column("hora_fin")]
    public TimeOnly HoraFin { get; set; }

    [Column("fecha")]
    public DateOnly Fecha { get; set; }

    [Required]
    [Column("periodo")]
    public int Periodo { get; set; }

    [Column("estado")]
    public bool Estado { get; set; } = true;

    [Required]
    [MaxLength(10)]
    [Column("idmentor")]
    public string IdMentor { get; set; } = string.Empty;
}
