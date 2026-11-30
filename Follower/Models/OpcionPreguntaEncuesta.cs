using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Follower.Models;

[Table("Opciones_Pregunta_Encuesta")]
public sealed class OpcionPreguntaEncuesta
{
    [Key]
    public int IdOpcion { get; set; }

    [Required]
    public int IdPregunta { get; set; }

    [ForeignKey(nameof(IdPregunta))]
    public PreguntaEncuesta Pregunta { get; set; } = null!;

    [Required, MaxLength(300)]
    public string Texto { get; set; } = string.Empty;

    public int Orden { get; set; }
}
