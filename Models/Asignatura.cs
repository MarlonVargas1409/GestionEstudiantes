namespace GestionEstudiantes.Models
{
    /// <summary>
    /// Asignatura impartida por el docente. Puede tener uno o más grupos.
    /// </summary>
    public class Asignatura
    {
        public string Codigo { get; private set; }
        public string Nombre { get; private set; }

        private readonly List<Grupo> _grupos = new();

        /// <summary>Grupos de la asignatura (solo lectura desde fuera).</summary>
        public IReadOnlyList<Grupo> Grupos => _grupos;

        public Asignatura(string codigo, string nombre)
        {
            Codigo = codigo.Trim().ToUpper();
            Nombre = nombre.Trim();
        }

        /// <summary>Crea un grupo nuevo validando que el código no exista.</summary>
        public OperationResult AgregarGrupo(string codigoGrupo)
        {
            if (string.IsNullOrWhiteSpace(codigoGrupo))
                return OperationResult.Fail("El código del grupo es obligatorio.");

            if (BuscarGrupo(codigoGrupo) != null)
                return OperationResult.Fail($"El grupo {codigoGrupo.ToUpper()} ya existe en {Nombre}.");

            var grupo = new Grupo(codigoGrupo);
            _grupos.Add(grupo);
            return OperationResult.Ok($"Grupo {grupo.Codigo} creado en {Nombre}.", grupo);
        }

        /// <summary>Busca un grupo por su código.</summary>
        public Grupo? BuscarGrupo(string codigoGrupo)
        {
            return _grupos.FirstOrDefault(g =>
                g.Codigo.Equals(codigoGrupo.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public override string ToString() => $"{Codigo} - {Nombre} ({_grupos.Count} grupos)";
    }
}
