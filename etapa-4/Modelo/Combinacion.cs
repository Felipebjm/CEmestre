namespace etapa_4.Modelo
{
    /// <summary>
    /// Una combinacion de horario evaluada por la etapa 3, con sus selecciones,
    /// si cumple las reglas y la razon de rechazo cuando no cumple.
    /// </summary>
    public class Combinacion
    {
        private readonly int id;
        private readonly bool cumple;
        private readonly string? razon;
        private readonly int creditosTotales;
        private readonly List<Seleccion> selecciones;

        public Combinacion(int id, bool cumple, string? razon, int creditosTotales,
                           IEnumerable<Seleccion> selecciones)
        {
            if (!cumple && string.IsNullOrWhiteSpace(razon))
            {
                throw new ArgumentException("Una combinacion rechazada debe tener una razon.");
            }

            this.id = id;
            this.cumple = cumple;
            this.razon = cumple ? null : razon;
            this.creditosTotales = creditosTotales;
            this.selecciones = new List<Seleccion>(selecciones);
        }

        public int Id => id;
        public bool Cumple => cumple;
        public string? Razon => razon;
        public int CreditosTotales => creditosTotales;
        public IReadOnlyList<Seleccion> Selecciones => selecciones.AsReadOnly();

        // Todos los bloques de todos los cursos de la combinacion, util para
        // pintar el horario y para los criterios de orden.
        public IEnumerable<BloqueHorario> TodosLosBloques =>
            selecciones.SelectMany(s => s.Grupo.Bloques);

        public override string ToString()
        {
            string estado = cumple ? "Cumple" : $"Rechazada ({razon})";
            return $"Combinacion {id}, {creditosTotales} creditos, {estado}";
        }
    }
}
