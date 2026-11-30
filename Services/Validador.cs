namespace SistemaExpedientes.Services
{
    // Clase para validar los datos que escribe el usuario
    public class Validador
    {
        public static string[] Tipos = { "Solicitud", "Reclamo", "Oficio", "Informe", "Otros" };

        public string Validar(string nombre, string dni, string tipo, string asunto)
        {
            Validar(nombre, dni, tipo, asunto, out string mensajeError);
            return mensajeError;
        }

        // Valida los campos y devuelve el mensaje mediante un parámetro out.
        public bool Validar(string nombre, string dni, string tipo, string asunto, out string mensajeError)
        {
            nombre = NormalizarTexto(nombre);
            dni = dni.Trim();
            tipo = NormalizarTexto(tipo);
            asunto = NormalizarTexto(asunto);
            mensajeError = "";

            if (nombre == "" || dni == "" || tipo == "" || asunto == "")
            {
                mensajeError = "Por favor complete todos los campos.";
                return false;
            }

            // El DNI debe contener exactamente ocho dígitos.
            if (dni.Length != 8)
            {
                mensajeError = "El DNI debe tener 8 dígitos.";
                return false;
            }

            for (int i = 0; i < dni.Length; i++)
            {
                if (!char.IsDigit(dni[i]))
                {
                    mensajeError = "El DNI solo debe tener números.";
                    return false;
                }
            }

            return true;
        }

        // Limpia espacios repetidos y saltos de línea en los textos ingresados.
        private string NormalizarTexto(string texto)
        {
            texto = texto.Trim().Replace("\r", " ").Replace("\n", " ").Replace("\t", " ");
            string[] palabras = texto.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return string.Join(" ", palabras);
        }
    }
}