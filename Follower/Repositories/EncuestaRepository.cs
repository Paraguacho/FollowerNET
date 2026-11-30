using Follower.Data;
using Follower.Models;
using Microsoft.EntityFrameworkCore;

namespace Follower.Repositories;

public sealed class EncuestaRepository(ApplicationDbContext context) : IEncuestaRepository
{
    public async Task<IReadOnlyList<int>> ObtenerProgramasUsuarioAsync(
        int idUsuario,
        CancellationToken cancellationToken = default)
    {
        return await context.ProgramasResponsables
            .Where(pr => pr.IdUsuario == idUsuario)
            .Select(pr => pr.IdPrograma)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Encuesta>> ObtenerPorProgramaAsync(
        int idPrograma,
        CancellationToken cancellationToken = default)
    {
        return await context.Encuestas
            .AsNoTracking()
            .Where(e => e.IdPrograma == idPrograma)
            .OrderByDescending(e => e.FechaCreacion)
            .ToListAsync(cancellationToken);
    }

    public Task<Encuesta?> ObtenerPorIdYProgramaAsync(
        int idEncuesta,
        int idPrograma,
        CancellationToken cancellationToken = default)
    {
        return context.Encuestas
            .AsSplitQuery()
            .Include(e => e.Preguntas)
                .ThenInclude(p => p.Opciones)
            .Include(e => e.Preguntas)
                .ThenInclude(p => p.Condicion)
            .FirstOrDefaultAsync(e => e.IdEncuesta == idEncuesta && e.IdPrograma == idPrograma, cancellationToken);
    }

    public Task<Encuesta?> ObtenerResultadosPorIdYProgramaAsync(
        int idEncuesta,
        int idPrograma,
        CancellationToken cancellationToken = default)
    {
        return context.Encuestas
            .AsNoTracking()
            .AsSplitQuery()
            .Include(e => e.Preguntas)
                .ThenInclude(p => p.Opciones)
            .Include(e => e.Respuestas)
                .ThenInclude(r => r.Respuestas)
                    .ThenInclude(r => r.OpcionesSeleccionadas)
                        .ThenInclude(o => o.Opcion)
            .FirstOrDefaultAsync(e => e.IdEncuesta == idEncuesta && e.IdPrograma == idPrograma, cancellationToken);
    }

    public async Task<IReadOnlyList<Encuesta>> ObtenerPublicadasPorProgramaAsync(
        int idPrograma,
        DateTime fechaActual,
        CancellationToken cancellationToken = default)
    {
        return await context.Encuestas
            .AsNoTracking()
            .AsSplitQuery()
            .Include(e => e.Preguntas)
                .ThenInclude(p => p.Condicion)
            .Where(e => e.IdPrograma == idPrograma
                && e.Estado == "Publicada"
                && (e.FechaCierre == null || e.FechaCierre > fechaActual))
            .OrderBy(e => e.FechaPublicacion)
            .ToListAsync(cancellationToken);
    }

    public Task<Encuesta?> ObtenerPublicadaPorIdYProgramaAsync(
        int idEncuesta,
        int idPrograma,
        DateTime fechaActual,
        CancellationToken cancellationToken = default)
    {
        return context.Encuestas
            .AsNoTracking()
            .AsSplitQuery()
            .Include(e => e.Preguntas)
                .ThenInclude(p => p.Opciones)
            .Include(e => e.Preguntas)
                .ThenInclude(p => p.Condicion)
            .FirstOrDefaultAsync(e => e.IdEncuesta == idEncuesta
                && e.IdPrograma == idPrograma
                && e.Estado == "Publicada"
                && (e.FechaCierre == null || e.FechaCierre > fechaActual), cancellationToken);
    }

    public Task<bool> YaRespondioAsync(
        int idEncuesta,
        int idEgresado,
        CancellationToken cancellationToken = default)
    {
        return context.RespuestasEncuesta
            .AnyAsync(r => r.IdEncuesta == idEncuesta && r.IdEgresado == idEgresado, cancellationToken);
    }

    public async Task AgregarAsync(Encuesta encuesta, CancellationToken cancellationToken = default)
    {
        await context.Encuestas.AddAsync(encuesta, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task AgregarRespuestaAsync(RespuestaEncuesta respuesta, CancellationToken cancellationToken = default)
    {
        await context.RespuestasEncuesta.AddAsync(respuesta, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task GuardarCambiosAsync(CancellationToken cancellationToken = default)
    {
        return context.SaveChangesAsync(cancellationToken);
    }

    public async Task EliminarAsync(Encuesta encuesta, CancellationToken cancellationToken = default)
    {
        context.Encuestas.Remove(encuesta);
        await context.SaveChangesAsync(cancellationToken);
    }
}
