using Follower.DTOs;

namespace Follower.Services;

public interface IEncuestaPdfService
{
    byte[] Generar(EncuestaResultadosDto resultados);
}
