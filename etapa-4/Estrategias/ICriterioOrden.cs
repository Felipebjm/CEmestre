
using System.Collections.Generic;
using etapa_4.Modelo;

namespace etapa_4.Estrategias
{
    public interface ICriterioOrden
    {
        string Nombre { get; }

        List<Combinacion> Ordenar(List<Combinacion> combinaciones);
    }
}
