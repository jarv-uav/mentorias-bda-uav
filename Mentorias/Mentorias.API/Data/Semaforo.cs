using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mentorias.API.Data;

[Table("Semaforo")]
public class Semaforo
{
    [Key]
    [Column("idsemaforo")]
    public int IdSemaforo { get; set; }

    [Required]
    [MaxLength(10)]
    [Column("semaforo")]
    public string NombreSemaforo { get; set; } = string.Empty;

    [MaxLength(50)]
    [Column("descripcion")]
    public string? Descripcion { get; set; }

    [MaxLength(6)]
    [Column("color")]
    public string? Color { get; set; }
}
