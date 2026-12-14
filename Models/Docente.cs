namespace GestionEstudiantes.Models
{
    /// <summary>
    /// Docente de la universidad. Hereda de Persona e imparte
    /// una o más asignaturas.
    /// </summary>
    public class Docente : Persona
    {
        private readonly List<Asignatura> _asignaturas = new();

        /// <summary>Asignaturas del docente (solo lectura desde fuera).</summary>
        public IReadOnlyList<Asignatura> Asignaturas => _asignaturas;

        public Docente(string nombre, string apellido) : base(nombre, apellido) { }

        /// <summary>Registra una asignatura validando que el código no exista.</summary>
        public OperationResult AgregarAsignatura(string codigo, string nombre)
        {
            if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(nombre))
                return OperationResult.Fail("El código y el nombre de la asignatura son obligatorios.");

            if (BuscarAsignatura(codigo) != null)
                return OperationResult.Fail($"Ya existe una asignatura con el código {codigo.ToUpper()}.");

            var asignatura = new Asignatura(codigo, nombre);
            _asignaturas.Add(asignatura);
            return OperationResult.Ok($"Asignatura {asignatura.Nombre} registrada.", asignatura);
        }

        /// <summary>Busca una asignatura por su código.</summary>
        public Asignatura? BuscarAsignatura(string codigo)
        {
            return _asignaturas.FirstOrDefault(a =>
                a.Codigo.Equals(codigo.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Sobrescritura: muestra el docente y sus asignaturas.</summary>
        public override string MostrarDatos()
        {
            return $"Docente: {NombreCompleto} | Asignaturas: {_asignaturas.Count}";
        }
    }
}
