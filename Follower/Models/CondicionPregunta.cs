using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Follower.Models;

[Table("Condiciones_Pregunta")]
public sealed class CondicionPregunta
{
    [Key]
    public int IdCondicion { get; set; }

    [Required]
    public int IdPregunta { get; set; }

    [ForeignKey(nameof(IdPregunta))]
    public PreguntaEncuesta Pregunta { get; set; } = null!;

    [MaxLength(150)]
    public string? TerminoBusqueda { get; set; }

    public int? AnioEgresoDesde { get; set; }
    public int? AnioEgresoHasta { get; set; }

    [MaxLength(150)]
    public string? SituacionLaboral { get; set; }

    [MaxLength(100)]
    public string? Sector { get; set; }

    [MaxLength(150)]
    public string? NivelEstudioActual { get; set; }

    [MaxLength(200)]
    public string? InstitucionActual { get; set; }

    [MaxLength(100)]
    public string? Ciudad { get; set; }

    [MaxLength(100)]
    public string? Estado { get; set; }

    [MaxLength(100)]
    public string? Pais { get; set; }

    public bool SoloDesactualizados { get; set; }
}
