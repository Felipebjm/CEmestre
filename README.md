# CEmestre, constructor de horarios

Proyecto del curso **Paradigmas de Programación (CE1106)**, Instituto Tecnológico de Costa Rica.

Sistema construido en 4 etapas, una por cada paradigma visto en el curso. Cada etapa es un programa **independiente** que lee los archivos que dejó la etapa anterior y escribe los suyos, el sistema completo no es un único ejecutable.

| Etapa | Carpeta | Lenguaje | Funcionalidad |
|---|---|---|---|
| 1 | [`etapa-1/`](./etapa-1) | C | Construye el catálogo de cursos y calcula choques de horario y si el estudiante cumple requisitos y correquisitos. |
| 2 | [`etapa-2/`](./etapa-2) | Racket | Genera con streams las combinaciones de horario sin choques y las filtra por rango de créditos. |
| 3 | [`etapa-3/`](./etapa-3) | Prolog | Evalúa cada combinación contra las reglas de política (balance entre carreras, límite por área, incompatibilidades) e indica la primera regla que viola. |
| 4 | [`etapa-4/`](./etapa-4) | C# | Integra los resultados y los muestra en una interfaz gráfica, con la lista de combinaciones, el orden por criterio y el horario semanal. |

## Carreras trabajadas

- Ingeniería en Computadores
- Ingeniería en Materiales

Alcance, los primeros 8 semestres de cada plan de estudios.

## Cómo correr todo el flujo

Cada etapa se corre en orden, porque usa el archivo que deja la anterior.

| Etapa | Comando | Lee | Escribe |
|---|---|---|---|
| 1 | `cd etapa-1` y `make -f Makefile.mk` y `./cemestre_etapa1` | `data/clean/catalogo.json`, `data/student_history/historial.txt` | `data/contracts/catalogo_salido.json` |
| 2 | `cd etapa-2/src` y `racket main.rkt` | `catalogo_salido.json`, `etapa-2/data/preferencias.JSON` | `etapa-2/data/combinaciones_salida.json` |
| 3 | desde la raíz, `swipl etapa-3/src/main.pl` | `combinaciones_salida.json`, `etapa-3/src/politicas.pl` | `etapa-3/data/resultados.json` |
| 4 | desde la raíz, `dotnet run --project etapa-4/etapa-4.csproj` | `catalogo_salido.json`, `resultados.json` | nada, muestra la interfaz |

Para la defensa, los parámetros que se pueden cambiar están en `etapa-2/data/preferencias.JSON` (cursos de interés y rango de créditos) y en `etapa-3/src/politicas.pl` (porcentaje máximo por carrera, máximo por área y pares incompatibles). Después de cambiarlos se corren de nuevo las etapas siguientes.

## Requisitos

- Etapa 1, `gcc` y `make` (MSYS2 en Windows).
- Etapa 2, Racket con Typed Racket.
- Etapa 3, SWI-Prolog.
- Etapa 4, .NET 10 SDK en Windows.

## Estructura del repositorio

```
CEmestre/
├── etapa-1/          # C
├── etapa-2/          # Racket
├── etapa-3/          # Prolog
├── etapa-4/          # C#, interfaz grafica
├── etapa-4.Tests/    # Pruebas de la etapa 4
└── data/
    ├── clean/            # Catalogo limpio de entrada
    ├── student_history/  # Cursos aprobados por el estudiante
    └── contracts/        # Catalogo que exporta la etapa 1 para las demas
```

## Documentación de cada etapa

- [`etapa-1/README_ETAPA1.md`](./etapa-1/README_ETAPA1.md)
- [`etapa-2/README_ETAPA2.md`](./etapa-2/README_ETAPA2.md)
- [`etapa-3/README_etapa3.md`](./etapa-3/README_etapa3.md)
- [`etapa-4/README_ETAPA4.md`](./etapa-4/README_ETAPA4.md)

## Equipo

| Etapa | Felipe | Neto | Luis |
|---|---|---|---|
| 1 | Carga del catálogo y del historial | Choques de horario y exportación | Requisitos y correquisitos |
| 2 | Carga del catálogo y tipos | Generación con streams y exportación | Filtro de créditos y polimorfismo |
| 3 | Carga, áreas y políticas | Razón de rechazo, recorrido y exportación | Reglas de política |
| 4 | Ventana, Adapter y Facade de carga | Interfaz conectada y horario semanal | Criterios de orden con Strategy |
