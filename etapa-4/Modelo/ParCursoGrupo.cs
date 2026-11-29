using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace etapa_4.Modelo
{
    /// Referencia a un curso y al grupo seleccionado en una combinación
    public class ParCursoGrupo
    {
        [JsonRequired]
        [JsonPropertyName("curso")]
        public string Curso { get; init; } = string.Empty;

        [JsonRequired]
        [JsonPropertyName("grupo")]
        public int Grupo { get; init; }

        [JsonIgnore]
        public Curso? CursoDetalle { get; private set; }

        [JsonIgnore]
        public Grupo? GrupoDetalle { get; private set; }

        //Establece las referencias a los objetos del catálogo
        public void Vincular(Curso curso, Grupo grupo)
        {
            ArgumentNullException.ThrowIfNull(curso);
            ArgumentNullException.ThrowIfNull(grupo);

            if (curso.Codigo != Curso)
                throw new ArgumentException(
                    $"El curso '{curso.Codigo}' no corresponde al código '{Curso}' del par.", nameof(curso));

            if (grupo.NumeroGrupo != Grupo)
                throw new ArgumentException(
                    $"El grupo {grupo.NumeroGrupo} no corresponde al grupo {Grupo} del par del curso '{Curso}'.", nameof(grupo));

            CursoDetalle = curso;
            GrupoDetalle = grupo;
        }
    }
}
