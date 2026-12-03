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
    [MaxLength(50)]
    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    [Column("apellido_paterno")]
    public string ApellidoPaterno { get; set; } = string.Empty;

    [MaxLength(50)]
    [Column("apellido_materno")]
    public string? ApellidoMaterno { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("correo")]
    public string Correo { get; set; } = string.Empty;

    [MaxLength(20)]
    [Column("telefono")]
    public string? Telefono { get; set; }

    [Column("activo")]
    public bool Activo { get; set; } = true;

    [Column("idcoordinacion")]
    public int IdCoordinacion { get; set; }
}
