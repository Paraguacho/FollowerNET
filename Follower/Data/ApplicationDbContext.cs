using Follower.Models;
using Microsoft.EntityFrameworkCore;

namespace Follower.Data
{
    public class ApplicationDbContext : DbContext
    {
       public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; } 
        public DbSet<ProgramaEducativo> ProgramasEducativos { get; set; }
        public DbSet<ProgramaResponsable> ProgramasResponsables { get; set;  }
        public DbSet<Egresado> Egresados { get; set; }
        public DbSet<SeccionPersonalizada> SeccionesPersonalizadas { get; set; }
        public DbSet<CampoPersonalizado> CamposPersonalizados { get; set; }
        public DbSet<OpcionCatalogoCampo> OpcionesCatalogoCampos { get; set; }
        public DbSet<ValorCampoEgresado> ValoresCamposEgresados { get; set; }
        public DbSet<Encuesta> Encuestas { get; set; }
        public DbSet<PreguntaEncuesta> PreguntasEncuesta { get; set; }
        public DbSet<OpcionPreguntaEncuesta> OpcionesPreguntasEncuesta { get; set; }
        public DbSet<CondicionPregunta> CondicionesPreguntas { get; set; }
        public DbSet<RespuestaEncuesta> RespuestasEncuesta { get; set; }
        public DbSet<RespuestaPregunta> RespuestasPreguntas { get; set; }
        public DbSet<RespuestaOpcionPregunta> RespuestasOpcionesPreguntas { get; set; }
        public DbSet<CompetenciaEgresado> CompetenciasEgresados { get; set; }
        public DbSet<EvidenciaPerfil> EvidenciasPerfil { get; set; }
        public DbSet<AvisoPrivacidadVersion> AvisosPrivacidadVersiones { get; set; }
        public DbSet<PerfilAcademico> PerfilesAcademicos { get; set; }

        public DbSet<SituacionLaboral>SituacionesLaborales { get; set; }
        public DbSet<ExperienciaLaboral> ExperienciasLaborales { get; set; }
        public DbSet<FormacionAcademica> FormacionesAcademicas { get; set; }
        
        public DbSet<ResumenProductividad> ResumenesProductividad { get; set; }
        public DbSet<ProductividadCientifica> ProductividadesCientificas { get; set; }
        public DbSet <CoautorProducto> CoautoresProductos { get; set; }
        public DbSet<ProyectoInvestigacion> ProyectosInvestigacion { get; set;  }
        public DbSet<ReconocimientoAcademico> ReconocimientosAcademicos { get; set; }
        public DbSet<ContribucionSocial> ContribucionesSociales { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Correo unico 
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Correo)
                .IsUnique();

