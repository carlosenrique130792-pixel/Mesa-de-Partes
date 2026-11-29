using SistemaExpedientes.Models;

namespace SistemaExpedientes.Services
{
    // Clase que maneja la lista de expedientes y las operaciones del sistema
    public class ExpedienteService
    {
        private List<Expediente> lista;
        private Validador validador;
        private ArchivoJson archivo;

        public ExpedienteService()
        {
            validador = new Validador();
            archivo = new ArchivoJson();
            lista = archivo.Cargar();
        }

        public List<Expediente> ObtenerTodos()
        {
            return lista;
        }

        // Método temporal para generar un código básico
        private string GenerarCodigo()
        {
            // Construye un codigo de expediente para la fecha
           
            int numero = lista.Count + 1;
            return "EXP-" + DateTime.Now.Year + "-" + numero.ToString("D4");
        }

        // Registra un nuevo expediente si pasa las validaciones
        public string Registrar(string nombre, string dni, string tipo, string asunto)
        {
            string error = validador.Validar(nombre, dni, tipo, asunto);
            if (error != "")
            {
                return error;
            }

            Expediente nuevo = new Expediente();
            nuevo.Codigo = GenerarCodigo();
            nuevo.NombreCompleto = nombre.Trim();
            nuevo.Dni = dni.Trim();
            nuevo.TipoDocumento = tipo.Trim();
            nuevo.Asunto = asunto.Trim();
            nuevo.FechaRegistro = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            nuevo.Estado = "Registrado";

            lista.Add(nuevo);

            // TODO 4: Llamar aquí a archivo.Guardar(lista) para guardar en expedientes.json

            return "";
        }

        public Expediente BuscarPorCodigo(string codigo)
        {
            // TODO 5: Recorrer 'lista' con un bucle 'for' y devolver el expediente cuyo Codigo coincida

            return null;
        }

        public void OrdenarPorNombre()
        {
            // TODO 6: Implementar el algoritmo Burbuja (doble for) para ordenar 'lista' por NombreCompleto (A-Z)
        }
    }
}
