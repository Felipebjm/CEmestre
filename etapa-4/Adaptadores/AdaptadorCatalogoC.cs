using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using etapa_4.Modelo;

namespace etapa_4.Adaptadores
{
    /// <summary>
    /// Adapta el documento catalogo de C a una lista de cursos.
    /// </summary>
    public class AdaptadorCatalogoC : ICargadorDatos<List<Curso>>
    {
        public List<Curso> Cargar(string rutaArchivo)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(rutaArchivo);

            string json = File.ReadAllText(rutaArchivo);
            DocumentoCatalogo? documento = JsonSerializer.Deserialize<DocumentoCatalogo>(json,
                new JsonSerializerOptions { RespectNullableAnnotations = true });

            if (documento?.Catalogo == null)
                throw new JsonException("El archivo debe contener un objeto con una lista 'catalogo' no nula.");

            if (documento.Catalogo.Any(curso => curso is null))
                throw new JsonException("La lista 'catalogo' no puede contener cursos nulos.");

            foreach (Curso curso in documento.Catalogo)
            {
                foreach (Grupo grupo in curso.Grupos)
                {
                    if (grupo is null)
                        throw new JsonException($"El curso '{curso.Codigo}' contiene un grupo nulo.");

                    foreach (Horario horario in grupo.Horario)
                    {
                        if (horario is null)
                            throw new JsonException($"El curso '{curso.Codigo}', grupo {grupo.NumeroGrupo}, contiene un horario nulo.");

                        try
                        {
                            horario.ValidarHoras();
                        }
                        catch (FormatException ex)
                        {
                            throw new FormatException(
                                $"Horario inválido en el curso '{curso.Codigo}', grupo {grupo.NumeroGrupo}, día '{horario.Dia}': {ex.Message}", ex);
                        }
                    }
                }
            }

            return documento.Catalogo;
        }
        private sealed class DocumentoCatalogo
        {
            [JsonRequired]
            [JsonPropertyName("catalogo")]
            public List<Curso>? Catalogo { get; init; }
        }
    }
}
