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
            // TODO 4: Si el archivo existe, leerlo con File.ReadAllText(ruta)
            // y convertirlo con JsonSerializer.Deserialize<List<Expediente>>
            if (!File.Exists(ruta))
            {
                return new List<Expediente>();
            }

            string json = File.ReadAllText(ruta);
            List<Expediente> expedientes = JsonSerializer.Deserialize<List<Expediente>>(json);

            return new List<Expediente>();
        }

        //guarda la lista de expedientes en el archivo json
        public void Guardar(List<Expediente> lista)
        {
            var opciones = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string texto.Json = JsonSerializer.Serialize(lista, opciones);
            File.WriteAllText(ruta, textoJson);
          
        }
    }
}
