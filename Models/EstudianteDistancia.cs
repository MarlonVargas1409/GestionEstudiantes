namespace GestionEstudiantes.Models
{
    /// <summary>
    /// Estudiante que cursa la asignatura a distancia (virtual).
    /// La ponderación de exámenes/prácticas la define el docente
    /// (ver ConfiguracionEvaluacion).
    /// </summary>
    public class EstudianteDistancia : Estudiante
    {
        /// <summary>Plataforma virtual que utiliza el estudiante.</summary>
        public string Plataforma { get; private set; }

        public EstudianteDistancia(string matricula, string nombre, string apellido, string plataforma)
            : base(matricula, nombre, apellido)
        {
            Plataforma = plataforma.Trim();
        }

        public override string Modalidad => "A distancia";

        protected override double PesoExamenes => ConfiguracionEvaluacion.PesoExamenesDistancia;

        /// <summary>Sobrescritura: agrega la plataforma a los datos mostrados.</summary>
        public override string MostrarDatos()
        {
            return base.MostrarDatos() + $" Plat: {Plataforma}";
        }
    }
}
