using CapaEntidad.Interfaces;

namespace Utilidades
{
    /// <summary>
    /// Implementación asíncrona y thread-safe del logger del sistema.
    /// Escribe logs de errores y operaciones en archivos de texto.
    /// Utiliza un semáforo para garantizar la exclusión mutua en escritura.
    /// </summary>
    public class Logger : ILog
    {
        private static readonly SemaphoreSlim _semaforo = new(1, 1);
        private static readonly string _dirLogs = ObtenerDirectorioLogs();

        private static string ObtenerDirectorioLogs()
        {
            string dir = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Archivos");
            try { Directory.CreateDirectory(dir); } catch { dir = "Archivos"; Directory.CreateDirectory(dir); }
            return dir;
        }

        private string RutaErrores => Path.Combine(_dirLogs, "errores.log");
        private string RutaOperaciones => Path.Combine(_dirLogs, "operaciones.log");

        /// <summary>
        /// Registra un error con el tipo de excepción, mensaje y stack trace.
        /// </summary>
        public async Task RegistrarErrorAsync(Exception ex)
        {
            string linea = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [ERROR] " +
                           $"{ex.GetType().Name}: {ex.Message} | " +
                           $"StackTrace: {ex.StackTrace?.Split('\n')[0]}{Environment.NewLine}";
            await EscribirAsync(RutaErrores, linea);
        }

        /// <summary>
        /// Registra un mensaje informativo en el log de operaciones.
        /// </summary>
        public async Task RegistrarInfoAsync(string mensaje)
        {
            string linea = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [INFO] {mensaje}{Environment.NewLine}";
            await EscribirAsync(RutaOperaciones, linea);
        }

        /// <summary>
        /// Registra una operación del sistema con tipo, usuario y detalle.
        /// </summary>
        public async Task RegistrarOperacionAsync(string operacion, string usuario, string detalle)
        {
            string linea = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [OPERACION] " +
                           $"Op={operacion} | Usuario={usuario} | Detalle={detalle}{Environment.NewLine}";
            await EscribirAsync(RutaOperaciones, linea);
        }

        /// <summary>
        /// Escribe una línea en un archivo de log con exclusión mutua (semáforo).
        /// </summary>
        private static async Task EscribirAsync(string ruta, string contenido)
        {
            await _semaforo.WaitAsync();
            try { await File.AppendAllTextAsync(ruta, contenido); }
            finally { _semaforo.Release(); }
        }
    }
}
