namespace GestionEstudiantes.Models
{
    /// <summary>
    /// Modelo de respuesta estándar para todas las operaciones del sistema.
    /// En lugar de lanzar excepciones hacia la interfaz, cada operación devuelve
    /// un OperationResult indicando si tuvo éxito, un mensaje descriptivo y,
    /// opcionalmente, los datos producidos por la operación.
    /// </summary>
    public class OperationResult
    {
        /// <summary>Mensaje descriptivo del resultado (éxito o error).</summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>Indica si la operación se completó correctamente.</summary>
        public bool Success { get; set; }

        /// <summary>Datos devueltos por la operación (cualquier tipo).</summary>
        public dynamic? Data { get; set; }

        /// <summary>Crea un resultado exitoso.</summary>
        public static OperationResult Ok(string message, dynamic? data = null)
        {
            return new OperationResult { Success = true, Message = message, Data = data };
        }

        /// <summary>Crea un resultado fallido.</summary>
        public static OperationResult Fail(string message)
        {
            return new OperationResult { Success = false, Message = message, Data = null };
        }

        public override string ToString()
        {
            return (Success ? "[OK] " : "[ERROR] ") + Message;
        }
    }
}