            modelBuilder.Entity<Usuario>()
                .Property(u => u.Activo)
                .HasDefaultValue(true);

            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Egresado)
                .WithOne(e => e.Usuario)
                .HasForeignKey<Egresado>(e => e.IdUsuario)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Egresado>()
                .HasOne(e => e.UsuarioResolvio)
                .WithMany()
                .HasForeignKey(e => e.IdUsuarioResolvio)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProgramaResponsable>()
                .HasIndex(pr => new { pr.IdPrograma, pr.IdUsuario })
                .IsUnique();

            modelBuilder.Entity<ProgramaResponsable>()
                .HasOne(pr => pr.ProgramaEducativo)
                .WithMany(p => p.Responsables)
                .HasForeignKey(pr => pr.IdPrograma)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProgramaResponsable>()
                .HasOne(pr => pr.Usuario)
                .WithMany(u => u.ProgramasAsignados)
                .HasForeignKey(pr => pr.IdUsuario)
                .OnDelete(DeleteBehavior.Cascade);

            // Epica 8 

            modelBuilder.Entity<SeccionPersonalizada>()
                .HasOne(s => s.ProgramaEducativo)
                .WithMany(p => p.SeccionPersonalizadas)
                .HasForeignKey(s => s.IdPrograma)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CampoPersonalizado>()
                .HasOne(c => c.SeccionPersonalizada)
                .WithMany(s => s.Campos)
                .HasForeignKey(c => c.IdSeccion)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CampoPersonalizado>()
                .Property(c => c.TipoDato)
                .HasConversion<string>()
                .HasMaxLength(50);

            modelBuilder.Entity<OpcionCatalogoCampo>()
                .HasOne(o => o.CampoPersonalizado)
                .WithMany(c => c.Opciones)
                .HasForeignKey(o => o.IdCampo)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ValorCampoEgresado>()
                .HasOne(v => v.Egresado)
                .WithMany(e => e.ValoresCamposPersonalizados)
                .HasForeignKey(v => v.IdEgresado)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ValorCampoEgresado>()
                .HasOne(v => v.CampoPersonalizado)
                .WithMany(c => c.ValoresEgresados)
                .HasForeignKey(v => v.IdCampo)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Encuesta>()
                .HasOne(e => e.ProgramaEducativo)
                .WithMany(p => p.Encuestas)
                .HasForeignKey(e => e.IdPrograma)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Encuesta>()
                .HasOne(e => e.UsuarioCreador)
                .WithMany(u => u.EncuestasCreadas)
                .HasForeignKey(e => e.IdUsuarioCreador)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PreguntaEncuesta>()
                .HasOne(p => p.Encuesta)
                .WithMany(e => e.Preguntas)
                .HasForeignKey(p => p.IdEncuesta)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OpcionPreguntaEncuesta>()
                .HasOne(o => o.Pregunta)
                .WithMany(p => p.Opciones)
                .HasForeignKey(o => o.IdPregunta)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CondicionPregunta>()
                .HasOne(c => c.Pregunta)
                .WithOne(p => p.Condicion)
                .HasForeignKey<CondicionPregunta>(c => c.IdPregunta)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RespuestaEncuesta>()
                .HasIndex(r => new { r.IdEncuesta, r.IdEgresado })
                .IsUnique();

            modelBuilder.Entity<RespuestaEncuesta>()
                .HasOne(r => r.Encuesta)
                .WithMany(e => e.Respuestas)
                .HasForeignKey(r => r.IdEncuesta)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RespuestaEncuesta>()
                .HasOne(r => r.Egresado)
                .WithMany(e => e.RespuestasEncuestas)
                .HasForeignKey(r => r.IdEgresado)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RespuestaPregunta>()
                .HasIndex(r => new { r.IdRespuestaEncuesta, r.IdPregunta })
                .IsUnique();

            modelBuilder.Entity<RespuestaPregunta>()
                .HasOne(r => r.RespuestaEncuesta)
                .WithMany(r => r.Respuestas)
                .HasForeignKey(r => r.IdRespuestaEncuesta)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RespuestaPregunta>()
                .HasOne(r => r.Pregunta)
                .WithMany(p => p.Respuestas)
                .HasForeignKey(r => r.IdPregunta)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RespuestaOpcionPregunta>()
                .HasKey(r => new { r.IdRespuestaPregunta, r.IdOpcion });

            modelBuilder.Entity<RespuestaOpcionPregunta>()
                .HasOne(r => r.RespuestaPregunta)
                .WithMany(r => r.OpcionesSeleccionadas)
                .HasForeignKey(r => r.IdRespuestaPregunta)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RespuestaOpcionPregunta>()
                .HasOne(r => r.Opcion)
                .WithMany()
                .HasForeignKey(r => r.IdOpcion)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CompetenciaEgresado>()
                .HasOne(c => c.Egresado)
                .WithMany(e => e.Competencias)
                .HasForeignKey(c => c.IdEgresado)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<EvidenciaPerfil>()
                .HasOne(e => e.Egresado)
                .WithMany(p => p.EvidenciasPerfil)
                .HasForeignKey(e => e.IdEgresado)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Egresado>()
                .HasOne(e => e.AvisoPrivacidadAceptado)
                .WithMany(a => a.EgresadosAceptantes)
                .HasForeignKey(e => e.IdAvisoPrivacidadVersion)
                .OnDelete(DeleteBehavior.Restrict);
        
        }
   

    
            }
}
