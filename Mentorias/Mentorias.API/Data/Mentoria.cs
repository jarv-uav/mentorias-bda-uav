using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mentorias.API.Data;

[Table("Mentoria")]
public class Mentoria
{
    [Key]
    [Column("idmentoria")]
    public int IdMentoria { get; set; }

    [Column("fecha_propuesta")]
    public DateOnly FechaPropuesta { get; set; }

    [Column("hora_propuesta")]
    public TimeOnly HoraPropuesta { get; set; }

    [Required]
    [Column("motivo")]
    public string Motivo { get; set; } = string.Empty;

    [Column("presencial")]
    public bool Presencial { get; set; } = true;

    [MaxLength(500)]
    [Column("observaciones")]
    public string? Observaciones { get; set; }

    [Column("idestado")]
    public int IdEstado { get; set; }

    [Column("idsemaforo")]
    public int IdSemaforo { get; set; }

    [Required]
    [MaxLength(10)]
    [Column("idalumno")]
    public string IdAlumno { get; set; } = string.Empty;

    [Required]
    [MaxLength(10)]
    [Column("idmentor")]
    public string IdMentor { get; set; } = string.Empty;
}
