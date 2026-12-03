using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Follower.Models;

[Table("Respuestas_Pregunta")]
public sealed class RespuestaPregunta
{
    [Key]
    public int IdRespuestaPregunta { get; set; }

    [Required]
    public int IdRespuestaEncuesta { get; set; }

    [ForeignKey(nameof(IdRespuestaEncuesta))]
    public RespuestaEncuesta RespuestaEncuesta { get; set; } = null!;

    [Required]
    public int IdPregunta { get; set; }

    [ForeignKey(nameof(IdPregunta))]
    public PreguntaEncuesta Pregunta { get; set; } = null!;

    [MaxLength(4000)]
    public string? ValorTexto { get; set; }

    public ICollection<RespuestaOpcionPregunta> OpcionesSeleccionadas { get; set; } = new List<RespuestaOpcionPregunta>();
}
