using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Follower.Models;

[Table("Encuestas")]
public sealed class Encuesta
{
    [Key]
    public int IdEncuesta { get; set; }

    [Required]
    public int IdPrograma { get; set; }

    [ForeignKey(nameof(IdPrograma))]
    public ProgramaEducativo ProgramaEducativo { get; set; } = null!;

    [Required]
    public int IdUsuarioCreador { get; set; }

    [ForeignKey(nameof(IdUsuarioCreador))]
    public Usuario UsuarioCreador { get; set; } = null!;

    [Required, MaxLength(200)]
    public string Titulo { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Descripcion { get; set; }

    [Required, MaxLength(20)]
    public string Estado { get; set; } = "Borrador";

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaPublicacion { get; set; }
    public DateTime? FechaCierre { get; set; }

    public ICollection<PreguntaEncuesta> Preguntas { get; set; } = new List<PreguntaEncuesta>();
    public ICollection<RespuestaEncuesta> Respuestas { get; set; } = new List<RespuestaEncuesta>();
}
