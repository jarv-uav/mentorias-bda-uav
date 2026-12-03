using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mentorias.API.Data;

[Table("Carrera")]
public class Carrera
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("idcarrera")]
    public int IdCarrera { get; set; }

    [Required]
    [MaxLength(80)]
    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [Column("estado")]
    public bool Estado { get; set; }

    [Required]
    [Column("idescuela")]
    public int IdEscuela { get; set; }
}