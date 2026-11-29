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

            return new List<Expediente>();
        }

        public void Guardar(List<Expediente> lista)
        {
            // TODO 4: Convertir 'lista' a texto JSON con JsonSerializer.Serialize(lista, opciones)
            // y guardarlo en disco con File.WriteAllText(ruta, textoJson)
        }
    }
}
