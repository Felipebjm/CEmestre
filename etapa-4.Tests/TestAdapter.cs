using System;
using System.Collections.Generic;
using etapa_4.Adaptadores;
using etapa_4.Modelo;

namespace etapa_4.Tests
{
    [TestClass]
    public sealed class TestAdapter
    {
        [TestMethod]
        public void Cargar_AmbosAdaptadores_SeUtilizanMedianteElContratoGenerico()
        {
            string rutaCatalogo = Path.Combine(AppContext.BaseDirectory, "TestData", "catalogo_salido.json");
            string rutaResultados = Path.Combine(AppContext.BaseDirectory, "TestData", "resultados.json");
            Assert.IsTrue(File.Exists(rutaCatalogo), $"No se encontró el catálogo de prueba: {rutaCatalogo}");
            Assert.IsTrue(File.Exists(rutaResultados), $"No se encontró el archivo de resultados: {rutaResultados}");

            // Solo la preparación conoce las implementaciones concretas.
            ICargadorDatos<List<Curso>> cargadorCatalogo = new AdaptadorCatalogoC();
            ICargadorDatos<List<Combinacion>> cargadorProlog = new AdaptadorProlog();

            // El mismo cliente utiliza el contrato, independientemente del formato externo.
            List<Curso> cursos = CargarDatos(cargadorCatalogo, rutaCatalogo);
            List<Combinacion> combinaciones = CargarDatos(cargadorProlog, rutaResultados);

            Assert.IsNotNull(cursos);
            Assert.IsNotNull(combinaciones);
            Assert.IsTrue(cursos.Count > 0, "El adaptador de C debe entregar los cursos del catálogo.");
            Assert.IsTrue(combinaciones.Count > 0, "El adaptador de Prolog debe entregar las combinaciones.");

            Assert.IsTrue(cursos.Any(curso => curso.Codigo == "MA0101" && curso.Grupos.Count > 0),
                "El cliente debe recibir objetos Curso con sus grupos.");
            Assert.IsTrue(combinaciones.Any(combinacion => combinacion.Id == 1 &&
                combinacion.Pares.Any(par => par.Curso == "CI0202" && par.Grupo == 1)),
                "El cliente debe recibir objetos Combinacion con sus pares curso/grupo.");
        }

        // Este cliente no depende de adaptadores concretos ni conoce la estructura del JSON.
        private static T CargarDatos<T>(ICargadorDatos<T> cargador, string rutaArchivo)
        {
            return cargador.Cargar(rutaArchivo);
        }
    }
}
