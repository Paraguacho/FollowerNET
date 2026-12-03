using System.ComponentModel.DataAnnotations.Schema;

namespace Follower.Models;

[Table("Respuestas_Opciones_Pregunta")]
public sealed class RespuestaOpcionPregunta
{
    public int IdRespuestaPregunta { get; set; }
    public RespuestaPregunta RespuestaPregunta { get; set; } = null!;

    public int IdOpcion { get; set; }
    public OpcionPreguntaEncuesta Opcion { get; set; } = null!;
}
