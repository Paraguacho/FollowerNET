namespace Follower.DTOs;

public sealed class EncuestaResultadosDto
{
    public int IdEncuesta { get; init; }
    public string Titulo { get; init; } = string.Empty;
    public string Estado { get; init; } = string.Empty;
    public int TotalRespuestas { get; init; }
    public IReadOnlyList<PreguntaResultadosDto> Preguntas { get; init; } = Array.Empty<PreguntaResultadosDto>();
}

public sealed class PreguntaResultadosDto
{
    public int IdPregunta { get; init; }
    public string Texto { get; init; } = string.Empty;
    public string Tipo { get; init; } = string.Empty;
    public int TotalRespuestas { get; init; }
    public decimal? PromedioNumerico { get; init; }
    public IReadOnlyList<OpcionResultadoDto> Opciones { get; init; } = Array.Empty<OpcionResultadoDto>();
    public IReadOnlyList<string> RespuestasAbiertas { get; init; } = Array.Empty<string>();
}

public sealed class OpcionResultadoDto
{
    public string Texto { get; init; } = string.Empty;
    public int Total { get; init; }
    public decimal Porcentaje { get; init; }
}
