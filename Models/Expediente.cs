namespace SistemaExpedientes.Models
{
    // Clase que guarda los datos de cada expediente
    public class Expediente
    {
        public string Codigo { get; set; }
        public string NombreCompleto { get; set; }
        public string Dni { get; set; }
        public string TipoDocumento { get; set; }
        public string Asunto { get; set; }
        public string FechaRegistro { get; set; }
        public string Estado { get; set; }
    }
}
