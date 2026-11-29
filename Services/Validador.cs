namespace SistemaExpedientes.Services
{
    // Clase para validar los datos que escribe el usuario
    public class Validador
    {
        public static string[] Tipos = { "Solicitud", "Reclamo", "Oficio", "Informe", "Otros" };

        public string Validar(string nombre, string dni, string tipo, string asunto)
        {
            // Quitamos espacios sobrantes al inicio y al final
            nombre = nombre.Trim();
            dni = dni.Trim();
            tipo = tipo.Trim();
            asunto = asunto.Trim();

            // Verificamos que no haya campos vacíos
            if (nombre == "" || dni == "" || tipo == "" || asunto == "")
            {
                return "Por favor complete todos los campos.";
            }

            //Validar que el DNI tenga exactamente 8 digitos
            if (dni.Length! = 8)
            {
                return "El DNI debe terner 8 digitos.";
            }

            // Validar que cada digito sea del 0 al 9
            for (int i = 0; i < dni.Length; int++)
            {
                if (!char.IsDigit(dni[i]))
                {
                    return "El DNI solo debe tener numeros."
                }
            }
            return "";

        }
    }
}