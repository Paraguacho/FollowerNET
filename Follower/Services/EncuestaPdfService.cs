using System.Globalization;
using Follower.DTOs;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;

namespace Follower.Services;

public sealed class EncuestaPdfService : IEncuestaPdfService
{
    private const double Margin = 42;
    private const double LineHeight = 15;
    private static readonly XColor Azul = XColor.FromArgb(0, 51, 102);
    private static readonly XFont TituloFont;
    private static readonly XFont SeccionFont;
    private static readonly XFont TextoFont;
    private static readonly XFont TextoNegritaFont;
    private static readonly XFont EncabezadoFont;

    static EncuestaPdfService()
    {
        GlobalFontSettings.UseWindowsFontsUnderWindows = true;
        TituloFont = new XFont("Arial", 20, XFontStyleEx.Bold);
        SeccionFont = new XFont("Arial", 13, XFontStyleEx.Bold);
        TextoFont = new XFont("Arial", 10, XFontStyleEx.Regular);
        TextoNegritaFont = new XFont("Arial", 10, XFontStyleEx.Bold);
        EncabezadoFont = new XFont("Arial", 9, XFontStyleEx.Bold);
    }

    public byte[] Generar(EncuestaResultadosDto resultados)
    {
        ArgumentNullException.ThrowIfNull(resultados);

        using var documento = new PdfDocument();
        documento.Info.Title = $"Resultados de encuesta - {resultados.Titulo}";
        documento.Info.Subject = "Resultados consolidados de encuesta";
        documento.Info.Author = "Follower";

        using var stream = new MemoryStream();
        using (var layout = new PdfLayout(documento))
        {
            layout.DibujarTexto(resultados.Titulo, TituloFont, new XSolidBrush(Azul), LineHeight + 9);
            layout.DibujarTexto($"Estado: {resultados.Estado}  ·  Respuestas recibidas: {resultados.TotalRespuestas}", TextoFont, XBrushes.DimGray, LineHeight);
            layout.DibujarTexto($"Generado: {DateTime.Now.ToString("dd/MM/yyyy HH:mm", CultureInfo.CurrentCulture)}", TextoFont, XBrushes.DimGray, LineHeight);
            layout.Espacio(14);

            if (resultados.Preguntas.Count == 0)
            {
                layout.DibujarTexto("La encuesta todavía no tiene preguntas.", TextoFont, XBrushes.DimGray, LineHeight);
            }
            else
            {
                foreach (var pregunta in resultados.Preguntas)
                {
                    DibujarPregunta(layout, pregunta);
                }
            }
        }

        documento.Save(stream);
        return stream.ToArray();
    }

    private static void DibujarPregunta(PdfLayout layout, PreguntaResultadosDto pregunta)
    {
        layout.Espacio(8);
        layout.DibujarTexto(pregunta.Texto, SeccionFont, new XSolidBrush(Azul), LineHeight + 3);
        layout.DibujarTexto($"{pregunta.Tipo}  ·  {pregunta.TotalRespuestas} respuestas", TextoFont, XBrushes.DimGray, LineHeight);

        if (pregunta.Opciones.Count > 0)
        {
            DibujarOpciones(layout, pregunta.Opciones);
            if (pregunta.TotalRespuestas == 0)
            {
                layout.DibujarTexto("Aún no hay respuestas para esta pregunta.", TextoFont, XBrushes.DimGray, LineHeight);
            }
            return;
        }

        if (pregunta.Tipo == "Numero")
        {
            var promedio = pregunta.PromedioNumerico.HasValue
                ? pregunta.PromedioNumerico.Value.ToString("0.##", CultureInfo.CurrentCulture)
                : "Sin datos numéricos";
            layout.DibujarTexto($"Promedio: {promedio}", TextoNegritaFont, XBrushes.Black, LineHeight + 2);
            return;
        }

        if (pregunta.Tipo is "Texto" or "Fecha" || pregunta.RespuestasAbiertas.Count > 0)
        {
            DibujarTablaRespuestas(layout, pregunta.RespuestasAbiertas);
            return;
        }

        if (pregunta.TotalRespuestas == 0)
        {
            layout.DibujarTexto("Aún no hay respuestas para esta pregunta.", TextoFont, XBrushes.DimGray, LineHeight);
        }
    }

