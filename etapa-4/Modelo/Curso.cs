using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace etapa_4.Modelo
{

    public class Curso
    {
        [JsonPropertyName("codigo")]
        public string Codigo { get; init; } = string.Empty;

        [JsonPropertyName("nombre")]
        public string Nombre { get; init; } = string.Empty;

        [JsonPropertyName("area")]
        public string Area { get; init; } = string.Empty;

        [JsonPropertyName("creditos")]
        public int Creditos { get; init; }

        [JsonPropertyName("semestre")]
        public int Semestre { get; init; }

        [JsonPropertyName("carreras")]
        public List<string> Carreras { get; init; } = new();

        [JsonPropertyName("grupos")]
        public List<Grupo> Grupos { get; init; } = new();

        [JsonPropertyName("requisitos")]
        public List<string> Requisitos { get; init; } = new();

        [JsonPropertyName("correquisitos")]
        public List<string> Correquisitos { get; init; } = new();

        [JsonPropertyName("tieneChoque")]
        public bool TieneChoque { get; init; }

        [JsonPropertyName("puedeMatricular")]
        public bool PuedeMatricular { get; init; }
    }
}
