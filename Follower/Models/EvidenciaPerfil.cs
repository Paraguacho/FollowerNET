using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Follower.Models;

[Table("Evidencias_Perfil")]
public sealed class EvidenciaPerfil
{
    [Key]
    public int IdEvidencia { get; set; }

    [Required]
    public int IdEgresado { get; set; }

    [ForeignKey(nameof(IdEgresado))]
    public Egresado Egresado { get; set; } = null!;

    [Required, MaxLength(50)]
    public string Seccion { get; set; } = string.Empty;

    public int? IdRegistroRelacionado { get; set; }

    [Required, MaxLength(255)]
    public string NombreArchivo { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string RutaArchivo { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string TipoContenido { get; set; } = "application/pdf";

    public long TamanoBytes { get; set; }
    public DateTime FechaCarga { get; set; } = DateTime.UtcNow;
}
