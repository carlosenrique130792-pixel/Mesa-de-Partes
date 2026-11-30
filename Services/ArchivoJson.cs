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
        if (!File.Exists(ruta))
        {
            return new List<Expediente>();
        }
    
        string json = File.ReadAllText(ruta);
    
        List<Expediente> expedientes =
            JsonSerializer.Deserialize<List<Expediente>>(json)
            ?? new List<Expediente>();
    
        return expedientes;
    }

        //guarda la lista de expedientes en el archivo json
        public void Guardar(List<Expediente> lista)
        {
            var opciones = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string textoJson = JsonSerializer.Serialize(lista, opciones);
            File.WriteAllText(ruta, textoJson);

        }
    }
}
