namespace GestionEstudiantes.Models
{
    /// <summary>
    /// Clase base abstracta para cualquier persona del sistema (docentes y estudiantes).
    /// Agrupa los datos comunes y obliga a las clases derivadas a definir
    /// cómo se muestran sus datos (polimorfismo).
    /// </summary>
    public abstract class Persona
    {
        public string Nombre { get; private set; }
        public string Apellido { get; private set; }

        /// <summary>Nombre completo calculado a partir de nombre y apellido.</summary>
        public string NombreCompleto => $"{Nombre} {Apellido}";

        protected Persona(string nombre, string apellido)
        {
            Nombre = nombre.Trim();
            Apellido = apellido.Trim();
        }

        /// <summary>
        /// Cada tipo de persona decide qué información mostrar.
        /// </summary>
        public abstract string MostrarDatos();

        public override string ToString() => NombreCompleto;
    }
}
