using System;
using System.Collections.Generic;
using System.Text;

namespace etapa_4.Adaptadores
{
    /// <summary>Contrato de carga que utiliza el cliente sin conocer el formato de origen.</summary>
    public interface ICargadorDatos<T>
    {
        T Cargar(string rutaArchivo);
    }
}
