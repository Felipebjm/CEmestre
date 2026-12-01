
using System;
using System.Collections.Generic;
using System.Linq;
using etapa_4.Modelo;

namespace etapa_4.Estrategias
{
    public class MenosDias : ICriterioOrden
    {
        public string Nombre => "Menos días en el TEC";

        public List<Combinacion> Ordenar(List<Combinacion> combinaciones)
        {
            return combinaciones.OrderBy(ContarDias)
                                .ThenBy(c => c.Id)
                                .ToList();
        }

        // Cuenta los días diferentes que tiene cada combinación.
        private static int ContarDias(Combinacion combinacion)
        {
            HashSet<string> dias = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            foreach (ParCursoGrupo par in combinacion.Pares)
            {
                if (par.GrupoDetalle == null)
                    continue;

                foreach (Horario horario in par.GrupoDetalle.Horario)
                {
                    dias.Add(horario.Dia);
                }
            }

            return dias.Count;
        }
    }
}
