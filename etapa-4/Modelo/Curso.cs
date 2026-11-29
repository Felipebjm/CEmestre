namespace etapa_4.Modelo
{
    /// <summary>
    /// Un curso del catalogo con su codigo, nombre y creditos.
    /// </summary>
    public class Curso
    {
        private readonly string codigo;
        private readonly string nombre;
        private readonly int creditos;

        public Curso(string codigo, string nombre, int creditos)
        {
            if (string.IsNullOrWhiteSpace(codigo))
            {
                throw new ArgumentException("El codigo del curso no puede estar vacio.");
            }
            if (creditos < 0)
            {
                throw new ArgumentException("Los creditos no pueden ser negativos.");
            }

            this.codigo = codigo;
            this.nombre = nombre;
            this.creditos = creditos;
        }

        public string Codigo => codigo;
        public string Nombre => nombre;
        public int Creditos => creditos;

        public override string ToString() => $"{codigo} {nombre}";
    }
}