    private static void DibujarOpciones(PdfLayout layout, IReadOnlyList<OpcionResultadoDto> opciones)
    {
        const double anchoBarra = 215;

        foreach (var opcion in opciones)
        {
            layout.DibujarTexto(opcion.Texto, TextoFont, XBrushes.Black, LineHeight);
            layout.AsegurarEspacio(18);

            var y = layout.Y;
            layout.Graphics.DrawRectangle(new XSolidBrush(XColor.FromArgb(235, 239, 244)), new XRect(Margin, y, anchoBarra, 9));
            var porcentaje = Math.Clamp((double)opcion.Porcentaje, 0, 100);
            if (porcentaje > 0)
            {
                layout.Graphics.DrawRectangle(new XSolidBrush(Azul), new XRect(Margin, y, anchoBarra * porcentaje / 100, 9));
            }

            var porcentajeTexto = opcion.Porcentaje.ToString("0.#", CultureInfo.CurrentCulture);
            layout.Graphics.DrawString($"{opcion.Total} ({porcentajeTexto}%)", TextoFont, XBrushes.DimGray,
                new XRect(Margin + anchoBarra + 10, y - 3, 200, 15), XStringFormats.TopLeft);
            layout.Y += 16;
        }

        layout.DibujarTexto("Porcentaje sobre las respuestas de esta pregunta. En selección múltiple, los porcentajes pueden superar el 100% en conjunto.",
            new XFont("Arial", 8, XFontStyleEx.Regular), XBrushes.DimGray, 12);
    }

    private static void DibujarTablaRespuestas(PdfLayout layout, IReadOnlyList<string> respuestas)
    {
        if (respuestas.Count == 0)
        {
            layout.DibujarTexto("Aún no hay respuestas para esta pregunta.", TextoFont, XBrushes.DimGray, LineHeight);
            return;
        }

        DibujarEncabezadoTabla(layout);
        for (var indice = 0; indice < respuestas.Count; indice++)
        {
            var lineas = layout.DividirEnLineas(respuestas[indice], TextoFont, layout.AnchoContenido - 58);
            var posicion = 0;
            var primeraParte = true;

            while (posicion < lineas.Count)
            {
                var lineasDisponibles = Math.Max(1, (int)((layout.LimiteInferior - layout.Y - 8) / LineHeight));
                var cantidadLineas = Math.Min(lineasDisponibles, lineas.Count - posicion);
                var altoFila = cantidadLineas * LineHeight + 8;
                layout.AsegurarEspacio(altoFila);

                var y = layout.Y;
                layout.Graphics.DrawRectangle(new XSolidBrush(indice % 2 == 0
                    ? XColor.FromArgb(247, 249, 251)
                    : XColors.White), new XRect(Margin, y, layout.AnchoContenido, altoFila));
                layout.Graphics.DrawRectangle(XPens.LightGray, new XRect(Margin, y, layout.AnchoContenido, altoFila));
                if (primeraParte)
                {
                    layout.Graphics.DrawString((indice + 1).ToString(CultureInfo.CurrentCulture), TextoFont, XBrushes.Black,
                        new XRect(Margin + 6, y + 4, 42, LineHeight), XStringFormats.TopLeft);
                }

                for (var linea = 0; linea < cantidadLineas; linea++)
                {
                    layout.Graphics.DrawString(lineas[posicion + linea], TextoFont, XBrushes.Black,
                        new XRect(Margin + 50, y + 4 + linea * LineHeight, layout.AnchoContenido - 58, LineHeight), XStringFormats.TopLeft);
                }

                layout.Y += altoFila;
                posicion += cantidadLineas;
                primeraParte = false;

                if (posicion < lineas.Count)
                {
                    layout.NuevaPagina();
                    DibujarEncabezadoTabla(layout);
                }
            }
        }
    }

