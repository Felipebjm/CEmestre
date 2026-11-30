using etapa_4.Modelo;

namespace etapa_4.Vista
{
    /// <summary>
    /// Celda donde empieza un bloque en la tabla del horario y cuantas filas ocupa.
    /// </summary>
    public readonly record struct UbicacionBloque(int Columna, int Fila, int CantidadFilas);

    /// <summary>
    /// Calcula en que celdas de la tabla semanal va cada bloque de horario.
    /// La tabla va de 7:00 a 22:00 en filas de media hora, porque las clases del TEC
    /// empiezan a las y media (7:30, 9:30) y con filas de una hora dos clases seguidas
    /// caerian en la misma celda.
    /// </summary>
    public static class UbicadorHorario
    {
        public static readonly TimeSpan HoraInicioTabla = new TimeSpan(7, 0, 0);
        public static readonly TimeSpan HoraFinTabla = new TimeSpan(22, 0, 0);
        public const int MinutosPorFila = 30;

        // La fila 0 es el encabezado con los dias.
        public const int PrimeraFilaDeHoras = 1;

        public static int CantidadFilas =>
            (int)((HoraFinTabla - HoraInicioTabla).TotalMinutes / MinutosPorFila);

        /// <summary>Columna de la tabla para un dia, la columna 0 es la de las horas.</summary>
        public static int? ColumnaDelDia(string dia)
        {
            return dia.Trim().ToUpperInvariant() switch
            {
                "LUN" => 1,
                "MAR" => 2,
                "MIE" or "MIÉ" => 3,
                "JUE" => 4,
                "VIE" => 5,
                "SAB" or "SÁB" => 6,
                _ => null
            };
        }

        /// <summary>
        /// Devuelve la ubicacion de un bloque, o null si el dia no existe en la tabla
        /// o si el bloque queda fuera del rango de 7:00 a 22:00.
        /// </summary>
        public static UbicacionBloque? Ubicar(Horario horario)
        {
            int? columna = ColumnaDelDia(horario.Dia);
            if (columna is null)
            {
                return null;
            }

            double minutosInicio = (horario.HoraInicio - HoraInicioTabla).TotalMinutes;
            double minutosFin = (horario.HoraFin - HoraInicioTabla).TotalMinutes;

            // Un bloque de 7:30 a 9:20 ocupa de la fila de 7:30 hasta la de 9:00, incluida.
            int primera = Math.Max(0, (int)Math.Floor(minutosInicio / MinutosPorFila));
            int ultima = Math.Min(CantidadFilas, (int)Math.Ceiling(minutosFin / MinutosPorFila));

            if (ultima <= primera)
            {
                return null;
            }

            return new UbicacionBloque(columna.Value, PrimeraFilaDeHoras + primera, ultima - primera);
        }
    }
}
