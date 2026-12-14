namespace GestionEstudiantes.Models
{
    /// <summary>
    /// Clase base abstracta para los estudiantes.
    /// Hereda de Persona y define el comportamiento común: matrícula,
    /// lista de evaluaciones, promedio de exámenes/prácticas y aprobación.
    /// La forma de calcular la nota final depende del tipo de estudiante
    /// (presencial o a distancia), por eso se define como método abstracto.
    /// </summary>
    public abstract class Estudiante : Persona
    {
        /// <summary>Nota mínima para aprobar la asignatura.</summary>
        public const double NotaAprobatoria = 70;

        public string Matricula { get; private set; }

        // Lista privada: solo se modifica a través de AgregarEvaluacion (encapsulamiento).
        private readonly List<Evaluacion> _evaluaciones = new();

        /// <summary>Evaluaciones del estudiante (solo lectura desde fuera).</summary>
        public IReadOnlyList<Evaluacion> Evaluaciones => _evaluaciones;

        /// <summary>Descripción del tipo de estudiante (Presencial / A distancia).</summary>
        public abstract string Modalidad { get; }

        /// <summary>Peso (0 - 1) que tienen los exámenes en la nota final.</summary>
        protected abstract double PesoExamenes { get; }

        /// <summary>Peso (0 - 1) que tienen las prácticas en la nota final.</summary>
        protected double PesoPracticas => 1 - PesoExamenes;

        protected Estudiante(string matricula, string nombre, string apellido)
            : base(nombre, apellido)
        {
            Matricula = matricula.Trim().ToUpper();
        }

        /// <summary>Registra una nueva evaluación validando la nota.</summary>
        public OperationResult AgregarEvaluacion(Evaluacion evaluacion)
        {
            if (evaluacion == null)
                return OperationResult.Fail("La evaluación no puede ser nula.");

            if (!Evaluacion.EsNotaValida(evaluacion.Nota))
                return OperationResult.Fail($"La nota debe estar entre {Evaluacion.NotaMinima} y {Evaluacion.NotaMaxima}.");

            _evaluaciones.Add(evaluacion);
            return OperationResult.Ok($"{evaluacion.Tipo} registrado(a) para {NombreCompleto}.", evaluacion);
        }

        /// <summary>Promedio de los exámenes, o null si no tiene exámenes.</summary>
        public double? PromedioExamenes => Promedio(_evaluaciones.OfType<Examen>());

        /// <summary>Promedio de las prácticas, o null si no tiene prácticas.</summary>
        public double? PromedioPracticas => Promedio(_evaluaciones.OfType<Practica>());

        private static double? Promedio(IEnumerable<Evaluacion> evaluaciones)
        {
            var lista = evaluaciones.ToList();
            return lista.Count == 0 ? null : lista.Average(e => e.Nota);
        }

        /// <summary>
        /// Calcula la nota final ponderando exámenes y prácticas según la modalidad.
        /// Si solo existe un tipo de evaluación, la nota final es su promedio.
        /// Método virtual: las clases derivadas pueden ajustar el cálculo.
        /// </summary>
        public virtual double CalcularNotaFinal()
        {
            double? examenes = PromedioExamenes;
            double? practicas = PromedioPracticas;

            if (examenes.HasValue && practicas.HasValue)
                return Math.Round(examenes.Value * PesoExamenes + practicas.Value * PesoPracticas, 2);
            if (examenes.HasValue)
                return Math.Round(examenes.Value, 2);
            if (practicas.HasValue)
                return Math.Round(practicas.Value, 2);

            return 0;
        }

        /// <summary>Indica si el estudiante aprobó (nota final ≥ 70).</summary>
        public bool EstaAprobado() => CalcularNotaFinal() >= NotaAprobatoria;

        /// <summary>Datos comunes de un estudiante; las derivadas agregan los suyos.</summary>
        public override string MostrarDatos()
        {
            return $"{Matricula,-12} {NombreCompleto,-28} {Modalidad,-12}";
        }

        /// <summary>Línea del reporte de calificaciones.</summary>
        public virtual string MostrarCalificaciones()
        {
            string exa = PromedioExamenes?.ToString("0.00") ?? "-";
            string pra = PromedioPracticas?.ToString("0.00") ?? "-";
            string estado = EstaAprobado() ? "APROBADO" : "REPROBADO";
            return $"{MostrarDatos(),-69} {exa,9} {pra,9} {CalcularNotaFinal(),8:0.00}  {estado}";
        }
    }
}
