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
        
            modelBuilder.Entity<FormacionAcademica>(entity =>
            {
                entity.Property(e => e.NombrePrograma).IsRequired(false);
                entity.Property(e => e.Grado).IsRequired(false);
                entity.Property(e => e.Institucion).IsRequired(false);
                entity.Property(e => e.Pais).IsRequired(false);
                entity.Property(e => e.EstadoPrograma).IsRequired(false);
                entity.Property(e => e.FechaInicio).IsRequired(false);
            });

            modelBuilder.Entity<ExperienciaLaboral>(entity =>
            {
                entity.Property(e => e.Institucion).IsRequired(false);
                entity.Property(e => e.Puesto).IsRequired(false);
                entity.Property(e => e.Sector).IsRequired(false);
                entity.Property(e => e.FechaInicio).IsRequired(false);
                entity.Property(e => e.ActividadesPrincipales).IsRequired(false);
            });

            modelBuilder.Entity<ProductividadCientifica>(entity =>
            {
                entity.Property(e => e.TipoProducto).IsRequired(false);
                entity.Property(e => e.Titulo).IsRequired(false);
                entity.Property(e => e.RevistaOLibro).IsRequired(false);
                entity.Property(e => e.AnoPublicacion).IsRequired(false);
            });

            modelBuilder.Entity<CoautorProducto>(entity =>
            {
                entity.Property(e => e.Nombres).IsRequired(false);
                entity.Property(e => e.ApellidoPaterno).IsRequired(false);
                entity.Property(e => e.Rol).IsRequired(false);
            });

            modelBuilder.Entity<ProyectoInvestigacion>(entity =>
            {
                entity.Property(e => e.Nombre).IsRequired(false);
                entity.Property(e => e.Institucion).IsRequired(false);
                entity.Property(e => e.Periodo).IsRequired(false);
                entity.Property(e => e.Funcion).IsRequired(false);
                entity.Property(e => e.Estado).IsRequired(false);
            });

            modelBuilder.Entity<ReconocimientoAcademico>(entity =>
            {
                entity.Property(e => e.TipoRegistro).IsRequired(false);
            });

            modelBuilder.Entity<ContribucionSocial>(entity =>
            {
                entity.Property(e => e.NombreActividad).IsRequired(false);
                entity.Property(e => e.TipoContribucion).IsRequired(false);
                entity.Property(e => e.SectorAtendido).IsRequired(false);
                entity.Property(e => e.FechaInicio).IsRequired(false);
                entity.Property(e => e.Descripcion).IsRequired(false);
                entity.Property(e => e.Resultados).IsRequired(false);
            });

        }

        public override int SaveChanges()
        {
            ActualizarFechaModificacionEgresados();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await ActualizarFechaModificacionEgresadosAsync(cancellationToken);
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void ActualizarFechaModificacionEgresados()
        {
            var ahora = DateTime.UtcNow;
            var idsPendientes = RecolectarIdsEgresadosModificados(ahora);

            if (idsPendientes.Count == 0) return;

            var egresados = Egresados.Where(e => idsPendientes.Contains(e.IdEgresado)).ToList();
            foreach (var egresado in egresados)
            {
                egresado.FechaUltimaActualizacion = ahora;
            }
        }

        private async Task ActualizarFechaModificacionEgresadosAsync(CancellationToken cancellationToken)
        {
            var ahora = DateTime.UtcNow;
            var idsPendientes = RecolectarIdsEgresadosModificados(ahora);

            if (idsPendientes.Count == 0) return;

            var egresados = await Egresados
                .Where(e => idsPendientes.Contains(e.IdEgresado))
                .ToListAsync(cancellationToken);

            foreach (var egresado in egresados)
            {
                egresado.FechaUltimaActualizacion = ahora;
            }
        }

        private HashSet<int> RecolectarIdsEgresadosModificados(DateTime ahora)
        {
            var idsAfectados = new HashSet<int>();
            var entradas = ChangeTracker.Entries()
                .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
                .ToList();

            foreach (var entry in entradas)
            {
                // 1. Si se modificó directamente el Egresado
                if (entry.Entity is Egresado egresado && entry.State != EntityState.Deleted)
                {
                    egresado.FechaUltimaActualizacion = ahora;
                    continue;
                }

                // 2. Si se agregó, editó o eliminó cualquier entidad hija relacionada
                int? idEgresado = entry.Entity switch
                {
                    PerfilAcademico x => x.EgresadoId,
                    SituacionLaboral x => x.EgresadoId,
                    ExperienciaLaboral x => x.EgresadoId,
                    FormacionAcademica x => x.EgresadoId,
                    ProductividadCientifica x => x.EgresadoId,
                    ProyectoInvestigacion x => x.EgresadoId,
                    ReconocimientoAcademico x => x.EgresadoId,
                    ContribucionSocial x => x.EgresadoId,
                    ResumenProductividad x => x.EgresadoId,
                    ValorCampoEgresado x => x.IdEgresado,
                    _ => null
                };

                if (idEgresado is > 0)
                {
                    idsAfectados.Add(idEgresado.Value);
                }
            }

            // Si algún Egresado ya está siendo rastreado en memoria, actualízalo directo sin consultar la BD
            foreach (var entry in ChangeTracker.Entries<Egresado>())
            {
                if (idsAfectados.Remove(entry.Entity.IdEgresado) && entry.State != EntityState.Deleted)
                {
                    entry.Entity.FechaUltimaActualizacion = ahora;
                }
            }

            return idsAfectados;
        }



    }
}
