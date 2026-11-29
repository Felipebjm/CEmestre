namespace etapa_4.Modelo
{
    /// <summary>
    /// Un curso junto con el grupo escogido en una combinacion.
    /// </summary>
    public class Seleccion
    {
        private readonly Curso curso;
        private readonly Grupo grupo;

        public Seleccion(Curso curso, Grupo grupo)
        {
            this.curso = curso ?? throw new ArgumentNullException(nameof(curso));
            this.grupo = grupo ?? throw new ArgumentNullException(nameof(grupo));
        }

        public Curso Curso => curso;
        public Grupo Grupo => grupo;

        public override string ToString() => $"{curso.Codigo} grupo {grupo.Numero}";
    }
}
