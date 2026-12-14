using System.Text;
using GestionEstudiantes.Models;
using GestionEstudiantes.Services;
using GestionEstudiantes.Utils;

namespace GestionEstudiantes
{
    /// <summary>
    /// Punto de entrada de la aplicación. Muestra el menú principal y
    /// captura los datos que el docente escribe desde el teclado.
    /// Toda la lógica se delega a GestionService.
    /// </summary>
    public static class Program
    {
        private static GestionService _servicio = null!;

        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            ConsoleHelper.MostrarTitulo("Gestión de estudiantes por asignatura");
            string nombre = ConsoleHelper.LeerTexto("Nombre del docente");
            string apellido = ConsoleHelper.LeerTexto("Apellido del docente");
            _servicio = new GestionService(new Docente(nombre, apellido));
            ConfigurarReglas();

            bool salir = false;
            while (!salir)
            {
                MostrarMenu();
                int opcion = ConsoleHelper.LeerEntero("Seleccione una opción", 0, 7);

                switch (opcion)
                {
                    case 1: RegistrarAsignatura(); break;
                    case 2: CrearGrupo(); break;
                    case 3: AgregarEstudiante(); break;
                    case 4: RegistrarCalificacion(); break;
                    case 5: MostrarListado(); break;
                    case 6: MostrarPorcentajeAprobados(); break;
                    case 7: MostrarEstructura(); break;
                    case 0: salir = true; break;
                }

                if (!salir)
                    ConsoleHelper.Pausa();
            }

            Console.WriteLine("¡Hasta luego!");
        }

        private static void MostrarMenu()
        {
            ConsoleHelper.MostrarTitulo("Menú principal");
            Console.WriteLine(_servicio.Docente.MostrarDatos());
            Console.WriteLine("Reglas: " + ConfiguracionEvaluacion.Resumen());
            Console.WriteLine("1. Registrar asignatura");
            Console.WriteLine("2. Crear grupo en una asignatura");
            Console.WriteLine("3. Agregar estudiante a un grupo");
            Console.WriteLine("4. Registrar calificación (examen / práctica)");
            Console.WriteLine("5. Mostrar listado de calificaciones por grupo");
            Console.WriteLine("6. Calcular porcentaje de aprobados por grupo");
            Console.WriteLine("7. Ver asignaturas y grupos");
            Console.WriteLine("0. Salir");
        }

        // ------------------------------------------------------------------
        // Opciones del menú
        // ------------------------------------------------------------------

        /// <summary>
        /// El docente define las reglas de cálculo de la nota final.
        /// </summary>
        private static void ConfigurarReglas()
        {
            ConsoleHelper.MostrarTitulo("Reglas de evaluación");
            Console.WriteLine($"Nota mínima para aprobar: {Estudiante.NotaAprobatoria}");
            double presencial = ConsoleHelper.LeerDecimal("Presencial - porcentaje de la nota que valen los exámenes (0-100)", 0, 100);
            double asistencia = ConsoleHelper.LeerDecimal("Presencial - asistencia mínima requerida (0-100)", 0, 100);
            double penalizacion = ConsoleHelper.LeerDecimal("Presencial - puntos a restar si no cumple la asistencia (0-100)", 0, Evaluacion.NotaMaxima);
            double distancia = ConsoleHelper.LeerDecimal("A distancia - porcentaje de la nota que valen los exámenes (0-100)", 0, 100);

            ConsoleHelper.MostrarResultado(
                ConfiguracionEvaluacion.Configurar(presencial, distancia, asistencia, penalizacion));
        }

        private static void RegistrarAsignatura()
        {
            ConsoleHelper.MostrarTitulo("Registrar asignatura");
            string codigo = ConsoleHelper.LeerTexto("Código");
            string nombre = ConsoleHelper.LeerTexto("Nombre");
            ConsoleHelper.MostrarResultado(_servicio.RegistrarAsignatura(codigo, nombre));
        }

        private static void CrearGrupo()
        {
            ConsoleHelper.MostrarTitulo("Crear grupo");
            if (!HayAsignaturas()) return;

            MostrarEstructura();
            string asignatura = ConsoleHelper.LeerTexto("Código de la asignatura");
            string grupo = ConsoleHelper.LeerTexto("Código del grupo");
            ConsoleHelper.MostrarResultado(_servicio.CrearGrupo(asignatura, grupo));
        }

