using Follower.DTOs;
using Follower.Models;

namespace Follower.Services;

public interface IEncuestaService
{
    Task<IReadOnlyList<Encuesta>> ObtenerEncuestasResponsableAsync(CancellationToken cancellationToken = default);
    Task<Encuesta?> ObtenerEncuestaResponsableAsync(int idEncuesta, CancellationToken cancellationToken = default);
    Task<PrevisualizacionEncuestaDto> ObtenerPrevisualizacionAsync(int idEncuesta, CancellationToken cancellationToken = default);
    Task<EncuestaResultadosDto?> ObtenerResultadosResponsableAsync(int idEncuesta, CancellationToken cancellationToken = default);
    Task<int> GuardarBorradorAsync(EncuestaEdicionDto datos, CancellationToken cancellationToken = default);
    Task PublicarAsync(int idEncuesta, CancellationToken cancellationToken = default);
    Task CerrarAsync(int idEncuesta, CancellationToken cancellationToken = default);
    Task EliminarBorradorAsync(int idEncuesta, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EncuestaPendienteDto>> ObtenerEncuestasEgresadoAsync(CancellationToken cancellationToken = default);
    Task<EncuestaParaResponderDto?> ObtenerEncuestaEgresadoAsync(int idEncuesta, CancellationToken cancellationToken = default);
    Task EnviarRespuestaEgresadoAsync(EnviarRespuestaEncuestaDto respuesta, CancellationToken cancellationToken = default);
}
