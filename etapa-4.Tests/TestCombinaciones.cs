using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using etapa_4.Adaptadores;
using etapa_4.Modelo;

namespace etapa_4.Tests
{
    [TestClass]
    public sealed class TestCombinaciones
    {
        [TestMethod]
        public void Cargar_ResultadosReales_DeserializaTodosLosDatos()
        {
            string ruta = ObtenerRutaResultados();
            using JsonDocument documento = JsonDocument.Parse(File.ReadAllText(ruta));
            JsonElement resultadosJson = documento.RootElement.GetProperty("resultados");
            ICargadorDatos<List<Combinacion>> adaptador = new AdaptadorProlog();

            List<Combinacion> combinaciones = adaptador.Cargar(ruta);

            Assert.IsTrue(combinaciones.Count > 0, "El archivo de prueba debe contener combinaciones.");
            Assert.AreEqual(resultadosJson.GetArrayLength(), combinaciones.Count);

            for (int i = 0; i < combinaciones.Count; i++)
            {
                Combinacion combinacion = combinaciones[i];
                JsonElement esperado = resultadosJson[i];
                string contexto = $"Combinación en posición {i}: {combinacion.Id}";

                Assert.AreEqual(esperado.GetProperty("id").GetInt32(), combinacion.Id, contexto);
                Assert.AreEqual(esperado.GetProperty("creditos_totales").GetInt32(), combinacion.CreditosTotales, contexto);
                Assert.AreEqual(esperado.GetProperty("cumple").GetBoolean(), combinacion.Cumple, contexto);
                Assert.AreEqual(esperado.GetProperty("razon").GetString(), combinacion.Razon, contexto);

                string estado = esperado.GetProperty("cumple").GetBoolean() ? "Válida" : "Rechazada";
                Assert.AreEqual($"Combinación {esperado.GetProperty("id").GetInt32()} - {estado}",
                    combinacion.ToString(), contexto);

                JsonElement paresJson = esperado.GetProperty("pares");
                Assert.AreEqual(paresJson.GetArrayLength(), combinacion.Pares.Count, contexto);

                for (int j = 0; j < combinacion.Pares.Count; j++)
                {
                    ParCursoGrupo par = combinacion.Pares[j];
                    string contextoPar = $"{contexto}, par en posición {j}";

                    Assert.AreEqual(paresJson[j].GetProperty("curso").GetString(), par.Curso, contextoPar);
                    Assert.AreEqual(paresJson[j].GetProperty("grupo").GetInt32(), par.Grupo, contextoPar);
                    // La vinculación corresponde a la fachada, no al parseo de Prolog.
                    Assert.IsNull(par.CursoDetalle, contextoPar);
                    Assert.IsNull(par.GrupoDetalle, contextoPar);
                }
            }
        }

        [TestMethod]
        public void Cargar_CombinacionesRechazadas_ConservaEstadoYMotivo()
        {
            string ruta = ObtenerRutaResultados();
            using JsonDocument documento = JsonDocument.Parse(File.ReadAllText(ruta));
            JsonElement[] rechazadasJson = documento.RootElement.GetProperty("resultados")
                .EnumerateArray().Where(resultado => !resultado.GetProperty("cumple").GetBoolean()).ToArray();
            ICargadorDatos<List<Combinacion>> adaptador = new AdaptadorProlog();

            List<Combinacion> combinaciones = adaptador.Cargar(ruta);

            Assert.IsTrue(rechazadasJson.Length > 0, "El archivo de prueba debe incluir combinaciones rechazadas.");
            Assert.AreEqual(rechazadasJson.Length, combinaciones.Count(combinacion => !combinacion.Cumple));

            foreach (JsonElement esperado in rechazadasJson)
            {
                int id = esperado.GetProperty("id").GetInt32();
                Combinacion combinacion = combinaciones.Single(resultado => resultado.Id == id);

                Assert.IsFalse(combinacion.Cumple, $"La combinación {id} debe seguir rechazada.");
                Assert.IsFalse(string.IsNullOrWhiteSpace(combinacion.Razon), $"La combinación {id} perdió su motivo de rechazo.");
                Assert.AreEqual(esperado.GetProperty("razon").GetString(), combinacion.Razon,
                    $"Se modificó el motivo de rechazo de la combinación {id}.");
                Assert.AreEqual($"Combinación {id} - Rechazada", combinacion.ToString());
            }
        }

        [TestMethod]
        public void Cargar_PropiedadObligatoriaAusente_LanzaJsonException()
        {
            JsonObject original = JsonNode.Parse(File.ReadAllText(ObtenerRutaResultados()))!.AsObject();
            ICargadorDatos<List<Combinacion>> adaptador = new AdaptadorProlog();
            string rutaTemporal = Path.GetTempFileName();

            try
            {
                // Se elimina una propiedad por vez para comprobar cada JsonRequired.
                foreach (string propiedad in new[] { "resultados", "id", "creditos_totales", "cumple", "pares", "curso", "grupo" })
                {
                    JsonObject incompleto = original.DeepClone().AsObject();
                    JsonObject combinacion = incompleto["resultados"]![0]!.AsObject();

                    if (propiedad == "resultados")
                        incompleto.Remove(propiedad);
                    else if (propiedad == "curso" || propiedad == "grupo")
                        combinacion["pares"]![0]!.AsObject().Remove(propiedad);
                    else
                        combinacion.Remove(propiedad);

                    File.WriteAllText(rutaTemporal, incompleto.ToJsonString());

                    JsonException error = Assert.ThrowsExactly<JsonException>(() => adaptador.Cargar(rutaTemporal));
                    Assert.IsTrue(error.Message.Contains(propiedad, StringComparison.Ordinal),
                        $"La excepción debe identificar la propiedad obligatoria '{propiedad}'.");
                }
            }
            finally
            {
                File.Delete(rutaTemporal);
            }
        }

        private static string ObtenerRutaResultados()
        {
            string ruta = Path.Combine(AppContext.BaseDirectory, "TestData", "resultados.json");
            Assert.IsTrue(File.Exists(ruta), $"No se encontró el archivo de prueba: {ruta}");
            return ruta;
        }
    }
}
