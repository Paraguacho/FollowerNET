using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Follower.Migrations
{
    /// <inheritdoc />
    public partial class ImplementarEncuestasYPerfil : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "Usuarios",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "Facebook",
                table: "Perfiles_Academicos",
                type: "varchar(255)",
                maxLength: 255,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "IdAvisoPrivacidadVersion",
                table: "Egresados",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Avisos_Privacidad_Versiones",
                columns: table => new
                {
                    IdAvisoPrivacidadVersion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Version = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RutaDocumento = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FechaVigencia = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    EsVigente = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Avisos_Privacidad_Versiones", x => x.IdAvisoPrivacidadVersion);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Competencias_Egresados",
                columns: table => new
                {
                    IdCompetencia = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IdEgresado = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descripcion = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Nivel = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Competencias_Egresados", x => x.IdCompetencia);
                    table.ForeignKey(
                        name: "FK_Competencias_Egresados_Egresados_IdEgresado",
                        column: x => x.IdEgresado,
                        principalTable: "Egresados",
                        principalColumn: "IdEgresado",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Encuestas",
                columns: table => new
                {
                    IdEncuesta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IdPrograma = table.Column<int>(type: "int", nullable: false),
                    IdUsuarioCreador = table.Column<int>(type: "int", nullable: false),
                    Titulo = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descripcion = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Estado = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FechaCreacion = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    FechaPublicacion = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    FechaCierre = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Encuestas", x => x.IdEncuesta);
                    table.ForeignKey(
                        name: "FK_Encuestas_Programas_Educativos_IdPrograma",
                        column: x => x.IdPrograma,
                        principalTable: "Programas_Educativos",
                        principalColumn: "IdPrograma",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Encuestas_Usuarios_IdUsuarioCreador",
                        column: x => x.IdUsuarioCreador,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Evidencias_Perfil",
                columns: table => new
                {
                    IdEvidencia = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IdEgresado = table.Column<int>(type: "int", nullable: false),
                    Seccion = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IdRegistroRelacionado = table.Column<int>(type: "int", nullable: true),
                    NombreArchivo = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RutaArchivo = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TipoContenido = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TamanoBytes = table.Column<long>(type: "bigint", nullable: false),
                    FechaCarga = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Evidencias_Perfil", x => x.IdEvidencia);
                    table.ForeignKey(
                        name: "FK_Evidencias_Perfil_Egresados_IdEgresado",
                        column: x => x.IdEgresado,
                        principalTable: "Egresados",
                        principalColumn: "IdEgresado",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Preguntas_Encuesta",
                columns: table => new
                {
                    IdPregunta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IdEncuesta = table.Column<int>(type: "int", nullable: false),
                    Texto = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Tipo = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EsObligatoria = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Preguntas_Encuesta", x => x.IdPregunta);
                    table.ForeignKey(
                        name: "FK_Preguntas_Encuesta_Encuestas_IdEncuesta",
                        column: x => x.IdEncuesta,
                        principalTable: "Encuestas",
                        principalColumn: "IdEncuesta",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Respuestas_Encuesta",
                columns: table => new
                {
                    IdRespuestaEncuesta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IdEncuesta = table.Column<int>(type: "int", nullable: false),
                    IdEgresado = table.Column<int>(type: "int", nullable: false),
                    FechaRespuesta = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Respuestas_Encuesta", x => x.IdRespuestaEncuesta);
                    table.ForeignKey(
                        name: "FK_Respuestas_Encuesta_Egresados_IdEgresado",
                        column: x => x.IdEgresado,
                        principalTable: "Egresados",
                        principalColumn: "IdEgresado",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Respuestas_Encuesta_Encuestas_IdEncuesta",
                        column: x => x.IdEncuesta,
                        principalTable: "Encuestas",
                        principalColumn: "IdEncuesta",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Condiciones_Pregunta",
                columns: table => new
                {
                    IdCondicion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IdPregunta = table.Column<int>(type: "int", nullable: false),
                    TerminoBusqueda = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AnioEgresoDesde = table.Column<int>(type: "int", nullable: true),
                    AnioEgresoHasta = table.Column<int>(type: "int", nullable: true),
                    SituacionLaboral = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Sector = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NivelEstudioActual = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    InstitucionActual = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Ciudad = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Estado = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Pais = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SoloDesactualizados = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Condiciones_Pregunta", x => x.IdCondicion);
                    table.ForeignKey(
                        name: "FK_Condiciones_Pregunta_Preguntas_Encuesta_IdPregunta",
                        column: x => x.IdPregunta,
                        principalTable: "Preguntas_Encuesta",
                        principalColumn: "IdPregunta",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Opciones_Pregunta_Encuesta",
                columns: table => new
                {
                    IdOpcion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IdPregunta = table.Column<int>(type: "int", nullable: false),
                    Texto = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Orden = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Opciones_Pregunta_Encuesta", x => x.IdOpcion);
                    table.ForeignKey(
                        name: "FK_Opciones_Pregunta_Encuesta_Preguntas_Encuesta_IdPregunta",
                        column: x => x.IdPregunta,
                        principalTable: "Preguntas_Encuesta",
                        principalColumn: "IdPregunta",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Respuestas_Pregunta",
                columns: table => new
                {
                    IdRespuestaPregunta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IdRespuestaEncuesta = table.Column<int>(type: "int", nullable: false),
                    IdPregunta = table.Column<int>(type: "int", nullable: false),
                    ValorTexto = table.Column<string>(type: "varchar(4000)", maxLength: 4000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Respuestas_Pregunta", x => x.IdRespuestaPregunta);
                    table.ForeignKey(
                        name: "FK_Respuestas_Pregunta_Preguntas_Encuesta_IdPregunta",
                        column: x => x.IdPregunta,
                        principalTable: "Preguntas_Encuesta",
                        principalColumn: "IdPregunta",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Respuestas_Pregunta_Respuestas_Encuesta_IdRespuestaEncuesta",
                        column: x => x.IdRespuestaEncuesta,
                        principalTable: "Respuestas_Encuesta",
                        principalColumn: "IdRespuestaEncuesta",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Respuestas_Opciones_Pregunta",
                columns: table => new
                {
                    IdRespuestaPregunta = table.Column<int>(type: "int", nullable: false),
                    IdOpcion = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Respuestas_Opciones_Pregunta", x => new { x.IdRespuestaPregunta, x.IdOpcion });
                    table.ForeignKey(
                        name: "FK_Respuestas_Opciones_Pregunta_Opciones_Pregunta_Encuesta_IdOp~",
                        column: x => x.IdOpcion,
                        principalTable: "Opciones_Pregunta_Encuesta",
                        principalColumn: "IdOpcion",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Respuestas_Opciones_Pregunta_Respuestas_Pregunta_IdRespuesta~",
                        column: x => x.IdRespuestaPregunta,
                        principalTable: "Respuestas_Pregunta",
                        principalColumn: "IdRespuestaPregunta",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Egresados_IdAvisoPrivacidadVersion",
                table: "Egresados",
                column: "IdAvisoPrivacidadVersion");

            migrationBuilder.CreateIndex(
                name: "IX_Competencias_Egresados_IdEgresado",
                table: "Competencias_Egresados",
                column: "IdEgresado");

            migrationBuilder.CreateIndex(
                name: "IX_Condiciones_Pregunta_IdPregunta",
                table: "Condiciones_Pregunta",
                column: "IdPregunta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Encuestas_IdPrograma",
                table: "Encuestas",
                column: "IdPrograma");

            migrationBuilder.CreateIndex(
                name: "IX_Encuestas_IdUsuarioCreador",
                table: "Encuestas",
                column: "IdUsuarioCreador");

            migrationBuilder.CreateIndex(
                name: "IX_Evidencias_Perfil_IdEgresado",
                table: "Evidencias_Perfil",
                column: "IdEgresado");

            migrationBuilder.CreateIndex(
                name: "IX_Opciones_Pregunta_Encuesta_IdPregunta",
                table: "Opciones_Pregunta_Encuesta",
                column: "IdPregunta");

            migrationBuilder.CreateIndex(
                name: "IX_Preguntas_Encuesta_IdEncuesta",
                table: "Preguntas_Encuesta",
                column: "IdEncuesta");

            migrationBuilder.CreateIndex(
                name: "IX_Respuestas_Encuesta_IdEgresado",
                table: "Respuestas_Encuesta",
                column: "IdEgresado");

            migrationBuilder.CreateIndex(
                name: "IX_Respuestas_Encuesta_IdEncuesta_IdEgresado",
                table: "Respuestas_Encuesta",
                columns: new[] { "IdEncuesta", "IdEgresado" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Respuestas_Opciones_Pregunta_IdOpcion",
                table: "Respuestas_Opciones_Pregunta",
                column: "IdOpcion");

            migrationBuilder.CreateIndex(
                name: "IX_Respuestas_Pregunta_IdPregunta",
                table: "Respuestas_Pregunta",
                column: "IdPregunta");

            migrationBuilder.CreateIndex(
                name: "IX_Respuestas_Pregunta_IdRespuestaEncuesta_IdPregunta",
                table: "Respuestas_Pregunta",
                columns: new[] { "IdRespuestaEncuesta", "IdPregunta" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Egresados_Avisos_Privacidad_Versiones_IdAvisoPrivacidadVersi~",
                table: "Egresados",
                column: "IdAvisoPrivacidadVersion",
                principalTable: "Avisos_Privacidad_Versiones",
                principalColumn: "IdAvisoPrivacidadVersion",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Egresados_Avisos_Privacidad_Versiones_IdAvisoPrivacidadVersi~",
                table: "Egresados");

            migrationBuilder.DropTable(
                name: "Avisos_Privacidad_Versiones");

            migrationBuilder.DropTable(
                name: "Competencias_Egresados");

            migrationBuilder.DropTable(
                name: "Condiciones_Pregunta");

            migrationBuilder.DropTable(
                name: "Evidencias_Perfil");

            migrationBuilder.DropTable(
                name: "Respuestas_Opciones_Pregunta");

            migrationBuilder.DropTable(
                name: "Opciones_Pregunta_Encuesta");

            migrationBuilder.DropTable(
                name: "Respuestas_Pregunta");

            migrationBuilder.DropTable(
                name: "Preguntas_Encuesta");

            migrationBuilder.DropTable(
                name: "Respuestas_Encuesta");

            migrationBuilder.DropTable(
                name: "Encuestas");

            migrationBuilder.DropIndex(
                name: "IX_Egresados_IdAvisoPrivacidadVersion",
                table: "Egresados");

            migrationBuilder.DropColumn(
                name: "Activo",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "Facebook",
                table: "Perfiles_Academicos");

            migrationBuilder.DropColumn(
                name: "IdAvisoPrivacidadVersion",
                table: "Egresados");
        }
    }
}
