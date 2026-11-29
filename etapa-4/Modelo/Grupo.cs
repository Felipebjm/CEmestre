namespace etapa_4.Modelo
{
    /// <summary>
    /// Un grupo de un curso con los bloques de horario en los que se imparte.
    /// </summary>
    public class Grupo
    {
        private readonly int numero;
        private readonly List<BloqueHorario> bloques;

        public Grupo(int numero, IEnumerable<BloqueHorario> bloques)
        {
            if (numero <= 0)
            {
                throw new ArgumentException("El numero de grupo debe ser positivo.");
            }

            this.numero = numero;
            this.bloques = new List<BloqueHorario>(bloques);
        }

        public int Numero => numero;

        // Se devuelve como solo lectura para que nadie modifique los bloques desde afuera.
        public IReadOnlyList<BloqueHorario> Bloques => bloques.AsReadOnly();

        public override string ToString() => $"Grupo {numero}";
    }
}
