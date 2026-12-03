namespace Follower.DTOs;

public sealed class EncuestaPendienteDto
{
    public int IdEncuesta { get; init; }
    public string Titulo { get; init; } = string.Empty;
    public string? Descripcion { get; init; }
    public int PreguntasAplicables { get; init; }
}

public sealed class EncuestaParaResponderDto
{
    public int IdEncuesta { get; init; }
    public string Titulo { get; init; } = string.Empty;
    public string? Descripcion { get; init; }
    public IReadOnlyList<PreguntaParaResponderDto> Preguntas { get; init; } = Array.Empty<PreguntaParaResponderDto>();
}

public sealed class PreguntaParaResponderDto
{
    public int IdPregunta { get; init; }
    public string Texto { get; init; } = string.Empty;
    public string Tipo { get; init; } = string.Empty;
    public bool EsObligatoria { get; init; }
    public IReadOnlyList<OpcionParaResponderDto> Opciones { get; init; } = Array.Empty<OpcionParaResponderDto>();
}

public sealed class OpcionParaResponderDto
{
    public int IdOpcion { get; init; }
    public string Texto { get; init; } = string.Empty;
}

public sealed class EnviarRespuestaEncuestaDto
{
    public int IdEncuesta { get; set; }
    public List<RespuestaPreguntaCapturadaDto> Respuestas { get; set; } = new();
}

public sealed class RespuestaPreguntaCapturadaDto
{
    public int IdPregunta { get; set; }
    public string? Valor { get; set; }
    public List<int> IdsOpciones { get; set; } = new();
}
