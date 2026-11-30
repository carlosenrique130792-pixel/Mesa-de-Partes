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

        public string ErrorCarga
        {
            get { return archivo.ErrorCarga; }
        }

        // Copia los códigos y nombres en arreglos con la misma posición para cada expediente.
        public void ObtenerArreglosParalelos(out string[] codigos, out string[] nombres)
        {
            codigos = new string[lista.Count];
            nombres = new string[lista.Count];

            for (int i = 0; i < lista.Count; i++)
            {
                codigos[i] = lista[i].Codigo;
                nombres[i] = lista[i].NombreCompleto;
            }
        }

        // Método temporal para generar un código básico
        private string GenerarCodigo()
        {
            // Busca el primer número disponible para evitar códigos repetidos.
            int numero = 1;
            string codigo;

            do
            {
                codigo = "EXP-" + DateTime.Now.Year + "-" + numero.ToString("D4");
                numero++;
            }
            while (BuscarPorCodigo(codigo) != null);

            return codigo;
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

            List<Expediente> nuevaLista = new List<Expediente>(lista);
            nuevaLista.Add(nuevo);
            archivo.Guardar(nuevaLista);
            lista = nuevaLista;
            return "";
        }

        // Búsqueda iterativa por código.
        public Expediente BuscarPorCodigo(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
            {
                return null;
            }

            for (int i = 0; i < lista.Count; i++)
            {
                if (string.Equals(lista[i].Codigo, codigo.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return lista[i];
                }
            }
            return null;
        }

        // Búsqueda recursiva con un caso base para detenerse al llegar al final.
        public Expediente BuscarPorCodigoRecursivo(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
            {
                return null;
            }

            return BuscarPorCodigoRecursivo(codigo.Trim(), 0);
        }

        private Expediente BuscarPorCodigoRecursivo(string codigo, int indice)
        {
            if (indice >= lista.Count)
            {
                return null;
            }

            if (string.Equals(lista[indice].Codigo, codigo, StringComparison.OrdinalIgnoreCase))
            {
                return lista[indice];
            }

            return BuscarPorCodigoRecursivo(codigo, indice + 1);
        }

        // Modifica los datos de un expediente y conserva su código y fecha de registro.
        public string Modificar(string codigo, string nombre, string dni, string tipo, string asunto)
        {
            Expediente existente = BuscarPorCodigo(codigo);
            if (existente == null)
            {
                return "No se encontró el expediente indicado.";
            }

            string error = validador.Validar(nombre, dni, tipo, asunto);
            if (error != "")
            {
                return error;
            }

            Expediente actualizado = new Expediente
            {
                Codigo = existente.Codigo,
                NombreCompleto = nombre.Trim(),
                Dni = dni.Trim(),
                TipoDocumento = tipo.Trim(),
                Asunto = asunto.Trim(),
                FechaRegistro = existente.FechaRegistro,
                Estado = existente.Estado
            };

            List<Expediente> nuevaLista = new List<Expediente>(lista);
            int indice = nuevaLista.IndexOf(existente);
            nuevaLista[indice] = actualizado;
            archivo.Guardar(nuevaLista);
            lista = nuevaLista;
            return "";
        }

        // Elimina un expediente por su código y guarda la lista actualizada.
        public bool Eliminar(string codigo)
        {
            Expediente existente = BuscarPorCodigo(codigo);
            if (existente == null)
            {
                return false;
            }

            List<Expediente> nuevaLista = new List<Expediente>(lista);
            nuevaLista.Remove(existente);
            archivo.Guardar(nuevaLista);
            lista = nuevaLista;
            return true;
        }

        // Devuelve una matriz: filas por tipo de documento y columnas por estado.
        public int[,] ObtenerEstadisticas()
        {
            string[] estados = { "Registrado", "En proceso", "Atendido", "Rechazado" };
            int[,] estadisticas = new int[Validador.Tipos.Length, estados.Length];

            for (int i = 0; i < lista.Count; i++)
            {
                int fila = Array.IndexOf(Validador.Tipos, lista[i].TipoDocumento);
                int columna = Array.IndexOf(estados, lista[i].Estado);

                if (fila >= 0 && columna >= 0)
                {
                    estadisticas[fila, columna]++;
                }
            }

            return estadisticas;
        }

        // implementamos doble for para ordenar la lista por nombre completo a-z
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



