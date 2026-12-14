namespace GestionEstudiantes.Models
{
    /// <summary>
    /// Grupo (sección) de una asignatura. Contiene la lista de estudiantes
    /// inscritos, que pueden ser presenciales o a distancia (polimorfismo:
    /// se almacenan todos como Estudiante).
    /// </summary>
    public class Grupo
    {
        public string Codigo { get; private set; }

        private readonly List<Estudiante> _estudiantes = new();

        /// <summary>Estudiantes del grupo (solo lectura desde fuera).</summary>
        public IReadOnlyList<Estudiante> Estudiantes => _estudiantes;

        public Grupo(string codigo)
        {
            Codigo = codigo.Trim().ToUpper();
        }

        /// <summary>Agrega un estudiante validando que la matrícula no esté repetida.</summary>
        public OperationResult AgregarEstudiante(Estudiante estudiante)
        {
            if (estudiante == null)
                return OperationResult.Fail("El estudiante no puede ser nulo.");

            if (BuscarEstudiante(estudiante.Matricula) != null)
                return OperationResult.Fail($"Ya existe un estudiante con la matrícula {estudiante.Matricula} en el grupo {Codigo}.");

            _estudiantes.Add(estudiante);
            return OperationResult.Ok($"Estudiante {estudiante.NombreCompleto} agregado al grupo {Codigo}.", estudiante);
        }

        /// <summary>Busca un estudiante por matrícula (sin distinguir mayúsculas).</summary>
        public Estudiante? BuscarEstudiante(string matricula)
        {
            return _estudiantes.FirstOrDefault(e =>
                e.Matricula.Equals(matricula.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Calcula el porcentaje de estudiantes aprobados (nota final ≥ 70).
        /// Data contiene: Total, Aprobados, Reprobados y Porcentaje.
        /// </summary>
        public OperationResult CalcularPorcentajeAprobados()
        {
            if (_estudiantes.Count == 0)
                return OperationResult.Fail($"El grupo {Codigo} no tiene estudiantes.");

            int total = _estudiantes.Count;
            int aprobados = _estudiantes.Count(e => e.EstaAprobado());
            double porcentaje = Math.Round(aprobados * 100.0 / total, 2);

            var datos = new
            {
                Total = total,
                Aprobados = aprobados,
                Reprobados = total - aprobados,
                Porcentaje = porcentaje
            };

            return OperationResult.Ok($"Grupo {Codigo}: {porcentaje:0.##}% de aprobados.", datos);
        }

        public override string ToString() => $"Grupo {Codigo} ({_estudiantes.Count} estudiantes)";
    }
}
