using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Follower.Models;

[Table("Competencias_Egresados")]
public sealed class CompetenciaEgresado
{
    [Key]
    public int IdCompetencia { get; set; }

    [Required]
    public int IdEgresado { get; set; }

    [ForeignKey(nameof(IdEgresado))]
    public Egresado Egresado { get; set; } = null!;

    [Required, MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Descripcion { get; set; }

    [MaxLength(50)]
    public string? Nivel { get; set; }
}
