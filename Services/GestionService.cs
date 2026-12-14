using System.Text;
using GestionEstudiantes.Models;

namespace GestionEstudiantes.Services
{
    /// <summary>
    /// Capa de servicio: contiene la lógica del negocio y actúa como
    /// intermediario entre la interfaz de consola (Program) y los modelos.
    /// Todas las operaciones devuelven un OperationResult, de modo que la
    /// interfaz solo debe mostrar el mensaje y, si aplica, usar Data.
    /// Toda la información se guarda en memoria (no hay base de datos).
    /// </summary>
    public class GestionService
    {
        public Docente Docente { get; }

        public GestionService(Docente docente)
        {
            Docente = docente;
        }

        // ------------------------------------------------------------------
        // Asignaturas y grupos
        // ------------------------------------------------------------------

        public OperationResult RegistrarAsignatura(string codigo, string nombre)
        {
            return Docente.AgregarAsignatura(codigo, nombre);
        }

        public OperationResult CrearGrupo(string codigoAsignatura, string codigoGrupo)
        {
            var asignatura = Docente.BuscarAsignatura(codigoAsignatura);
            if (asignatura == null)
                return OperationResult.Fail($"No existe la asignatura {codigoAsignatura.ToUpper()}.");

            return asignatura.AgregarGrupo(codigoGrupo);
        }

        /// <summary>Localiza un grupo dentro de una asignatura. Data = Grupo.</summary>
        public OperationResult ObtenerGrupo(string codigoAsignatura, string codigoGrupo)
        {
            var asignatura = Docente.BuscarAsignatura(codigoAsignatura);
            if (asignatura == null)
                return OperationResult.Fail($"No existe la asignatura {codigoAsignatura.ToUpper()}.");

            var grupo = asignatura.BuscarGrupo(codigoGrupo);
            if (grupo == null)
                return OperationResult.Fail($"No existe el grupo {codigoGrupo.ToUpper()} en {asignatura.Nombre}.");

            return OperationResult.Ok("Grupo encontrado.", grupo);
        }

        // ------------------------------------------------------------------
        // Estudiantes y calificaciones
        // ------------------------------------------------------------------

        public OperationResult AgregarEstudiante(string codigoAsignatura, string codigoGrupo, Estudiante estudiante)
        {
            var resultado = ObtenerGrupo(codigoAsignatura, codigoGrupo);
            if (!resultado.Success)
                return resultado;

            var grupo = (Grupo)resultado.Data!;
            return grupo.AgregarEstudiante(estudiante);
        }

        public OperationResult RegistrarCalificacion(string codigoAsignatura, string codigoGrupo,
                                                     string matricula, Evaluacion evaluacion)
        {
            var resultado = ObtenerGrupo(codigoAsignatura, codigoGrupo);
            if (!resultado.Success)
                return resultado;

            var grupo = (Grupo)resultado.Data!;
            var estudiante = grupo.BuscarEstudiante(matricula);
            if (estudiante == null)
                return OperationResult.Fail($"No existe un estudiante con matrícula {matricula.ToUpper()} en el grupo {grupo.Codigo}.");

            return estudiante.AgregarEvaluacion(evaluacion);
        }

        // ------------------------------------------------------------------
        // Reportes
        // ------------------------------------------------------------------

        /// <summary>Genera el listado de calificaciones de un grupo. Data = texto del reporte.</summary>
        public OperationResult GenerarListadoCalificaciones(string codigoAsignatura, string codigoGrupo)
        {
            var resultado = ObtenerGrupo(codigoAsignatura, codigoGrupo);
            if (!resultado.Success)
                return resultado;

            var grupo = (Grupo)resultado.Data!;
            if (grupo.Estudiantes.Count == 0)
                return OperationResult.Fail($"El grupo {grupo.Codigo} no tiene estudiantes.");

            var asignatura = Docente.BuscarAsignatura(codigoAsignatura)!;
            var sb = new StringBuilder();
            sb.AppendLine($"LISTADO DE CALIFICACIONES - {asignatura.Nombre} ({asignatura.Codigo}) - Grupo {grupo.Codigo}");
            sb.AppendLine($"Docente: {Docente.NombreCompleto}");
            sb.AppendLine(new string('-', 110));
            sb.AppendLine($"{"Matrícula",-12} {"Nombre",-28} {"Modalidad",-12} {"",-14} {"Exámenes",9} {"Prácticas",9} {"Final",8}  Estado");
            sb.AppendLine(new string('-', 110));

            // Polimorfismo: cada estudiante (presencial o a distancia) muestra
            // sus datos y calcula su nota final según su propia implementación.
            foreach (var estudiante in grupo.Estudiantes.OrderBy(e => e.Apellido))
            {
                sb.AppendLine(estudiante.MostrarCalificaciones());

                foreach (var evaluacion in estudiante.Evaluaciones)
                    sb.AppendLine($"      · {evaluacion}");
            }

            sb.AppendLine(new string('-', 110));
            var porcentaje = grupo.CalcularPorcentajeAprobados();
            if (porcentaje.Success)
            {
                dynamic d = porcentaje.Data!;
                sb.AppendLine($"Aprobados: {d.Aprobados}/{d.Total} ({d.Porcentaje:0.##}%)");
            }

            return OperationResult.Ok("Listado generado correctamente.", sb.ToString());
        }

        public OperationResult CalcularPorcentajeAprobados(string codigoAsignatura, string codigoGrupo)
        {
            var resultado = ObtenerGrupo(codigoAsignatura, codigoGrupo);
            if (!resultado.Success)
                return resultado;

            var grupo = (Grupo)resultado.Data!;
            return grupo.CalcularPorcentajeAprobados();
        }
    }
}
