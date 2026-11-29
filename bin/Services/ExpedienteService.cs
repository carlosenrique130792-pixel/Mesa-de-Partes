using SistemaExpedientes.Models;

namespace SistemaExpedientes.Services
{
    // Módulo principal de lógica: coordina registro, código, búsqueda, ordenamiento y JSON
    public class ExpedienteService
    {
        private List<Expediente> listaExpedientes;
        private Validador validador;
        private ArchivoJson archivoJson;

        public ExpedienteService(string rutaArchivo = "expedientes.json")
        {
            validador = new Validador();
            archivoJson = new ArchivoJson(rutaArchivo);

            // Al iniciar el programa cargamos los registros guardados en el JSON
            listaExpedientes = archivoJson.Cargar();
        }

        public string ObtenerRutaJson()
        {
            return archivoJson.ObtenerRuta();
        }

        public List<Expediente> ObtenerTodos()
        {
            return listaExpedientes;
        }

        // Proceso 4: Genera el código correlativo con formato EXP-AAAA-NNNN
        private string GenerarCodigo()
        {
            int anio = DateTime.Now.Year;
            string prefijo = "EXP-" + anio + "-";
            int mayorNumero = 0;

            // Buscamos el número más alto del año actual para no repetir códigos
            for (int i = 0; i < listaExpedientes.Count; i++)
            {
                string codigoActual = listaExpedientes[i].Codigo;
                if (codigoActual.StartsWith(prefijo))
                {
                    string parteNumero = codigoActual.Substring(prefijo.Length);
                    int numero;
                    if (int.TryParse(parteNumero, out numero))
                    {
                        if (numero > mayorNumero)
                        {
                            mayorNumero = numero;
                        }
                    }
                }
            }

            int siguiente = mayorNumero + 1;
            // D4 rellena con ceros a la izquierda (ejemplo: 1 -> 0001)
            return prefijo + siguiente.ToString("D4");
        }

        // Ejecuta los procesos 1 al 7 para registrar un expediente. Devuelve "" si fue exitoso o el mensaje de error
        public string RegistrarExpediente(string nombre, string dni, string tipo, string asunto, out Expediente nuevo)
        {
            nuevo = null;

            // Procesos 1, 2 y 3: Validación y limpieza de campos
            string error = validador.ValidarCampos(nombre, dni, tipo, asunto);
            if (error != "")
            {
                return error;
            }

            // Proceso 4 y 5: Creamos el expediente con código correlativo, fecha/hora y estado "Registrado"
            nuevo = new Expediente
            {
                Codigo = GenerarCodigo(),
                NombreCompleto = nombre.Trim(),
                Dni = dni.Trim(),
                TipoDocumento = tipo.Trim(),
                Asunto = asunto.Trim(),
                FechaRegistro = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                Estado = "Registrado"
            };

            // Agregamos a la lista y guardamos en expedientes.json (Proceso 7)
            listaExpedientes.Add(nuevo);
            archivoJson.Guardar(listaExpedientes);

            return "";
        }

        // Desafío 1: Algoritmo de búsqueda lineal por código (EXP-AAAA-NNNN)
        public Expediente BuscarPorCodigo(string codigoBuscado)
        {
            string codigoLimpio = codigoBuscado.Trim().ToUpper();

            for (int i = 0; i < listaExpedientes.Count; i++)
            {
                if (listaExpedientes[i].Codigo.ToUpper() == codigoLimpio)
                {
                    return listaExpedientes[i];
                }
            }

            return null;
        }

        // Desafío 2: Algoritmo de ordenamiento Burbuja (Bubble Sort) por Nombre completo (A-Z)
        public void OrdenarPorNombre()
        {
            int n = listaExpedientes.Count;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - 1 - i; j++)
                {
                    // Comparamos los nombres ignorando mayúsculas y minúsculas
                    if (string.Compare(listaExpedientes[j].NombreCompleto, listaExpedientes[j + 1].NombreCompleto, StringComparison.CurrentCultureIgnoreCase) > 0)
                    {
                        // Intercambiamos las posiciones usando una variable auxiliar
                        Expediente temp = listaExpedientes[j];
                        listaExpedientes[j] = listaExpedientes[j + 1];
                        listaExpedientes[j + 1] = temp;
                    }
                }
            }
        }
    }
}
