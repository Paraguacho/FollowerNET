using Follower.Models;

namespace Follower.Repositories;

public interface IEncuestaRepository
{
    Task<IReadOnlyList<int>> ObtenerProgramasUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Encuesta>> ObtenerPorProgramaAsync(int idPrograma, CancellationToken cancellationToken = default);
    Task<Encuesta?> ObtenerPorIdYProgramaAsync(int idEncuesta, int idPrograma, CancellationToken cancellationToken = default);
    Task<Encuesta?> ObtenerResultadosPorIdYProgramaAsync(int idEncuesta, int idPrograma, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Encuesta>> ObtenerPublicadasPorProgramaAsync(int idPrograma, DateTime fechaActual, CancellationToken cancellationToken = default);
    Task<Encuesta?> ObtenerPublicadaPorIdYProgramaAsync(int idEncuesta, int idPrograma, DateTime fechaActual, CancellationToken cancellationToken = default);
    Task<bool> YaRespondioAsync(int idEncuesta, int idEgresado, CancellationToken cancellationToken = default);
    Task AgregarAsync(Encuesta encuesta, CancellationToken cancellationToken = default);
    Task AgregarRespuestaAsync(RespuestaEncuesta respuesta, CancellationToken cancellationToken = default);
    Task GuardarCambiosAsync(CancellationToken cancellationToken = default);
    Task EliminarAsync(Encuesta encuesta, CancellationToken cancellationToken = default);
}
