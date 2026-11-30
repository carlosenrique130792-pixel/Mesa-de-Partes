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

            // llamamos a guardar lista para guardar en el expediente json
            archivo.Guardar(lista);
            return "";
        }
        //buscamos por codigo usando un bucle for
        public Expediente BuscarPorCodigo(string codigo)
        {
            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i].Codigo == codigo)
                {
                    return lista[i];
                }
            }
            return null;
        }

        
    public Expediente? BuscarRecursivo(string codigo, int indice = 0)
    {
        // Caso base: final de la lista.
        if (indice >= lista.Count)
        {
            return null;
        }
    
        // Caso base: expediente encontrado.
        if (lista[indice].Codigo == codigo)
        {
            return lista[indice];
        }
    
        // Llamada recursiva.
        return BuscarRecursivo(codigo, indice + 1);
    }

        // implementamos doble for para ordena la lista por nombre completo a-z
        public void OrdenarPorNombre()
        {
            for (int i = 0; i < lista.Count - 1; i++)
            {
                for (int j = 0; j < lista.Count - 1 - i; j++)
                {
                    if (string.Compare(lista[j].NombreCompleto, lista[j + 1].NombreCompleto, StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        Expediente temp = lista[j];
                        lista[j] = lista[j + 1];
                        lista[j + 1] = temp;
                    }
                }
            }
        }
    }
}



