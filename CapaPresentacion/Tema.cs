using System.Drawing.Text;

namespace CapaPresentacion
{
    /// <summary>
    /// Tema visual centralizado de AndesBank.
    /// Contiene la paleta de colores oficial y helpers de tipografía/estilo
    /// para que todos los formularios compartan una misma identidad visual.
    /// </summary>
    public static class Tema
    {
        // Paleta oficial AndesBank
        public static readonly Color VerdeOscuro   = ColorTranslator.FromHtml("#1E5E3A"); // Acción principal
        public static readonly Color VerdeMedio    = ColorTranslator.FromHtml("#2E7D32"); // Acción secundaria
        public static readonly Color VerdeClaro    = ColorTranslator.FromHtml("#81A64B"); // Registro / énfasis
        public static readonly Color VerdeMuyClaro = ColorTranslator.FromHtml("#B7D39A"); // Realces
        public static readonly Color FondoFormulario = ColorTranslator.FromHtml("#E8F1E7"); // BackColor de Forms
        public static readonly Color FondoPanel    = ColorTranslator.FromHtml("#F4F7F2"); // Paneles/GroupBoxes
        public static readonly Color TextoOscuro   = ColorTranslator.FromHtml("#3B3B3B"); // Texto principal
        public static readonly Color TextoTenue    = ColorTranslator.FromHtml("#9E9E9E"); // Placeholders / vacíos
        public static readonly Color Azul          = ColorTranslator.FromHtml("#1565C0"); // Transacciones
        public static readonly Color Naranja       = ColorTranslator.FromHtml("#B36A1E"); // Créditos / Retirar
        public static readonly Color Purpura       = ColorTranslator.FromHtml("#6A1B9A"); // Gestión / Historial
        public static readonly Color Rojo          = ColorTranslator.FromHtml("#C62828"); // Acciones destructivas
        public static readonly Color Teal          = ColorTranslator.FromHtml("#00695C"); // Reportes / Aprobación

        private const string NombreFuentePreferida = "Poppins";
        private static readonly bool poppinsDisponible = EstaInstalada(NombreFuentePreferida);

        private static bool EstaInstalada(string nombre)
        {
            try
            {
                using var coleccion = new InstalledFontCollection();
                foreach (var familia in coleccion.Families)
                {
                    if (familia.Name.Equals(nombre, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }
            catch
            {
                // Si por algún motivo no se puede consultar, se usa la fuente de respaldo.
            }
            return false;
        }

        /// <summary>Nombre de la fuente a usar: Poppins si está instalada, si no Segoe UI.</summary>
        public static string NombreFuente => poppinsDisponible ? NombreFuentePreferida : "Segoe UI";

        public static Font FuenteTitulo(float tamano = 16F) => new Font(NombreFuente, tamano, FontStyle.Bold);
        public static Font FuenteSubtitulo(float tamano = 10F) => new Font(NombreFuente, tamano, FontStyle.Italic);
        public static Font FuenteTexto(float tamano = 9F) => new Font(NombreFuente, tamano, FontStyle.Regular);
        public static Font FuenteTextoNegrita(float tamano = 9F) => new Font(NombreFuente, tamano, FontStyle.Bold);

        /// <summary>Aplica el estilo plano estándar (color sólido + sin borde) a un botón.</summary>
        public static void EstilizarBoton(Button boton, Color colorFondo, float tamanoFuente = 9F)
        {
            boton.BackColor = colorFondo;
            boton.ForeColor = Color.White;
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.Cursor = Cursors.Hand;
            boton.Font = FuenteTextoNegrita(tamanoFuente);
        }

        /// <summary>Aplica el estilo estándar de encabezado de columnas a un DataGridView.</summary>
        public static void EstilizarGrid(DataGridView grid)
        {
            grid.BackgroundColor = FondoPanel;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = VerdeMuyClaro;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = VerdeOscuro;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = FuenteTextoNegrita(9F);
            grid.ColumnHeadersHeight = 32;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = TextoOscuro;
            grid.DefaultCellStyle.SelectionBackColor = VerdeMuyClaro;
            grid.DefaultCellStyle.SelectionForeColor = TextoOscuro;
            grid.DefaultCellStyle.Font = FuenteTexto(9F);
            grid.RowTemplate.Height = 28;
        }
    }
}
