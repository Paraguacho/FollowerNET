using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Follower.Models;

[Table("Respuestas_Encuesta")]
public sealed class RespuestaEncuesta
{
    [Key]
    public int IdRespuestaEncuesta { get; set; }

    [Required]
    public int IdEncuesta { get; set; }

    [ForeignKey(nameof(IdEncuesta))]
    public Encuesta Encuesta { get; set; } = null!;

    [Required]
    public int IdEgresado { get; set; }

    [ForeignKey(nameof(IdEgresado))]
    public Egresado Egresado { get; set; } = null!;

    public DateTime FechaRespuesta { get; set; } = DateTime.UtcNow;

    public ICollection<RespuestaPregunta> Respuestas { get; set; } = new List<RespuestaPregunta>();
}
