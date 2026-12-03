using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mentorias.API.Data;

[Table("Coordinacion")]
public class Coordinacion
{
    [Key]
    [MaxLength(10)]
    [Column("idcoordinador")]
    public string IdCoordinador { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    [Column("apellido_paterno")]
    public string ApellidoPaterno { get; set; } = string.Empty;

    [MaxLength(20)]
    [Column("apellido_materno")]
    public string? ApellidoMaterno { get; set; }

    [Required]
    [MaxLength(20)]
    [Column("correo_institucional")]
    public string CorreoInstitucional { get; set; } = string.Empty;

    [Required]
    [Column("estado")]
    public bool Estado { get; set; }
}