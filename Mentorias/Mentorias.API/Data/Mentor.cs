using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mentorias.API.Data;

[Table("Mentor")]
public class Mentor
{
    [Key]
    [MaxLength(10)]
    [Column("idmentor")]
    public string IdMentor { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    [Column("apellido_paterno")]
    public string ApellidoPaterno { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    [Column("apellido_materno")]
    public string ApellidoMaterno { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    [Column("correo_institucional")]
    public string CorreoInstitucional { get; set; } = string.Empty;

    [Required]
    [MaxLength(15)]
    [Column("telefono")]
    public string Telefono { get; set; } = string.Empty;

    [Column("estado")]
    public bool Estado { get; set; } = true;
}
