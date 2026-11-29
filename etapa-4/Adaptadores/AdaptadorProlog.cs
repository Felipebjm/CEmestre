using System;
using System.Text.Json;
using etapa_4.Modelo;

namespace etapa_4.Adaptadores
{
    /// <summary>
    /// Adapta el documento de Prolog a una lista de combinaciones evaluadas
    /// Conserva los créditos, el cumplimiento y la razón recibidos
    /// </summary>
    public class AdaptadorProlog : ICargadorDatos<List<Combinacion>>
    {
        public List<Combinacion> Cargar(string rutaArchivo)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(rutaArchivo);

            string json = File.ReadAllText(rutaArchivo);
            ResultadoProlog? documento = JsonSerializer.Deserialize<ResultadoProlog>(json,
                new JsonSerializerOptions { RespectNullableAnnotations = true });

            if (documento?.Resultados == null)
                throw new JsonException("El archivo debe contener un objeto con una lista 'resultados' no nula.");

            if (documento.Resultados.Any(combinacion => combinacion is null))
                throw new JsonException("La lista 'resultados' no puede contener combinaciones nulas.");

            return documento.Resultados;
        }
    }
}
