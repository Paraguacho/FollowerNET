using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Follower.Models
{
    [Table("Egresados")]
    public class Egresado
    {
        [Key]
        public int IdEgresado { get; set; }
        [Required]
        public int IdUsuario { get; set; }

        [ForeignKey(nameof(IdUsuario))]
        public Usuario Usuario { get; set; } = null!;

        [Required]
        public int IdPrograma { get; set; }

        [ForeignKey(nameof(IdPrograma))]
        public ProgramaEducativo ProgramaEducativo { get; set; } = null!;

        [Required]
        [MaxLength(20)]
        public string EstadoSolicitud { get; set; } = "Pendiente";  // Pendiente, Aprobado, Denegado

        [Required]
        [MaxLength(20)]
        public string PrivacidadPerfil { get; set; } = "Privado";

        [Required]
        [MaxLength(100)]
        public string Nombres { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string ApellidoPaterno { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string ApellidoMaterno { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Telefono { get; set; } 
        
        public DateTime? FechaNacimiento { get; set; }

        
        public int? FechaEgreso { get; set; }
        
        [MaxLength(100)]
        public string? Ciudad { get; set; }

        [MaxLength(100)]
        public string? Estado { get; set; }

        [MaxLength(100)]
        public string? Pais { get; set; }

        [MaxLength(255)]
        public string? FotoPerfilUrl { get; set; }

        public bool AutorizaDirectorio { get; set; } = false;

        public DateTime? FechaSolicitud { get; set; } = DateTime.UtcNow;

        public DateTime FechaAceptacionPrivacidad { get; set; }
        public DateTime? FechaResolucion { get; set; }

        public int? IdUsuarioResolvio { get; set; }

        public int? IdAvisoPrivacidadVersion { get; set; }

        public AvisoPrivacidadVersion? AvisoPrivacidadAceptado { get; set; }

        [ForeignKey(nameof(IdUsuarioResolvio))]
        public Usuario? UsuarioResolvio { get; set; }

        public string? MotivoRechazo { get; set; }
        public DateTime FechaUltimaActualizacion { get; set; } = DateTime.UtcNow;
       public PerfilAcademico PerfilAcademico { get; set; }

        public ICollection<ValorCampoEgresado> ValoresCamposPersonalizados { get; set; } = new List<ValorCampoEgresado>();

        public SituacionLaboral SituacionLaboral { get; set; }
        public ICollection<ExperienciaLaboral> ExperienciasLaborales { get; set; }
        public ICollection<FormacionAcademica> FormacionesAcademicas { get; set; }
        
        public ResumenProductividad ResumenProductividad { get; set; }
        public ICollection<ProductividadCientifica> ProductividadesCientificas { get; set; }
        public ICollection<ProyectoInvestigacion> ProyectosInvestigacion { get; set; }
        public ICollection<ReconocimientoAcademico> ReconocimientosAcademicos { get; set; }
        public ICollection<ContribucionSocial> ContribucionesSociales { get; set; }
        public ICollection<RespuestaEncuesta> RespuestasEncuestas { get; set; } = new List<RespuestaEncuesta>();
        public ICollection<CompetenciaEgresado> Competencias { get; set; } = new List<CompetenciaEgresado>();
        public ICollection<EvidenciaPerfil> EvidenciasPerfil { get; set; } = new List<EvidenciaPerfil>();
        public Egresado()
        {
            PerfilAcademico = new PerfilAcademico();
            SituacionLaboral = new SituacionLaboral();
            ExperienciasLaborales = new List<ExperienciaLaboral>();
            FormacionesAcademicas = new List<FormacionAcademica>();

            //Productividad
            ResumenProductividad = new ResumenProductividad();
            ProductividadesCientificas = new List<ProductividadCientifica>();
            ProyectosInvestigacion = new List<ProyectoInvestigacion>();
            ReconocimientosAcademicos = new List<ReconocimientoAcademico>();
            ContribucionesSociales = new List<ContribucionSocial>(); 
            
        }















    }
}