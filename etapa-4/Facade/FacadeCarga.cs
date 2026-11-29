using System;
using System.Collections.Generic;
using etapa_4.Adaptadores;
using etapa_4.Modelo;

namespace etapa_4.Facade
{
    /// <summary>
    /// Coordina la carga del catálogo y las combinaciones mediante sus adaptadores.
    /// Conserva el catálogo en memoria y vincula las siguientes cargas de Prolog.
    /// </summary>
    public class FacadeCarga
    {
        private readonly ICargadorDatos<List<Curso>> cargadorCatalogo;
        private readonly ICargadorDatos<List<Combinacion>> cargadorProlog;
        private List<Curso>? catalogo;

        public FacadeCarga()
            : this(new AdaptadorCatalogoC(), new AdaptadorProlog())
        {
        }

        public FacadeCarga(ICargadorDatos<List<Curso>> cargadorCatalogo, ICargadorDatos<List<Combinacion>> cargadorProlog)
        {
            ArgumentNullException.ThrowIfNull(cargadorCatalogo);
            ArgumentNullException.ThrowIfNull(cargadorProlog);

            this.cargadorCatalogo = cargadorCatalogo;
            this.cargadorProlog = cargadorProlog;
        }

        public (List<Curso> Cursos, List<Combinacion> Combinaciones) Cargar(string rutaCatalogo, string rutaResultados)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(rutaCatalogo);
            ArgumentException.ThrowIfNullOrWhiteSpace(rutaResultados);

            List<Curso> cursos = CargarCatalogo(rutaCatalogo);
            List<Combinacion> combinaciones = CargarCombinaciones(rutaResultados);

            return (cursos, combinaciones);
        }

        /// <summary>Carga y conserva el catálogo para las siguientes cargas de Prolog.</summary>
        public List<Curso> CargarCatalogo(string rutaCatalogo)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(rutaCatalogo);

            // Solo reemplaza el catálogo anterior si la nueva carga termina correctamente.
            List<Curso> cursos = cargadorCatalogo.Cargar(rutaCatalogo)
                ?? throw new InvalidDataException("El cargador no devolvió un catálogo válido.");
            catalogo = cursos;
            return cursos;
        }

        /// <summary>Carga Prolog y vincula sus combinaciones con el catálogo en memoria.</summary>
        public List<Combinacion> CargarCombinaciones(string rutaResultados)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(rutaResultados);
            List<Curso> cursos = catalogo
                ?? throw new InvalidOperationException("Debe cargar correctamente el catálogo antes de cargar combinaciones.");

            List<Combinacion> combinaciones = cargadorProlog.Cargar(rutaResultados);
            VincularCombinaciones(combinaciones, cursos);
            return combinaciones;
        }

        private void VincularCombinaciones(List<Combinacion> combinaciones, List<Curso> cursos)
        {
            foreach (Combinacion combinacion in combinaciones)
            {
                foreach (ParCursoGrupo par in combinacion.Pares)
                {
                    Curso curso = cursos.FirstOrDefault(curso => curso.Codigo == par.Curso)
                        ?? throw new InvalidDataException(
                            $"No se encontró el curso '{par.Curso}' de la combinación {combinacion.Id} en el catálogo.");

                    Grupo grupo = curso.Grupos.FirstOrDefault(grupo => grupo.NumeroGrupo == par.Grupo)
                        ?? throw new InvalidDataException(
                            $"No se encontró el grupo {par.Grupo} del curso '{par.Curso}' de la combinación {combinacion.Id} en el catálogo.");

                    par.Vincular(curso, grupo);
                }
            }
        }
    }
}
