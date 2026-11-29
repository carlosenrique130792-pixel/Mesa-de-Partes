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

            // TODO 1: Validar que el DNI tenga exactamente 8 caracteres (usar dni.Length != 8)
            dni.Length ! = 8;

            // TODO 2: Validar con un bucle 'for' que todos los caracteres del DNI sean números (usar char.IsDigit)
            for 0 ; dni.Length > 0;

            return "";
        
    }
}
