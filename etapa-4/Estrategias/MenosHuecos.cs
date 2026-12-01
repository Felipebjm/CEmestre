
using System;
using System.Collections.Generic;
using System.Linq;
using etapa_4.Modelo;

namespace etapa_4.Estrategias
{
    public class MenosHuecos : ICriterioOrden
    {
        public string Nombre => "Menos huecos";

        public List<Combinacion> Ordenar(List<Combinacion> combinaciones)
        {
            return combinaciones.OrderBy(CalcularHuecos)
                                .ThenBy(c => c.Id)
                                .ToList();
        }

        // Calcula los minutos libres entre clases del mismo día.
        private static double CalcularHuecos(Combinacion combinacion)
        {
            List<Horario> horarios = new List<Horario>();

            foreach (ParCursoGrupo par in combinacion.Pares)
            {
                if (par.GrupoDetalle != null)
                {
                    horarios.AddRange(par.GrupoDetalle.Horario);
                }
            }

            double minutosLibres = 0;

            foreach (var dia in horarios.GroupBy(
                h => h.Dia, StringComparer.OrdinalIgnoreCase))
            {
                List<Horario> bloques = dia.OrderBy(h => h.HoraInicio)
                                          .ToList();

                if (bloques.Count == 0)
                    continue;

                TimeSpan finAnterior = bloques[0].HoraFin;

                for (int i = 1; i < bloques.Count; i++)
                {
                    if (bloques[i].HoraInicio > finAnterior)
                    {
                        minutosLibres +=
                            (bloques[i].HoraInicio - finAnterior).TotalMinutes;
                    }

                    if (bloques[i].HoraFin > finAnterior)
                    {
                        finAnterior = bloques[i].HoraFin;
                    }
                }
            }

            return minutosLibres;
        }
    }
}
