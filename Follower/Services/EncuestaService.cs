using Follower.DTOs;
using Follower.Models;
using Follower.Repositories;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using System.Globalization;

namespace Follower.Services;

public sealed class EncuestaService(
    AuthenticationStateProvider authenticationStateProvider,
    IEncuestaRepository repository,
    IEgresadosBusquedaService egresadosBusquedaService,
    IEgresadoService egresadoService) : IEncuestaService
{
    private static readonly HashSet<string> TiposPregunta = new(StringComparer.Ordinal)
    {
        "Texto", "OpcionUnica", "OpcionMultiple", "Escala", "Numero", "Fecha", "SiNo"
    };

    public async Task<IReadOnlyList<Encuesta>> ObtenerEncuestasResponsableAsync(
        CancellationToken cancellationToken = default)
    {
        var idPrograma = await ObtenerProgramaResponsableAsync(cancellationToken);
        return await repository.ObtenerPorProgramaAsync(idPrograma, cancellationToken);
    }

    public async Task<Encuesta?> ObtenerEncuestaResponsableAsync(
        int idEncuesta,
        CancellationToken cancellationToken = default)
    {
        if (idEncuesta <= 0)
        {
            return null;
        }

        var idPrograma = await ObtenerProgramaResponsableAsync(cancellationToken);
        return await repository.ObtenerPorIdYProgramaAsync(idEncuesta, idPrograma, cancellationToken);
    }

    public async Task<PrevisualizacionEncuestaDto> ObtenerPrevisualizacionAsync(
        int idEncuesta,
        CancellationToken cancellationToken = default)
    {
        var encuesta = await ObtenerEncuestaResponsableAsync(idEncuesta, cancellationToken)
            ?? throw new KeyNotFoundException("No se encontró la encuesta en el programa autorizado.");

        var resultados = new List<PreguntaPrevisualizacionDto>();
        var egresadosElegibles = new HashSet<int>();
        foreach (var pregunta in encuesta.Preguntas.OrderBy(p => p.Orden))
        {
            var ids = await egresadosBusquedaService.ObtenerIdsCoincidentesAsync(
                CrearFiltros(pregunta.Condicion), cancellationToken);
            resultados.Add(new PreguntaPrevisualizacionDto
            {
                IdPregunta = pregunta.IdPregunta,
                Texto = pregunta.Texto,
                TotalEgresados = ids.Count
            });
            egresadosElegibles.UnionWith(ids);
        }

        return new PrevisualizacionEncuestaDto
        {
            TotalEgresados = egresadosElegibles.Count,
            Preguntas = resultados
        };
    }

    public async Task<EncuestaResultadosDto?> ObtenerResultadosResponsableAsync(
        int idEncuesta,
        CancellationToken cancellationToken = default)
    {
        if (idEncuesta <= 0)
        {
            return null;
        }

        var idPrograma = await ObtenerProgramaResponsableAsync(cancellationToken);
        var encuesta = await repository.ObtenerResultadosPorIdYProgramaAsync(idEncuesta, idPrograma, cancellationToken);
        if (encuesta is null)
        {
            return null;
        }

        var preguntas = encuesta.Preguntas.OrderBy(p => p.Orden).Select(p =>
        {
            var respuestas = encuesta.Respuestas
                .SelectMany(r => r.Respuestas)
                .Where(r => r.IdPregunta == p.IdPregunta)
                .ToList();
            var totalRespuestas = respuestas.Count(r => !string.IsNullOrWhiteSpace(r.ValorTexto) || r.OpcionesSeleccionadas.Count > 0);
            var valoresNumericos = respuestas
                .Select(r => r.ValorTexto)
                .Where(v => decimal.TryParse(v, NumberStyles.Number, CultureInfo.InvariantCulture, out _))
                .Select(v => decimal.Parse(v!, NumberStyles.Number, CultureInfo.InvariantCulture))
                .ToList();

            return new PreguntaResultadosDto
            {
                IdPregunta = p.IdPregunta,
                Texto = p.Texto,
                Tipo = p.Tipo,
                TotalRespuestas = totalRespuestas,
                PromedioNumerico = p.Tipo != "Numero" || valoresNumericos.Count == 0 ? null : valoresNumericos.Average(),
                Opciones = p.Opciones.OrderBy(o => o.Orden).Select(o => new OpcionResultadoDto
                {
                    Texto = o.Texto,
                    Total = respuestas.Count(r => r.OpcionesSeleccionadas.Any(ro => ro.IdOpcion == o.IdOpcion)),
                    Porcentaje = totalRespuestas == 0
                        ? 0
                        : decimal.Round(respuestas.Count(r => r.OpcionesSeleccionadas.Any(ro => ro.IdOpcion == o.IdOpcion)) * 100m / totalRespuestas, 1)
                }).ToList(),
                RespuestasAbiertas = respuestas
                    .Select(r => r.ValorTexto?.Trim())
                    .Where(v => !string.IsNullOrWhiteSpace(v))
                    .Select(v => v!)
                    .ToList()
            };
        }).ToList();

        return new EncuestaResultadosDto
        {
            IdEncuesta = encuesta.IdEncuesta,
            Titulo = encuesta.Titulo,
            Estado = encuesta.Estado,
            TotalRespuestas = encuesta.Respuestas.Count,
            Preguntas = preguntas
        };
    }

    public async Task<int> GuardarBorradorAsync(
        EncuestaEdicionDto datos,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(datos);
        ValidarDatos(datos, requierePreguntas: false);

        var (idUsuario, idPrograma) = await ObtenerResponsableAsync(cancellationToken);
        if (datos.IdEncuesta == 0)
        {
            var encuestaNueva = new Encuesta
            {
                IdPrograma = idPrograma,
                IdUsuarioCreador = idUsuario,
                Titulo = datos.Titulo.Trim(),
                Descripcion = Normalizar(datos.Descripcion),
                Preguntas = MapearPreguntas(datos.Preguntas)
            };

            await repository.AgregarAsync(encuestaNueva, cancellationToken);
            return encuestaNueva.IdEncuesta;
        }

        var encuesta = await repository.ObtenerPorIdYProgramaAsync(datos.IdEncuesta, idPrograma, cancellationToken)
            ?? throw new KeyNotFoundException("No se encontró la encuesta en el programa autorizado.");

        if (!string.Equals(encuesta.Estado, "Borrador", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Solo se pueden editar encuestas en borrador.");
        }

        encuesta.Titulo = datos.Titulo.Trim();
        encuesta.Descripcion = Normalizar(datos.Descripcion);
        encuesta.Preguntas.Clear();
        foreach (var pregunta in MapearPreguntas(datos.Preguntas))
        {
            encuesta.Preguntas.Add(pregunta);
        }

        await repository.GuardarCambiosAsync(cancellationToken);
        return encuesta.IdEncuesta;
    }

    public async Task PublicarAsync(int idEncuesta, CancellationToken cancellationToken = default)
    {
        var encuesta = await ObtenerEncuestaParaCambioAsync(idEncuesta, cancellationToken);
        if (!string.Equals(encuesta.Estado, "Borrador", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Solo se pueden publicar encuestas en borrador.");
        }

        ValidarPublicacion(encuesta);
        encuesta.Estado = "Publicada";
        encuesta.FechaPublicacion = DateTime.UtcNow;
        await repository.GuardarCambiosAsync(cancellationToken);
    }

    public async Task CerrarAsync(int idEncuesta, CancellationToken cancellationToken = default)
    {
        var encuesta = await ObtenerEncuestaParaCambioAsync(idEncuesta, cancellationToken);
        if (!string.Equals(encuesta.Estado, "Publicada", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Solo se pueden cerrar encuestas publicadas.");
        }

        encuesta.Estado = "Cerrada";
        encuesta.FechaCierre = DateTime.UtcNow;
        await repository.GuardarCambiosAsync(cancellationToken);
    }

    public async Task EliminarBorradorAsync(int idEncuesta, CancellationToken cancellationToken = default)
    {
        var encuesta = await ObtenerEncuestaParaCambioAsync(idEncuesta, cancellationToken);
        if (!string.Equals(encuesta.Estado, "Borrador", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Solo se pueden eliminar encuestas en borrador.");
        }

        await repository.EliminarAsync(encuesta, cancellationToken);
    }

    public async Task<IReadOnlyList<EncuestaPendienteDto>> ObtenerEncuestasEgresadoAsync(
        CancellationToken cancellationToken = default)
    {
        var egresado = await ObtenerEgresadoAutenticadoAsync();
        var encuestas = await repository.ObtenerPublicadasPorProgramaAsync(egresado.IdPrograma, DateTime.UtcNow, cancellationToken);
        var pendientes = new List<EncuestaPendienteDto>();

        foreach (var encuesta in encuestas)
        {
            if (await repository.YaRespondioAsync(encuesta.IdEncuesta, egresado.IdEgresado, cancellationToken))
            {
                continue;
            }

            var aplicables = await ObtenerPreguntasAplicablesAsync(encuesta.Preguntas, egresado.IdEgresado, cancellationToken);
            if (aplicables.Count > 0)
            {
                pendientes.Add(new EncuestaPendienteDto
                {
                    IdEncuesta = encuesta.IdEncuesta,
                    Titulo = encuesta.Titulo,
                    Descripcion = encuesta.Descripcion,
                    PreguntasAplicables = aplicables.Count
                });
            }
        }

        return pendientes;
    }

    public async Task<EncuestaParaResponderDto?> ObtenerEncuestaEgresadoAsync(
        int idEncuesta,
        CancellationToken cancellationToken = default)
    {
        var egresado = await ObtenerEgresadoAutenticadoAsync();
        var encuesta = await repository.ObtenerPublicadaPorIdYProgramaAsync(
            idEncuesta, egresado.IdPrograma, DateTime.UtcNow, cancellationToken);
        if (encuesta is null || await repository.YaRespondioAsync(idEncuesta, egresado.IdEgresado, cancellationToken))
        {
            return null;
        }

        var preguntas = await ObtenerPreguntasAplicablesAsync(encuesta.Preguntas, egresado.IdEgresado, cancellationToken);
        if (preguntas.Count == 0)
        {
            return null;
        }

        return new EncuestaParaResponderDto
        {
            IdEncuesta = encuesta.IdEncuesta,
            Titulo = encuesta.Titulo,
            Descripcion = encuesta.Descripcion,
            Preguntas = preguntas.Select(p => new PreguntaParaResponderDto
            {
                IdPregunta = p.IdPregunta,
                Texto = p.Texto,
                Tipo = p.Tipo,
                EsObligatoria = p.EsObligatoria,
                Opciones = p.Opciones.OrderBy(o => o.Orden).Select(o => new OpcionParaResponderDto
                {
                    IdOpcion = o.IdOpcion,
                    Texto = o.Texto
                }).ToList()
            }).ToList()
        };
    }

    public async Task EnviarRespuestaEgresadoAsync(
        EnviarRespuestaEncuestaDto respuesta,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(respuesta);
        var egresado = await ObtenerEgresadoAutenticadoAsync();
        var encuesta = await repository.ObtenerPublicadaPorIdYProgramaAsync(
            respuesta.IdEncuesta, egresado.IdPrograma, DateTime.UtcNow, cancellationToken)
            ?? throw new KeyNotFoundException("La encuesta no está disponible.");

        if (await repository.YaRespondioAsync(encuesta.IdEncuesta, egresado.IdEgresado, cancellationToken))
        {
            throw new InvalidOperationException("Ya respondiste esta encuesta.");
        }

        var preguntas = await ObtenerPreguntasAplicablesAsync(encuesta.Preguntas, egresado.IdEgresado, cancellationToken);
        if (preguntas.Count == 0)
        {
            throw new InvalidOperationException("No tienes preguntas aplicables en esta encuesta.");
        }

        if (respuesta.Respuestas.GroupBy(r => r.IdPregunta).Any(g => g.Count() > 1))
        {
            throw new ArgumentException("No se puede enviar más de una respuesta para la misma pregunta.", nameof(respuesta));
        }

        var preguntasPorId = preguntas.ToDictionary(p => p.IdPregunta);
        var respuestasPorId = respuesta.Respuestas.ToDictionary(r => r.IdPregunta);
        if (respuestasPorId.Keys.Any(id => !preguntasPorId.ContainsKey(id)))
        {
            throw new ArgumentException("La respuesta contiene preguntas que no están disponibles para tu perfil.", nameof(respuesta));
        }

        var respuestasPersistidas = new List<RespuestaPregunta>();
        foreach (var pregunta in preguntas)
        {
            respuestasPorId.TryGetValue(pregunta.IdPregunta, out var capturada);
            var valor = Normalizar(capturada?.Valor);
            var idsOpciones = capturada?.IdsOpciones ?? new List<int>();
            ValidarRespuesta(pregunta, valor, idsOpciones, capturada is not null);

            if (valor is null && idsOpciones.Count == 0)
            {
                continue;
            }

            respuestasPersistidas.Add(new RespuestaPregunta
            {
                IdPregunta = pregunta.IdPregunta,
                ValorTexto = valor,
                OpcionesSeleccionadas = idsOpciones.Distinct().Select(id => new RespuestaOpcionPregunta { IdOpcion = id }).ToList()
            });
        }

        await repository.AgregarRespuestaAsync(new RespuestaEncuesta
        {
            IdEncuesta = encuesta.IdEncuesta,
            IdEgresado = egresado.IdEgresado,
            FechaRespuesta = DateTime.UtcNow,
            Respuestas = respuestasPersistidas
        }, cancellationToken);
    }

    private async Task<Encuesta> ObtenerEncuestaParaCambioAsync(int idEncuesta, CancellationToken cancellationToken)
    {
        if (idEncuesta <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(idEncuesta));
        }

        var idPrograma = await ObtenerProgramaResponsableAsync(cancellationToken);
        return await repository.ObtenerPorIdYProgramaAsync(idEncuesta, idPrograma, cancellationToken)
            ?? throw new KeyNotFoundException("No se encontró la encuesta en el programa autorizado.");
    }

    private async Task<int> ObtenerProgramaResponsableAsync(CancellationToken cancellationToken)
    {
        var (_, idPrograma) = await ObtenerResponsableAsync(cancellationToken);
        return idPrograma;
    }

    private async Task<(int IdUsuario, int IdPrograma)> ObtenerResponsableAsync(CancellationToken cancellationToken)
    {
        var estado = await authenticationStateProvider.GetAuthenticationStateAsync();
        var usuario = estado.User;
        if (usuario.Identity?.IsAuthenticated != true || !usuario.IsInRole("ResponsablePrograma"))
        {
            throw new UnauthorizedAccessException("La administración de encuestas requiere un responsable de programa autenticado.");
        }

        if (!int.TryParse(usuario.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var idUsuario))
        {
            throw new UnauthorizedAccessException("No se pudo identificar al responsable de programa.");
        }

        var programas = await repository.ObtenerProgramasUsuarioAsync(idUsuario, cancellationToken);
        return programas.Count switch
        {
            1 => (idUsuario, programas[0]),
            0 => throw new UnauthorizedAccessException("No tienes un programa educativo autorizado."),
            _ => throw new InvalidOperationException("La administración de encuestas requiere que el responsable tenga un solo programa asignado.")
        };
    }

    private async Task<Egresado> ObtenerEgresadoAutenticadoAsync()
    {
        var estado = await authenticationStateProvider.GetAuthenticationStateAsync();
        var usuario = estado.User;
        if (usuario.Identity?.IsAuthenticated != true || !usuario.IsInRole("Egresado"))
        {
            throw new UnauthorizedAccessException("La sección de encuestas requiere un egresado autenticado.");
        }

        if (!int.TryParse(usuario.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var idUsuario))
        {
            throw new UnauthorizedAccessException("No se pudo identificar al egresado.");
        }

        var egresado = await egresadoService.ObtenerPorUsuarioIdAsync(idUsuario);
        if (egresado is null || egresado.EstadoSolicitud != "Aprobado")
        {
            throw new UnauthorizedAccessException("Tu perfil no está autorizado para responder encuestas.");
        }

        return egresado;
    }

    private async Task<List<PreguntaEncuesta>> ObtenerPreguntasAplicablesAsync(
        IEnumerable<PreguntaEncuesta> preguntas,
        int idEgresado,
        CancellationToken cancellationToken)
    {
        var aplicables = new List<PreguntaEncuesta>();
        foreach (var pregunta in preguntas.OrderBy(p => p.Orden))
        {
            if (pregunta.Condicion is null || await egresadosBusquedaService.CumpleFiltrosEgresadoAsync(
                idEgresado, CrearFiltros(pregunta.Condicion), cancellationToken))
            {
                aplicables.Add(pregunta);
            }
        }

        return aplicables;
    }

    private static void ValidarRespuesta(
        PreguntaEncuesta pregunta,
        string? valor,
        IReadOnlyCollection<int> idsOpciones,
        bool seEnvioRespuesta)
    {
        if (pregunta.EsObligatoria && !seEnvioRespuesta)
        {
            throw new ArgumentException($"La pregunta '{pregunta.Texto}' es obligatoria.");
        }

        if (pregunta.EsObligatoria && valor is null && idsOpciones.Count == 0)
        {
            throw new ArgumentException($"La pregunta '{pregunta.Texto}' es obligatoria.");
        }

        var opcionesValidas = pregunta.Opciones.Select(o => o.IdOpcion).ToHashSet();
        if (idsOpciones.Distinct().Count() != idsOpciones.Count || idsOpciones.Any(id => !opcionesValidas.Contains(id)))
        {
            throw new ArgumentException($"Las opciones seleccionadas para '{pregunta.Texto}' no son válidas.");
        }

        if (pregunta.Tipo is "OpcionUnica" or "Escala" or "SiNo" && idsOpciones.Count > 1)
        {
            throw new ArgumentException($"La pregunta '{pregunta.Texto}' solo permite una opción.");
        }

        if (pregunta.Tipo is "Texto" or "Numero" or "Fecha")
        {
            if (idsOpciones.Count > 0 || valor?.Length > 4000)
            {
                throw new ArgumentException($"La respuesta para '{pregunta.Texto}' no es válida.");
            }

            if (valor is not null && pregunta.Tipo == "Numero"
                && !decimal.TryParse(valor, NumberStyles.Number, CultureInfo.InvariantCulture, out _))
            {
                throw new ArgumentException($"La respuesta para '{pregunta.Texto}' debe ser numérica.");
            }

            if (valor is not null && pregunta.Tipo == "Fecha"
                && !DateTime.TryParse(valor, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                throw new ArgumentException($"La respuesta para '{pregunta.Texto}' debe ser una fecha válida.");
            }
        }
        else if (valor is not null)
        {
            throw new ArgumentException($"La pregunta '{pregunta.Texto}' requiere seleccionar opciones.");
        }
    }

    private static void ValidarDatos(EncuestaEdicionDto datos, bool requierePreguntas)
    {
        if (string.IsNullOrWhiteSpace(datos.Titulo) || datos.Titulo.Trim().Length > 200)
        {
            throw new ArgumentException("El título de la encuesta es obligatorio y no debe exceder 200 caracteres.", nameof(datos));
        }

        if (datos.Descripcion?.Length > 2000)
        {
            throw new ArgumentException("La descripción no debe exceder 2000 caracteres.", nameof(datos));
        }

        if (requierePreguntas && datos.Preguntas.Count == 0)
        {
            throw new ArgumentException("Agrega al menos una pregunta antes de publicar.", nameof(datos));
        }

        foreach (var pregunta in datos.Preguntas)
        {
            if (string.IsNullOrWhiteSpace(pregunta.Texto) || pregunta.Texto.Trim().Length > 1000)
            {
                throw new ArgumentException("Cada pregunta requiere texto y no debe exceder 1000 caracteres.", nameof(datos));
            }

            if (!TiposPregunta.Contains(pregunta.Tipo))
            {
                throw new ArgumentException($"El tipo de pregunta '{pregunta.Tipo}' no es válido.", nameof(datos));
            }

            if (pregunta.Opciones.Any(o => string.IsNullOrWhiteSpace(o.Texto) || o.Texto.Trim().Length > 300))
            {
                throw new ArgumentException("Las opciones deben contener texto de hasta 300 caracteres.", nameof(datos));
            }

            if (pregunta.Condicion is { AnioEgresoDesde: not null, AnioEgresoHasta: not null } condicion
                && condicion.AnioEgresoDesde > condicion.AnioEgresoHasta)
            {
                throw new ArgumentException("El año inicial de la condición no puede ser mayor que el año final.", nameof(datos));
            }
        }
    }

    private static void ValidarPublicacion(Encuesta encuesta)
    {
        if (encuesta.Preguntas.Count == 0)
        {
            throw new InvalidOperationException("Agrega al menos una pregunta antes de publicar.");
        }

        foreach (var pregunta in encuesta.Preguntas)
        {
            if (pregunta.Tipo is "OpcionUnica" or "OpcionMultiple" or "Escala" or "SiNo"
                && pregunta.Opciones.Count == 0)
            {
                throw new InvalidOperationException($"Agrega opciones a la pregunta '{pregunta.Texto}'.");
            }
        }
    }

    private static ICollection<PreguntaEncuesta> MapearPreguntas(IEnumerable<PreguntaEncuestaEdicionDto> preguntas)
    {
        var resultado = new List<PreguntaEncuesta>();
        var orden = 0;
        foreach (var dato in preguntas)
        {
            var pregunta = new PreguntaEncuesta
            {
                Texto = dato.Texto.Trim(),
                Tipo = dato.Tipo,
                EsObligatoria = dato.EsObligatoria,
                Orden = dato.Orden > 0 ? dato.Orden : orden++,
                Opciones = dato.Opciones
                    .Select((opcion, indice) => new OpcionPreguntaEncuesta
                    {
                        Texto = opcion.Texto.Trim(),
                        Orden = opcion.Orden > 0 ? opcion.Orden : indice
                    })
                    .ToList()
            };

            if (dato.TieneCondicion && dato.Condicion is not null && TieneFiltrosActivos(dato.Condicion))
            {
                pregunta.Condicion = new CondicionPregunta
                {
                    TerminoBusqueda = Normalizar(dato.Condicion.TerminoBusqueda),
                    AnioEgresoDesde = dato.Condicion.AnioEgresoDesde,
                    AnioEgresoHasta = dato.Condicion.AnioEgresoHasta,
                    SituacionLaboral = Normalizar(dato.Condicion.SituacionLaboral),
                    Sector = Normalizar(dato.Condicion.Sector),
                    NivelEstudioActual = Normalizar(dato.Condicion.NivelEstudioActual),
                    InstitucionActual = Normalizar(dato.Condicion.InstitucionActual),
                    Ciudad = Normalizar(dato.Condicion.Ciudad),
                    Estado = Normalizar(dato.Condicion.Estado),
                    Pais = Normalizar(dato.Condicion.Pais),
                    SoloDesactualizados = dato.Condicion.SoloDesactualizados
                };
            }

            resultado.Add(pregunta);
        }

        return resultado;
    }

    private static bool TieneFiltrosActivos(CondicionPreguntaEdicionDto condicion) =>
        !string.IsNullOrWhiteSpace(condicion.TerminoBusqueda)
        || condicion.AnioEgresoDesde.HasValue
        || condicion.AnioEgresoHasta.HasValue
        || !string.IsNullOrWhiteSpace(condicion.SituacionLaboral)
        || !string.IsNullOrWhiteSpace(condicion.Sector)
        || !string.IsNullOrWhiteSpace(condicion.NivelEstudioActual)
        || !string.IsNullOrWhiteSpace(condicion.InstitucionActual)
        || !string.IsNullOrWhiteSpace(condicion.Ciudad)
        || !string.IsNullOrWhiteSpace(condicion.Estado)
        || !string.IsNullOrWhiteSpace(condicion.Pais)
        || condicion.SoloDesactualizados;

    private static string? Normalizar(string? valor) => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();

    private static EgresadosBusquedaFiltrosDto CrearFiltros(CondicionPregunta? condicion) => new()
    {
        TerminoBusqueda = condicion?.TerminoBusqueda,
        AnioEgresoDesde = condicion?.AnioEgresoDesde,
        AnioEgresoHasta = condicion?.AnioEgresoHasta,
        SituacionLaboral = condicion?.SituacionLaboral,
        Sector = condicion?.Sector,
        NivelEstudioActual = condicion?.NivelEstudioActual,
        InstitucionActual = condicion?.InstitucionActual,
        Ciudad = condicion?.Ciudad,
        Estado = condicion?.Estado,
        Pais = condicion?.Pais,
        SoloDesactualizados = condicion?.SoloDesactualizados ?? false
    };
}
