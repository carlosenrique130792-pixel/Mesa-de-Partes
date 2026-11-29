using System.Text.Json;
using SistemaExpedientes.Models;

namespace SistemaExpedientes.Services
{
    // Módulo encargado de guardar y leer los expedientes en el archivo expedientes.json
    public class ArchivoJson
    {
        private string rutaArchivo;

        // Constructor: por defecto usa "expedientes.json" en la carpeta actual
        public ArchivoJson(string ruta = "expedientes.json")
        {
            rutaArchivo = Path.GetFullPath(ruta);
        }

        public string ObtenerRuta()
        {
            return rutaArchivo;
        }

        // Carga los expedientes guardados previamente desde el archivo JSON
        public List<Expediente> Cargar()
        {
            // Si el archivo todavía no existe, empezamos con una lista vacía
            if (!File.Exists(rutaArchivo))
            {
                return new List<Expediente>();
            }

            string textoJson = File.ReadAllText(rutaArchivo);
            if (string.IsNullOrWhiteSpace(textoJson))
            {
                return new List<Expediente>();
            }

            List<Expediente> lista = JsonSerializer.Deserialize<List<Expediente>>(textoJson);
            return lista ?? new List<Expediente>();
        }

        // Proceso 7: Guarda toda la lista de expedientes en formato JSON legible
        public void Guardar(List<Expediente> lista)
        {
            JsonSerializerOptions opciones = new JsonSerializerOptions();
            opciones.WriteIndented = true;

            string textoJson = JsonSerializer.Serialize(lista, opciones);
            File.WriteAllText(rutaArchivo, textoJson);
        }
    }
}
