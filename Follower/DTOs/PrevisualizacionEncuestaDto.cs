namespace Follower.DTOs;

public sealed class PrevisualizacionEncuestaDto
{
    public int TotalEgresados { get; init; }
    public IReadOnlyList<PreguntaPrevisualizacionDto> Preguntas { get; init; } = Array.Empty<PreguntaPrevisualizacionDto>();
}

public sealed class PreguntaPrevisualizacionDto
{
    public int IdPregunta { get; init; }
    public string Texto { get; init; } = string.Empty;
    public int TotalEgresados { get; init; }
}
