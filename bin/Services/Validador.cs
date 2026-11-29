namespace SistemaExpedientes.Services
{
    // Módulo encargado de validar los datos ingresados en el formulario
    public class Validador
    {
        // Lista fija de tipos de documento permitidos
        public static string[] TiposDocumento = { "Solicitud", "Reclamo", "Oficio", "Informe", "Otros" };

        // Valida los campos y devuelve un mensaje de error (o cadena vacía "" si todo está bien)
        public string ValidarCampos(string nombre, string dni, string tipo, string asunto)
        {
            // Proceso 1: Quitamos espacios al inicio y al final con Trim()
            nombre = nombre.Trim();
            dni = dni.Trim();
            tipo = tipo.Trim();
            asunto = asunto.Trim();

            // Proceso 2: Verificamos que ningún campo esté vacío
            if (nombre == "" || dni == "" || tipo == "" || asunto == "")
            {
                return "Todos los campos son obligatorios. No deje espacios vacíos.";
            }

            // Proceso 3: Verificamos que el DNI tenga exactamente 8 caracteres
            if (dni.Length != 8)
            {
                return "El DNI debe tener exactamente 8 dígitos.";
            }

            // Proceso 3: Recorremos cada carácter del DNI para comprobar que todos sean números
            for (int i = 0; i < dni.Length; i++)
            {
                if (!char.IsDigit(dni[i]))
                {
                    return "El DNI solo debe contener números.";
                }
            }

            // Si pasa todas las validaciones, devolvemos cadena vacía
            return "";
        }
    }
}