    private static void DibujarEncabezadoTabla(PdfLayout layout)
    {
        layout.AsegurarEspacio(24);
        var y = layout.Y;
        layout.Graphics.DrawRectangle(new XSolidBrush(XColor.FromArgb(232, 238, 245)),
            new XRect(Margin, y, layout.AnchoContenido, 22));
        layout.Graphics.DrawString("N.º", EncabezadoFont, XBrushes.Black,
            new XRect(Margin + 6, y + 4, 42, 14), XStringFormats.TopLeft);
        layout.Graphics.DrawString("Respuesta", EncabezadoFont, XBrushes.Black,
            new XRect(Margin + 50, y + 4, layout.AnchoContenido - 58, 14), XStringFormats.TopLeft);
        layout.Y += 22;
    }

    private sealed class PdfLayout : IDisposable
    {
        private readonly PdfDocument _documento;
        private PdfPage _pagina = null!;
        private XGraphics _graphics = null!;

        public PdfLayout(PdfDocument documento)
        {
            _documento = documento;
            NuevaPagina();
        }

        public XGraphics Graphics => _graphics;
        public double Y { get; set; }
        public double AnchoContenido => _pagina.Width.Point - Margin * 2;
        public double LimiteInferior => _pagina.Height.Point - Margin;

        public void DibujarTexto(string texto, XFont fuente, XBrush pincel, double altoLinea)
        {
            foreach (var linea in DividirEnLineas(texto, fuente, AnchoContenido))
            {
                AsegurarEspacio(altoLinea);
                _graphics.DrawString(linea, fuente, pincel,
                    new XRect(Margin, Y, AnchoContenido, altoLinea), XStringFormats.TopLeft);
                Y += altoLinea;
            }
        }

        public void Espacio(double alto)
        {
            AsegurarEspacio(alto);
            Y += alto;
        }

        public List<string> DividirEnLineas(string? texto, XFont fuente, double anchoMaximo)
        {
            var resultado = new List<string>();
            var parrafos = (texto ?? string.Empty).Replace("\r", string.Empty).Split('\n');

            foreach (var parrafo in parrafos)
            {
                var linea = string.Empty;
                foreach (var palabra in parrafo.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                {
                    var candidata = string.IsNullOrEmpty(linea) ? palabra : $"{linea} {palabra}";
                    if (_graphics.MeasureString(candidata, fuente).Width <= anchoMaximo)
                    {
                        linea = candidata;
                        continue;
                    }

                    if (linea.Length > 0)
                    {
                        resultado.Add(linea);
                        linea = string.Empty;
                    }

                    foreach (var caracter in palabra)
                    {
                        var candidataLarga = linea + caracter;
                        if (linea.Length > 0 && _graphics.MeasureString(candidataLarga, fuente).Width > anchoMaximo)
                        {
                            resultado.Add(linea);
                            linea = caracter.ToString();
                        }
                        else
                        {
                            linea = candidataLarga;
                        }
                    }
                }

                resultado.Add(linea);
            }

            return resultado.Count == 0 ? new List<string> { string.Empty } : resultado;
        }

        public void AsegurarEspacio(double alto)
        {
            if (Y + alto > LimiteInferior)
            {
                NuevaPagina();
            }
        }

        public void NuevaPagina()
        {
            _graphics?.Dispose();
            _pagina = _documento.AddPage();
            _pagina.Size = PdfSharp.PageSize.A4;
            _graphics = XGraphics.FromPdfPage(_pagina);
            Y = Margin;
            _graphics.DrawString("Resultados de encuesta", EncabezadoFont, new XSolidBrush(Azul),
                new XRect(Margin, Y, AnchoContenido, 16), XStringFormats.TopLeft);
            Y += 20;
            _graphics.DrawLine(new XPen(XColor.FromArgb(215, 222, 230), 0.8), Margin, Y, _pagina.Width.Point - Margin, Y);
            Y += 14;
        }

        public void Dispose() => _graphics?.Dispose();
    }
}
