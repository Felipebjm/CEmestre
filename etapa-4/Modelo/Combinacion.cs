using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace etapa_4.Modelo
{
    public class Combinacion
    {
        [JsonRequired]
        [JsonPropertyName("id")]
        public int Id { get; init; }

        [JsonRequired]
        [JsonPropertyName("creditos_totales")]
        public int CreditosTotales { get; init; }

        [JsonRequired]
        [JsonPropertyName("cumple")]
        public bool Cumple { get; init; }

        [JsonRequired]
        [JsonPropertyName("pares")]
        public List<ParCursoGrupo> Pares { get; init; } = new();

        [JsonPropertyName("razon")]
        public string? Razon { get; init; }

        public override string ToString()
        {
            string estado = Cumple ? "Válida" : "Rechazada";

            return $"Combinación {Id} - {estado}";
        }
    }
}
