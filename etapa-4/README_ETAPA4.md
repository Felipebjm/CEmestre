# Etapa 4, CEmestre en C#

Esta etapa integra los resultados de las etapas anteriores y los presenta en una interfaz gráfica. Carga el catálogo de la etapa 1 y las combinaciones evaluadas por la etapa 3, muestra las válidas y las rechazadas con su razón, permite ordenarlas por un criterio y pinta el horario semanal de la combinación escogida. No genera combinaciones, no valida reglas y no recalcula choques, eso lo hicieron las etapas previas.

## Cómo correr

Requiere el .NET 10 SDK en Windows. Desde la raíz del repositorio:

```
dotnet run --project etapa-4/etapa-4.csproj
```

Al abrir, el programa busca y carga solo `data/contracts/catalogo_salido.json`. Con el botón **Cargar archivos** se escoge `etapa-3/data/resultados.json`.

Pruebas:

```
dotnet test etapa-4.Tests/etapa-4.Tests.csproj
```

## Arquitectura

El código está organizado por carpetas, cada una con su propio espacio de nombres.

- `Modelo`, las clases del dominio, `Curso`, `Grupo`, `Horario`, `Combinacion` y `ParCursoGrupo`.
- `Adaptadores`, convierten los JSON de C y de Prolog a objetos del modelo.
- `Facade`, `FacadeCarga` coordina los dos adaptadores y une cada combinación con los cursos y grupos del catálogo.
- `Estrategias`, los criterios de orden.
- `Vista`, la ventana principal y `UbicadorHorario`, que calcula dónde va cada bloque en el horario.
- `etapa-4.Tests`, pruebas con MSTest de los adaptadores y del Facade.

## Patrones de diseño

- **Adapter.** `ICargadorDatos<T>` es el contrato que usa el programa para cargar datos sin saber de qué formato vienen. `AdaptadorCatalogoC` y `AdaptadorProlog` lo implementan, cada uno adapta su archivo al modelo.
- **Strategy.** `ICriterioOrden` define un criterio con su `Nombre` y el método `Ordenar`. `MenosDias` y `MenosHuecos` lo implementan, cada uno con su forma de ordenar. La ventana solo trabaja con la interfaz, entonces se puede agregar un criterio nuevo sin tocarla. Esto también da la jerarquía de clases y el polimorfismo, la misma llamada `Ordenar` hace algo distinto según el criterio escogido.
- **Factory.** `FabricaCriterios.ObtenerCriterios()` crea los criterios disponibles. El selector de la ventana se llena con lo que devuelve la fábrica, así para agregar un criterio solo se agrega a la fábrica.

Además se usa un Facade para la carga, que no es uno de los dos patrones solicitados.

## Interfaz y horario semanal

- La lista muestra todas las combinaciones, válidas y rechazadas, y debajo cuántas hay de cada una.
- Al escoger una combinación se muestran sus créditos totales, si es válida o rechazada, y el motivo de rechazo. Prolog exporta la razón como `balance_carreras`, `limite_area` o `incompatibilidad`, y la interfaz la traduce a una frase que entienda el estudiante.
- El horario pinta cada curso en su día y hora, con el código, el número de grupo, el nombre y la hora, y un color por curso para distinguirlos.

**Filas de media hora.** El diseño original tenía una fila por hora, pero las clases del TEC empiezan a las y media, por ejemplo de 7:30 a 9:20 y de 9:30 a 11:20. Con filas de una hora esas dos clases caían en la misma celda de las 9. Por eso la tabla se pasa a filas de media hora al abrir la ventana, y cada etiqueta de hora ocupa dos filas. `UbicadorHorario` redondea el inicio hacia abajo y el fin hacia arriba a la media hora, entonces 7:30 a 9:20 ocupa de 7:30 a 9:30. Se probó con las 675 combinaciones actuales y ningún par de bloques cae en la misma celda.

**Ubicación separada de la ventana.** El cálculo de la celda está en `UbicadorHorario` y no dentro de la ventana, para poder probarlo y explicarlo sin depender de Windows Forms.

## Criterios de orden

- **Menos días en el TEC.** Cuenta cuántos días distintos tiene clases la combinación y pone primero las de menos días.
- **Menos huecos.** Suma los minutos libres entre clases del mismo día y pone primero las que tienen menos tiempo muerto.

En los dos casos, si dos combinaciones empatan se ordenan por su id. No se usó un criterio por créditos porque todas las combinaciones tienen los mismos cursos y suman los mismos créditos, así que ordenar por eso no cambiaría nada.

Al cambiar el criterio en el selector, la lista se vuelve a ordenar y se selecciona la primera combinación.
