using System.Text.Json;
using System.Text.Json.Serialization;
using CapaEntidad.Excepciones;

namespace CapaDatos
{
    /// <summary>
    /// Manejador genérico de persistencia en archivos JSON.
    /// Proporciona métodos asíncronos para leer y escribir listas de objetos.
    /// Soporta polimorfismo mediante JsonStringEnumConverter.
    /// </summary>
    public static class ManejadorJson
    {
        private static readonly JsonSerializerOptions Opciones = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        /// <summary>
        /// Lee una lista de objetos desde un archivo JSON.
        /// Si el archivo no existe o está vacío, retorna una lista vacía.
        /// </summary>
        public static async Task<List<T>> LeerAsync<T>(string ruta)
        {
            if (!File.Exists(ruta)) return new List<T>();
            try
            {
                string contenido = await File.ReadAllTextAsync(ruta);
                if (string.IsNullOrWhiteSpace(contenido)) return new List<T>();
                return JsonSerializer.Deserialize<List<T>>(contenido, Opciones)
                       ?? new List<T>();
            }
            catch (JsonException ex)
            {
                throw new ArchivoCorruptoException(ruta, ex);
            }
        }

        /// <summary>
        /// Escribe una lista de objetos a un archivo JSON.
        /// Crea el directorio si no existe.
        /// </summary>
        public static async Task EscribirAsync<T>(string ruta, List<T> datos)
        {
            string? dir = Path.GetDirectoryName(ruta);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

            string contenido = JsonSerializer.Serialize(datos, Opciones);
            await File.WriteAllTextAsync(ruta, contenido);
        }
    }
}
