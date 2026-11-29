using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace etapa_4.Modelo
{
    public class ResultadoProlog
    {
        /// Combinaciones evaluadas validas como rechazadas
        [JsonRequired]
        [JsonPropertyName("resultados")]
        public List<Combinacion> Resultados { get; init; } = new();
    }
}
