using System;
using System.Collections.Generic;
using etapa_4.Adaptadores;
using etapa_4.Modelo;

namespace etapa_4.Tests
{
    public class TestCatalogoC
    {
        public static void Ejecutar(string ruta)
        {
            AdaptadorCatalogoC adaptador = new();

            List<Curso> cursos = adaptador.Cargar(ruta);

            Console.WriteLine("=== TEST CATALOGO C ===");
            Console.WriteLine($"Cursos cargados: {cursos.Count}");

            foreach (Curso curso in cursos)
            {
                Console.WriteLine($"\nCurso: {curso.Codigo}");
                Console.WriteLine($"Nombre: {curso.Nombre}");
                Console.WriteLine($"Creditos: {curso.Creditos}");

                foreach (Grupo grupo in curso.Grupos)
                {
                    Console.WriteLine($"Grupo: {grupo.NumeroGrupo}");

                    foreach (Horario horario in grupo.Horario)
                    {
                        Console.WriteLine(
                            $"{horario.Dia}: " +
                            $"{horario.HoraInicio} - " +
                            $"{horario.HoraFin}");
                    }
                }
            }
        }
    }
}
