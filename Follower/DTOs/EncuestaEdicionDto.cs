using System.ComponentModel.DataAnnotations;

namespace Follower.DTOs;

public sealed class EncuestaEdicionDto
{
    public int IdEncuesta { get; set; }

    [Required, MaxLength(200)]
    public string Titulo { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Descripcion { get; set; }

    public List<PreguntaEncuestaEdicionDto> Preguntas { get; set; } = new();
}

public sealed class PreguntaEncuestaEdicionDto
{
    public int IdPregunta { get; set; }

    [Required, MaxLength(1000)]
    public string Texto { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Tipo { get; set; } = "Texto";

    public bool EsObligatoria { get; set; }
    public bool TieneCondicion { get; set; }
    public int Orden { get; set; }
    public List<OpcionPreguntaEdicionDto> Opciones { get; set; } = new();
    public CondicionPreguntaEdicionDto Condicion { get; set; } = new();
}

public sealed class OpcionPreguntaEdicionDto
{
    public int IdOpcion { get; set; }

    [Required, MaxLength(300)]
    public string Texto { get; set; } = string.Empty;

    public int Orden { get; set; }
}

public sealed class CondicionPreguntaEdicionDto
{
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
