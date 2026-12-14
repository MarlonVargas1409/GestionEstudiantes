namespace GestionEstudiantes.Models
{
    /// <summary>
    /// Clase base abstracta para cualquier evaluación (examen o práctica).
    /// Contiene la descripción y la nota obtenida (0 - 100).
    /// </summary>
    public abstract class Evaluacion
    {
        public const double NotaMinima = 0;
        public const double NotaMaxima = 100;

        public string Descripcion { get; private set; }
        public double Nota { get; private set; }

        /// <summary>Nombre del tipo de evaluación (lo define cada clase derivada).</summary>
        public abstract string Tipo { get; }

        protected Evaluacion(string descripcion, double nota)
        {
            Descripcion = descripcion.Trim();
            Nota = nota;
        }

        /// <summary>Valida que una nota esté dentro del rango permitido.</summary>
        public static bool EsNotaValida(double nota) => nota >= NotaMinima && nota <= NotaMaxima;

        public override string ToString() => $"{Tipo} - {Descripcion}: {Nota:0.##}";
    }

    /// <summary>Evaluación de tipo examen.</summary>
    public class Examen : Evaluacion
    {
        public Examen(string descripcion, double nota) : base(descripcion, nota) { }

        public override string Tipo => "Examen";
    }

    /// <summary>Evaluación de tipo práctica.</summary>
    public class Practica : Evaluacion
    {
        public Practica(string descripcion, double nota) : base(descripcion, nota) { }

        public override string Tipo => "Práctica";
    }
}
