using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json.Serialization;

namespace etapa_4.Modelo
{
    public class Horario
    {
        /// Abreviatura del dia: LUN, MAR, MIE, JUE, VIE o SAB
        [JsonRequired]
        [JsonPropertyName("dia")]
        public string Dia { get; init; } = string.Empty;

        ///Hora de inicio en formato HH:mm
        [JsonRequired]
        [JsonPropertyName("inicio")]
        public string Inicio { get; init; } = string.Empty;

        /// Hora de fin en formato HH:mm
        [JsonRequired]
        [JsonPropertyName("fin")]
        public string Fin { get; init; } = string.Empty;

        [JsonIgnore]
        public TimeSpan HoraInicio => ConvertirHora(Inicio, "inicio");

        [JsonIgnore]
        public TimeSpan HoraFin => ConvertirHora(Fin, "fin");

        /// <summary>Comprueba el formato de ambas horas sin evaluar reglas académicas.</summary>
        public void ValidarHoras()
        {
            _ = HoraInicio;
            _ = HoraFin;
        }

        private static TimeSpan ConvertirHora(string hora, string campo)
        {
            if (!TimeSpan.TryParseExact(hora, @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan valor)
                || valor < TimeSpan.Zero || valor >= TimeSpan.FromDays(1))
            {
                throw new FormatException(
                    $"La hora de '{campo}' ('{hora}') debe tener formato HH:mm y estar entre 00:00 y 23:59.");
            }

            return valor;
        }
    }
}
