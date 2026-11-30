using System.Text.Json;
using SistemaExpedientes.Models;

namespace SistemaExpedientes.Services
{
    // Clase encargada de guardar y leer el archivo expedientes.json
    public class ArchivoJson
    {
        private string ruta = "expedientes.json";

        // Informa si la carga falló para evitar sobrescribir un archivo inválido.
        public string ErrorCarga { get; private set; }

        public List<Expediente> Cargar()
        {
            if (!File.Exists(ruta))
            {
                return new List<Expediente>();
            }

            try
            {
                string json = File.ReadAllText(ruta);
                List<Expediente> expedientes = JsonSerializer.Deserialize<List<Expediente>>(json);

                if (expedientes == null || expedientes.Any(expediente => expediente == null))
                {
                    throw new JsonException("El archivo no contiene una lista válida de expedientes.");
                }

                return expedientes;
            }
            catch (JsonException ex)
            {
                ErrorCarga = "No se pudo leer expedientes.json porque su contenido no es válido. " + ex.Message;
            }
            catch (IOException ex)
            {
                ErrorCarga = "No se pudo leer expedientes.json. " + ex.Message;
            }
            catch (UnauthorizedAccessException ex)
            {
                ErrorCarga = "No se pudo acceder a expedientes.json. " + ex.Message;
            }

            return new List<Expediente>();
        }

        // Guarda los datos sin reemplazar un archivo cuya carga haya fallado.
        public void Guardar(List<Expediente> lista)
        {
            if (ErrorCarga != null)
            {
                throw new InvalidOperationException("No se guardaron cambios para proteger el archivo original. " + ErrorCarga);
            }

            var opciones = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string textoJson = JsonSerializer.Serialize(lista, opciones);
            File.WriteAllText(ruta, textoJson);
        }
    }
}
