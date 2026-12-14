namespace GestionEstudiantes.Models
{
    /// <summary>
    /// Reglas de evaluación definidas por el docente al iniciar la aplicación.
    /// Ningún valor está fijo en el código: todos se capturan por teclado
    /// y se guardan en memoria mientras el programa está en ejecución.
    /// </summary>
    public static class ConfiguracionEvaluacion
    {
        /// <summary>Peso (0 - 1) de los exámenes para estudiantes presenciales.</summary>
        public static double PesoExamenesPresencial { get; private set; }

        /// <summary>Peso (0 - 1) de los exámenes para estudiantes a distancia.</summary>
        public static double PesoExamenesDistancia { get; private set; }

        /// <summary>Asistencia mínima (%) exigida a los estudiantes presenciales.</summary>
        public static double AsistenciaMinima { get; private set; }

        /// <summary>Puntos que se restan si el presencial no alcanza la asistencia mínima.</summary>
        public static double PenalizacionAsistencia { get; private set; }

        /// <summary>
        /// Guarda las reglas validando los rangos.
        /// Los porcentajes se reciben de 0 a 100 y se convierten a 0 - 1.
        /// </summary>
        public static OperationResult Configurar(double porcentajeExamenesPresencial,
                                                 double porcentajeExamenesDistancia,
                                                 double asistenciaMinima,
                                                 double penalizacion)
        {
            if (porcentajeExamenesPresencial < 0 || porcentajeExamenesPresencial > 100 ||
                porcentajeExamenesDistancia < 0 || porcentajeExamenesDistancia > 100)
                return OperationResult.Fail("Los porcentajes de exámenes deben estar entre 0 y 100.");

            if (asistenciaMinima < 0 || asistenciaMinima > 100)
                return OperationResult.Fail("La asistencia mínima debe estar entre 0 y 100.");

            if (penalizacion < 0 || penalizacion > Evaluacion.NotaMaxima)
                return OperationResult.Fail($"La penalización debe estar entre 0 y {Evaluacion.NotaMaxima}.");

            PesoExamenesPresencial = porcentajeExamenesPresencial / 100;
            PesoExamenesDistancia = porcentajeExamenesDistancia / 100;
            AsistenciaMinima = asistenciaMinima;
            PenalizacionAsistencia = penalizacion;

            return OperationResult.Ok("Reglas de evaluación configuradas.");
        }

        /// <summary>Resumen de las reglas para mostrar en pantalla.</summary>
        public static string Resumen()
        {
            return $"Presencial: exámenes {PesoExamenesPresencial * 100:0.##}% / prácticas {(1 - PesoExamenesPresencial) * 100:0.##}%, " +
                   $"asistencia mínima {AsistenciaMinima:0.##}% (penalización {PenalizacionAsistencia:0.##} pts) | " +
                   $"A distancia: exámenes {PesoExamenesDistancia * 100:0.##}% / prácticas {(1 - PesoExamenesDistancia) * 100:0.##}%";
        }
    }
}