        private static void AgregarEstudiante()
        {
            ConsoleHelper.MostrarTitulo("Agregar estudiantes");
            var seleccion = SeleccionarGrupo();
            if (seleccion == null) return;
            var (asignatura, grupo) = seleccion.Value;

            // Permite ingresar varios estudiantes seguidos (la lista del cuatrimestre).
            int cantidad = ConsoleHelper.LeerEntero("¿Cuántos estudiantes desea agregar?", 1, 100);
            for (int i = 1; i <= cantidad; i++)
            {
                Console.WriteLine($"\n-- Estudiante {i} de {cantidad} --");
                string matricula = ConsoleHelper.LeerTexto("Matrícula");
                string nombre = ConsoleHelper.LeerTexto("Nombre");
                string apellido = ConsoleHelper.LeerTexto("Apellido");
                int tipo = ConsoleHelper.LeerEntero("Modalidad (1 = Presencial, 2 = A distancia)", 1, 2);

                // Se crea el tipo concreto, pero se trata como Estudiante (polimorfismo).
                Estudiante estudiante;
                if (tipo == 1)
                {
                    double asistencia = ConsoleHelper.LeerDecimal("Porcentaje de asistencia (0-100)", 0, 100);
                    estudiante = new EstudiantePresencial(matricula, nombre, apellido, asistencia);
                }
                else
                {
                    string plataforma = ConsoleHelper.LeerTexto("Plataforma virtual");
                    estudiante = new EstudianteDistancia(matricula, nombre, apellido, plataforma);
                }

                ConsoleHelper.MostrarResultado(_servicio.AgregarEstudiante(asignatura, grupo, estudiante));
            }
        }

        private static void RegistrarCalificacion()
        {
            ConsoleHelper.MostrarTitulo("Registrar calificación");
            var seleccion = SeleccionarGrupo();
            if (seleccion == null) return;
            var (asignatura, grupo) = seleccion.Value;

            var g = (Grupo)_servicio.ObtenerGrupo(asignatura, grupo).Data!;
            if (g.Estudiantes.Count == 0)
            {
                ConsoleHelper.MostrarError($"El grupo {g.Codigo} no tiene estudiantes.");
                return;
            }

            Console.WriteLine("Estudiantes del grupo:");
            foreach (var e in g.Estudiantes)
                Console.WriteLine($"  {e.MostrarDatos()}");

            string matricula = ConsoleHelper.LeerTexto("Matrícula del estudiante");
            int tipo = ConsoleHelper.LeerEntero("Tipo (1 = Examen, 2 = Práctica)", 1, 2);
            string descripcion = ConsoleHelper.LeerTexto("Descripción");
            double nota = ConsoleHelper.LeerDecimal("Nota (0-100)", Evaluacion.NotaMinima, Evaluacion.NotaMaxima);

            Evaluacion evaluacion = tipo == 1
                ? new Examen(descripcion, nota)
                : new Practica(descripcion, nota);

            ConsoleHelper.MostrarResultado(_servicio.RegistrarCalificacion(asignatura, grupo, matricula, evaluacion));
        }

        private static void MostrarListado()
        {
            ConsoleHelper.MostrarTitulo("Listado de calificaciones");
            var seleccion = SeleccionarGrupo();
            if (seleccion == null) return;
            var (asignatura, grupo) = seleccion.Value;

            var resultado = _servicio.GenerarListadoCalificaciones(asignatura, grupo);
            if (resultado.Success)
                Console.WriteLine("\n" + resultado.Data);
            else
                ConsoleHelper.MostrarResultado(resultado);
        }

        private static void MostrarPorcentajeAprobados()
        {
            ConsoleHelper.MostrarTitulo("Porcentaje de aprobados");
            var seleccion = SeleccionarGrupo();
            if (seleccion == null) return;
            var (asignatura, grupo) = seleccion.Value;

            var resultado = _servicio.CalcularPorcentajeAprobados(asignatura, grupo);
            ConsoleHelper.MostrarResultado(resultado);
            if (resultado.Success)
            {
                dynamic datos = resultado.Data!;
                Console.WriteLine($"  Total de estudiantes: {datos.Total}");
                Console.WriteLine($"  Aprobados (≥ {Estudiante.NotaAprobatoria}): {datos.Aprobados}");
                Console.WriteLine($"  Reprobados: {datos.Reprobados}");
            }
        }

        private static void MostrarEstructura()
        {
            if (!HayAsignaturas()) return;

            Console.WriteLine("Asignaturas registradas:");
            foreach (var asignatura in _servicio.Docente.Asignaturas)
            {
                Console.WriteLine($"  {asignatura}");
                foreach (var grupo in asignatura.Grupos)
                    Console.WriteLine($"     - {grupo}");
            }
        }

        // ------------------------------------------------------------------
        // Auxiliares
        // ------------------------------------------------------------------

        private static bool HayAsignaturas()
        {
            if (_servicio.Docente.Asignaturas.Count > 0)
                return true;

            ConsoleHelper.MostrarError("No hay asignaturas registradas. Registre una primero (opción 1).");
            return false;
        }

        /// <summary>
        /// Pide al usuario la asignatura y el grupo, y verifica que existan.
        /// Devuelve null si la selección no es válida.
        /// </summary>
        private static (string Asignatura, string Grupo)? SeleccionarGrupo()
        {
            if (!HayAsignaturas()) return null;

            MostrarEstructura();
            string asignatura = ConsoleHelper.LeerTexto("Código de la asignatura");
            string grupo = ConsoleHelper.LeerTexto("Código del grupo");

            var resultado = _servicio.ObtenerGrupo(asignatura, grupo);
            if (!resultado.Success)
            {
                ConsoleHelper.MostrarResultado(resultado);
                return null;
            }

            return (asignatura, grupo);
        }
    }
}
