
using System.Collections.Generic;

namespace etapa_4.Estrategias
{
    public static class FabricaCriterios
    {
        // Devuelve los criterios disponibles para ordenar.
        public static List<ICriterioOrden> ObtenerCriterios()
        {
            return new List<ICriterioOrden>
            {
                new MenosDias(),
                new MenosHuecos()
            };
        }
    }
}
