using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Mentorias.API.Data;

[Table("Carrera_Mentor")]
[PrimaryKey(nameof(CarreraIdCarrera), nameof(MentorIdMentor))]
public class CarreraMentor
{
    [Column("Carreraidcarrera")]
    public int CarreraIdCarrera { get; set; }

    [MaxLength(10)]
    [Column("Mentoridmentor")]
    public string MentorIdMentor { get; set; } = string.Empty;
}