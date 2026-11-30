using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Follower.Models;

[Table("Avisos_Privacidad_Versiones")]
public sealed class AvisoPrivacidadVersion
{
    [Key]
    public int IdAvisoPrivacidadVersion { get; set; }

    [Required, MaxLength(50)]
    public string Version { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string RutaDocumento { get; set; } = string.Empty;

    public DateTime FechaVigencia { get; set; }
    public bool EsVigente { get; set; }

    public ICollection<Egresado> EgresadosAceptantes { get; set; } = new List<Egresado>();
}
