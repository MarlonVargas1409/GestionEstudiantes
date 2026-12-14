namespace GestionEstudiantes.Models
{
    /// <summary>
    /// Estudiante que asiste a clases presenciales.
    /// La ponderación de exámenes/prácticas, la asistencia mínima y la
    /// penalización por baja asistencia las define el docente
    /// (ver ConfiguracionEvaluacion).
    /// </summary>
    public class EstudiantePresencial : Estudiante
    {
        /// <summary>Porcentaje de asistencia del estudiante (0 - 100).</summary>
        public double Asistencia { get; private set; }

        public EstudiantePresencial(string matricula, string nombre, string apellido, double asistencia)
            : base(matricula, nombre, apellido)
        {
            Asistencia = asistencia;
        }

        public override string Modalidad => "Presencial";

        protected override double PesoExamenes => ConfiguracionEvaluacion.PesoExamenesPresencial;

        /// <summary>
        /// Sobrescritura: aplica la penalización por baja asistencia
        /// sobre el cálculo base de la clase Estudiante.
        /// </summary>
        public override double CalcularNotaFinal()
        {
            double nota = base.CalcularNotaFinal();
            if (Evaluaciones.Count > 0 && Asistencia < ConfiguracionEvaluacion.AsistenciaMinima)
                nota = Math.Max(0, nota - ConfiguracionEvaluacion.PenalizacionAsistencia);
            return Math.Round(nota, 2);
        }

        /// <summary>Sobrescritura: agrega la asistencia a los datos mostrados.</summary>
        public override string MostrarDatos()
        {
            return base.MostrarDatos() + $" Asist: {Asistencia,5:0.#}%";
        }
    }
}
