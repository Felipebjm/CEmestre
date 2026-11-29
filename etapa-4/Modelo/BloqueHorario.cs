namespace etapa_4.Modelo
{
    /// <summary>
    /// Un bloque de clase de un grupo, un dia con su hora de inicio y de fin.
    /// </summary>
    public class BloqueHorario
    {
        private readonly DiaSemana dia;
        private readonly TimeOnly horaInicio;
        private readonly TimeOnly horaFin;

        public BloqueHorario(DiaSemana dia, TimeOnly horaInicio, TimeOnly horaFin)
        {
            if (horaFin <= horaInicio)
            {
                throw new ArgumentException("La hora de fin debe ser mayor que la hora de inicio.");
            }

            this.dia = dia;
            this.horaInicio = horaInicio;
            this.horaFin = horaFin;
        }

        public DiaSemana Dia => dia;
        public TimeOnly HoraInicio => horaInicio;
        public TimeOnly HoraFin => horaFin;

        public override string ToString() => $"{dia} {horaInicio:HH\\:mm}-{horaFin:HH\\:mm}";
    }
}
