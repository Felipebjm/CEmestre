using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace etapa_4.Modelo
{
    /// <summary>
    /// Grupo de un curso y sus bloques de horario.
    /// Su número lo identifica dentro del curso al que pertenece.
    /// </summary>
    public class Grupo
    {
        [JsonPropertyName("numeroGrupo")]
        public int NumeroGrupo { get; init; }

        [JsonPropertyName("horario")]
        public List<Horario> Horario { get; init; } = new();
    }
}
