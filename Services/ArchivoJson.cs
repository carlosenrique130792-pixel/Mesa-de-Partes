using System.Text.Json;
using SistemaExpedientes.Models;

namespace SistemaExpedientes.Services
{
    // Clase encargada de guardar y leer el archivo expedientes.json
    public class ArchivoJson
    {
        private string ruta = "expedientes.json";

        public List<Expediente> Cargar()
        {
            // si los archivos existen lee los datos y los carga en la lista
            if (!File.Exists(ruta))
            {
                return new List<Expediente>();
            }

            string json = File.ReadAllText(ruta);
            List<Expediente> expedientes = JsonSerializer.Deserialize<List<Expediente>>(json);

            return new List<Expediente>();
        }

       
