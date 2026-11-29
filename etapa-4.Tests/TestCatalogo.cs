namespace etapa_4.Tests
{
    using System.Globalization;
    using System.Text.Json;
    using etapa_4.Adaptadores;
    using etapa_4.Modelo;

    [TestClass]
    public sealed class TestCatalogo
    {
        [TestMethod]
        public void Cargar_CatalogoVacio_DevuelveListaVacia()
        {
            string ruta = Path.GetTempFileName();
            try
            {
                File.WriteAllText(ruta, "{\"catalogo\":[]}");
                ICargadorDatos<List<Curso>> adaptador = new AdaptadorCatalogoC();

                List<Curso> cursos = adaptador.Cargar(ruta);

                Assert.IsNotNull(cursos);
                Assert.AreEqual(0, cursos.Count, "Un catálogo vacío debe producir una lista vacía.");
            }
            finally
            {
                File.Delete(ruta);
            }
        }

        [TestMethod]
        [DataRow("null")]
        [DataRow("{\"catalogo\":null}")]
        [DataRow("{\"catalogo\":[null]}")]
        [DataRow("{\"catalogo\":[{\"codigo\":\"CE1101\",\"grupos\":[null]}]}")]
        [DataRow("{\"catalogo\":[{\"codigo\":\"CE1101\",\"grupos\":[{\"numeroGrupo\":1,\"horario\":[null]}]}]}")]
        public void Cargar_ElementosNulos_LanzaJsonException(string json)
        {
            string ruta = Path.GetTempFileName();
            try
            {
                File.WriteAllText(ruta, json);
                ICargadorDatos<List<Curso>> adaptador = new AdaptadorCatalogoC();

                Assert.ThrowsExactly<JsonException>(() => adaptador.Cargar(ruta));
            }
            finally
            {
                File.Delete(ruta);
            }
        }

        [TestMethod]
        public void Cargar_CatalogoReal_ConservaTodosLosCursosGruposYHorarios()
        {
            // Arrange: el proyecto copia el archivo real a la salida de pruebas
            string ruta = Path.Combine(AppContext.BaseDirectory, "TestData", "catalogo_salido.json");
            Assert.IsTrue(File.Exists(ruta), $"No se encontró el catálogo de prueba: {ruta}");

            using JsonDocument documento = JsonDocument.Parse(File.ReadAllText(ruta));
            JsonElement catalogoJson = documento.RootElement.GetProperty("catalogo");
            ICargadorDatos<List<Curso>> adaptador = new AdaptadorCatalogoC();

            // Act: se ejecuta el adaptador real incluida la validación de horas
            List<Curso> cursos = adaptador.Cargar(ruta);

            // Assert: se compara cada propiedad con el JSON leido independientemente.
            Assert.IsTrue(cursos.Count > 0, "El catálogo de prueba no debe estar vacío.");
            Assert.AreEqual(catalogoJson.GetArrayLength(), cursos.Count, "Cantidad de cursos incorrecta.");

            for (int i = 0; i < cursos.Count; i++)
            {
                Curso curso = cursos[i];
                JsonElement esperado = catalogoJson[i];
                string contexto = $"Curso en posición {i}: {curso.Codigo}";

                Assert.AreEqual(esperado.GetProperty("codigo").GetString(), curso.Codigo, contexto);
                Assert.AreEqual(esperado.GetProperty("nombre").GetString(), curso.Nombre, contexto);
                Assert.AreEqual(esperado.GetProperty("area").GetString(), curso.Area, contexto);
                Assert.AreEqual(esperado.GetProperty("creditos").GetInt32(), curso.Creditos, contexto);
                Assert.AreEqual(esperado.GetProperty("semestre").GetInt32(), curso.Semestre, contexto);
                Assert.AreEqual(esperado.GetProperty("tieneChoque").GetBoolean(), curso.TieneChoque, contexto);
                Assert.AreEqual(esperado.GetProperty("puedeMatricular").GetBoolean(), curso.PuedeMatricular, contexto);

                CollectionAssert.AreEqual(
                    esperado.GetProperty("carreras").EnumerateArray().Select(valor => valor.GetString()).ToArray(),
                    curso.Carreras.ToArray(), contexto);
                CollectionAssert.AreEqual(
                    esperado.GetProperty("requisitos").EnumerateArray().Select(valor => valor.GetString()).ToArray(),
                    curso.Requisitos.ToArray(), contexto);
                CollectionAssert.AreEqual(
                    esperado.GetProperty("correquisitos").EnumerateArray().Select(valor => valor.GetString()).ToArray(),
                    curso.Correquisitos.ToArray(), contexto);

                JsonElement gruposJson = esperado.GetProperty("grupos");
                Assert.AreEqual(gruposJson.GetArrayLength(), curso.Grupos.Count, contexto);

                for (int j = 0; j < curso.Grupos.Count; j++)
                {
                    Grupo grupo = curso.Grupos[j];
                    JsonElement grupoJson = gruposJson[j];
                    string contextoGrupo = $"{contexto}, grupo en posición {j}: {grupo.NumeroGrupo}";

                    Assert.AreEqual(grupoJson.GetProperty("numeroGrupo").GetInt32(), grupo.NumeroGrupo, contextoGrupo);
                    JsonElement horariosJson = grupoJson.GetProperty("horario");
                    Assert.AreEqual(horariosJson.GetArrayLength(), grupo.Horario.Count, contextoGrupo);

                    for (int k = 0; k < grupo.Horario.Count; k++)
                    {
                        Horario horario = grupo.Horario[k];
                        JsonElement horarioJson = horariosJson[k];
                        string contextoHorario = $"{contextoGrupo}, horario en posición {k}";
                        string inicio = horarioJson.GetProperty("inicio").GetString()!;
                        string fin = horarioJson.GetProperty("fin").GetString()!;

                        Assert.AreEqual(horarioJson.GetProperty("dia").GetString(), horario.Dia, contextoHorario);
                        Assert.AreEqual(inicio, horario.Inicio, contextoHorario);
                        Assert.AreEqual(fin, horario.Fin, contextoHorario);
                        Assert.AreEqual(TimeOnly.ParseExact(inicio, "HH:mm", CultureInfo.InvariantCulture).ToTimeSpan(),
                            horario.HoraInicio, contextoHorario);
                        Assert.AreEqual(TimeOnly.ParseExact(fin, "HH:mm", CultureInfo.InvariantCulture).ToTimeSpan(),
                            horario.HoraFin, contextoHorario);
                    }
                }
            }
        }
    }
}
