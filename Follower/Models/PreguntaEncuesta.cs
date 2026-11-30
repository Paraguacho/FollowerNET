using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Follower.Models;

[Table("Preguntas_Encuesta")]
public sealed class PreguntaEncuesta
{
    [Key]
    public int IdPregunta { get; set; }

    [Required]
    public int IdEncuesta { get; set; }

    [ForeignKey(nameof(IdEncuesta))]
    public Encuesta Encuesta { get; set; } = null!;

    [Required, MaxLength(1000)]
    public string Texto { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Tipo { get; set; } = "Texto";

    public bool EsObligatoria { get; set; }
    public int Orden { get; set; }

    public ICollection<OpcionPreguntaEncuesta> Opciones { get; set; } = new List<OpcionPreguntaEncuesta>();
    public CondicionPregunta? Condicion { get; set; }
    public ICollection<RespuestaPregunta> Respuestas { get; set; } = new List<RespuestaPregunta>();
}
