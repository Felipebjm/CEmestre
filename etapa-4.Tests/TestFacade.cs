using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using etapa_4.Facade;
using etapa_4.Modelo;

namespace etapa_4.Tests
{
    [TestClass]
    public sealed class TestFacade
    {
        [TestMethod]
        public void Cargar_ArchivosCompatibles_VinculaConLosObjetosOriginalesDelCatalogo()
        {
            string rutaCatalogo = ObtenerRutaArchivo("catalogo_salido.json");
            string rutaResultados = ObtenerRutaArchivo("resultados.json");
            JsonObject resultados = JsonNode.Parse(File.ReadAllText(rutaResultados))!.AsObject();

            // El archivo completo contiene grupos ausentes en las combinaciones 5, 7, 9 y 16.
            // Se copian dos combinaciones reales compatibles: una válida y una rechazada.
            JsonObject valida = resultados["resultados"]!.AsArray()
                .Single(resultado => resultado!["id"]!.GetValue<int>() == 1)!.DeepClone().AsObject();
            JsonObject rechazada = resultados["resultados"]!.AsArray()
                .Single(resultado => resultado!["id"]!.GetValue<int>() == 2)!.DeepClone().AsObject();
            JsonArray esperadas = new JsonArray(valida, rechazada);
            string rutaTemporal = Path.GetTempFileName();

            try
            {
                File.WriteAllText(rutaTemporal, new JsonObject { ["resultados"] = esperadas }.ToJsonString());
                FacadeCarga fachada = new FacadeCarga();

                var datos = fachada.Cargar(rutaCatalogo, rutaTemporal);

                Assert.IsTrue(datos.Cursos.Count > 0, "La fachada debe cargar el catálogo.");
                Assert.AreEqual(2, datos.Combinaciones.Count, "Deben cargarse ambas combinaciones de prueba.");
                Assert.IsTrue(datos.Combinaciones.Single(combinacion => combinacion.Id == 1).Cumple);
                Assert.IsFalse(datos.Combinaciones.Single(combinacion => combinacion.Id == 2).Cumple);
                Assert.IsTrue(JsonNode.DeepEquals(esperadas, JsonSerializer.SerializeToNode(datos.Combinaciones)),
                    "La vinculación debe conservar los datos recibidos de Prolog.");

                foreach (Combinacion combinacion in datos.Combinaciones)
                {
                    Assert.IsTrue(combinacion.Pares.Count > 0, $"La combinación {combinacion.Id} debe contener pares.");

                    foreach (ParCursoGrupo par in combinacion.Pares)
                    {
                        Curso cursoOriginal = datos.Cursos.Single(curso => curso.Codigo == par.Curso);
                        Grupo grupoOriginal = cursoOriginal.Grupos.Single(grupo => grupo.NumeroGrupo == par.Grupo);
                        string contexto = $"Combinación {combinacion.Id}, curso {par.Curso}, grupo {par.Grupo}";

                        // AreSame comprueba identidad de referencia, no solo igualdad de valores.
                        Assert.AreSame(cursoOriginal, par.CursoDetalle, contexto);
                        Assert.AreSame(grupoOriginal, par.GrupoDetalle, contexto);
                    }
                }
            }
            finally
            {
                File.Delete(rutaTemporal);
            }
        }

        [TestMethod]
        public void Cargar_ResultadosRealesConGrupoAusente_LanzaExcepcionDescriptiva()
        {
            FacadeCarga fachada = new FacadeCarga();

            InvalidDataException error = Assert.ThrowsExactly<InvalidDataException>(() => fachada.Cargar(
                ObtenerRutaArchivo("catalogo_salido.json"), ObtenerRutaArchivo("resultados.json")));

            Assert.IsTrue(error.Message.Contains("CI3203", StringComparison.Ordinal));
            Assert.IsTrue(error.Message.Contains("grupo 2", StringComparison.Ordinal));
            Assert.IsTrue(error.Message.Contains("combinación 5", StringComparison.Ordinal));
        }

        private static string ObtenerRutaArchivo(string nombre)
        {
            string ruta = Path.Combine(AppContext.BaseDirectory, "TestData", nombre);
            Assert.IsTrue(File.Exists(ruta), $"No se encontró el archivo de prueba: {ruta}");
            return ruta;
        }
    }
}
