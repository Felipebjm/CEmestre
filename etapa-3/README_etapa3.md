# Etapa 3, CEmestre en Prolog

Esta etapa evalua las políticas dadas para aceptar o rechazar las combinaciones recibidas.


## Como correr el proyecto

Desde la raíz del proyecto, ejecutar:

```
swipl etapa-3/src/main.pl
```

Esto evalua todas las combinaciones de la etapa 2, imprime cuantas cumplen y cuantas se rechazan, y deja el resultado en `etapa-3/data/resultados.json`.

Pruebas:

```
swipl etapa-3/test/testCarga.pl
swipl etapa-3/test/testEvaluador.pl
swipl etapa-3/test/testRazonExportar.pl
```

## Arquitectura

- `carga.pl`, lee el JSON de la etapa 2 y lo convierte a terminos compuestos.
- `politicas.pl`, los parametros de las reglas como hechos.
- `evaluador.pl`, las tres reglas de politica.
- `razon.pl`, decide si una combinacion cumple y cual es la primera regla que viola.
- `exportar.pl`, escribe los resultados en JSON.
- `main.pl`, recorre todas las combinaciones, las evalua y exporta el resultado.

## Decisiones de diseño

- **Modelado de las combinaciones y cursos:**

  Las combinaciones de horarios se modelaron en Prolog utilizando hechos dinámicos, términos compuestos y listas. Los datos se obtienen de un archivo JSON generado en la etapa 2 del proyecto, el cual es procesado por el       módulo carga.pl. Cada combinación se representa mediante el término compuesto combinacion(Id, Cursos, CreditosTotales) en donde Id es un identificador único asignado durante la carga.
  
  Cada curso se representa mediante curso(Codigo, Grupo, Creditos, Carreras, Area), con Carreras como una lista de las carreras a las que pertenece.
  
  Durante la carga, los datos del JSON se convierten en estos términos compuestos y posteriormente se registran como hechos dinámicos mediante assertz/1.
  
  **El uso de assertz/1 y retractall/1 se limita unicamete a la carga de datos de entrada**
  

- **Asignación de áreas académicas**

  Para la clasificación de los cursos se agregó el atributo area al catálogo

  Se definieron las siguientes áreas: software, electronica, ciencias_naturales, materiales_mecanica, humanidades, gestion y arte_deporte.

  Para asociar un área con una carrera  se tomó en cuenta el tipo de materia y sus contenidos. Los cursos se clasificaron según el campo de  al que pertenecen. Por ejemplo, los cursos relacionados con programación se asignaron al área de software, mientras que los cursos de matemática y física se clasificaron en ciencias_naturales. Tambien, el área de materiales_mecanica incluye materias como Introducción a la Ciencia e Ingeniería de los Materiales, Dibujo Técnico,Metalurgia Física, Laboratorio de Metalurgia Física, entre otros.
 Para facilitar la implementación, se agregaron únicamente las áreas que se consideraron necesarias.

  
  | Área académica | Número de materias |
  |---|---:|
  | materiales_mecanica | 28 |
  | ciencias_naturales | 23 |
  | humanidades | 15 |
  | software | 15 |
  | electronica | 14 |
  | gestion | 9 |
  | arte_deporte | 3 |
  | **Total** | **107** |

- **Ajustes a las etapas anteriores**

  El area se agrego en el catalogo de entrada y la etapa 1 en C la lee y la exporta en `catalogo_salido.json`. La etapa 2 en Racket la lee, y como Prolog tambien necesita los creditos de cada curso para la regla de balance, su exportacion se amplio para incluir por cada seleccion el area, el nombre y los creditos. En la etapa 1 se subio `MAX_CURSOS` de 81 a 120, porque el limite anterior cortaba el catalogo extendido y dejaba fuera el semestre 8. En los tres casos solo se agregaron datos o se ampliaron limites, la logica de cada etapa no cambio y sus pruebas siguen pasando.

- **Creditos de cursos compartidos en la regla de balance**

  Los creditos de un curso compartido entre CE y ME se reparten en partes iguales entre sus carreras, por ejemplo MA2105 de 4 creditos le aporta 2 a cada una. Asi los porcentajes siempre suman 100%. Si se sumaran completos a ambas carreras, una combinacion solo de cursos compartidos quedaria en 100% para las dos y se rechazaria sin estar cargada hacia ninguna.

- **Pares de cursos incompatibles**

  Se declararon dos pares en politicas.pl. EL2113 (circuitos en corriente continua) con FI1102 (fisica general II), porque circuitos se apoya en la electricidad y el magnetismo que se ven en fisica II, y llevarlos juntos obliga a ver circuitos sin esa base completa. FI1102 con MA2105 (ecuaciones diferenciales), porque son dos cursos pesados del mismo nivel que comparten las dos carreras, y llevarlos juntos carga demasiado el semestre. La relacion es simetrica, se declara una sola vez cada par y `son_incompatibles/2` la revisa en los dos sentidos.

- **Orden de las reglas y razon de rechazo**

  `evaluar/3` revisa las reglas en este orden, balance entre carreras, limite por area e incompatibilidad. Cada clausula usa negacion por falla (`\+`) para preguntar si la regla no se cumple, y si es asi reporta esa razon y corta con `!`, para que el backtracking no pruebe las clausulas siguientes y cada combinacion tenga un solo resultado. Se puso primero el balance porque mira la combinacion completa, luego el area que mira grupos de cursos, y al final la incompatibilidad que mira pares especificos.

- **Caso donde el orden de las reglas cambia la razón reportada**

  La combinacion CE1101, CE1103, CE1106 y CE2103 tiene solo cursos de CE, entonces CE queda en 100%, y los cuatro son del area software, mas que el maximo de 3. Rompe dos reglas a la vez. Con el orden actual se reporta `balance_carreras`. Si el limite por area se revisara primero, la razon reportada seria `limite_area`. Este caso esta en `testRazonExportar.pl`.

- **Formato de salida**

  Se uso JSON porque es el mismo formato que usan las etapas 1 y 2, y la etapa 4 lo puede leer facilmente con una libreria. Por cada combinacion se exporta el id, los pares curso y grupo, si cumple y la razon. Ademas se agregaron los creditos totales para no tener que recalcularlos despues. Cuando una combinacion cumple, la razon se exporta como `null`.

  ```json
  {"id": 2, "pares": [{"curso": "MA2104", "grupo": 7}], "creditos_totales": 4, "cumple": false, "razon": "balance_carreras"}
  ```

- **Caso limite real**

  Una combinacion solo con cursos compartidos, como MA2105 y FI1101. Sumando los creditos completos quedaria en 100% para CE y ME y se rechazaria por balance. Con el reparto en partes iguales queda en 50% y 50%, y cumple con el maximo de 70%.

## Representación de datos y predicados principales

- `combinacion(Id, Cursos, CreditosTotales)` y `curso(Codigo, Grupo, Creditos, Carreras, Area)`, los terminos que arma carga.pl.
- `cumple_balance/1`, `cumple_area/1` y `cumple_incompatibilidad/1`, las tres reglas, cada una recibe una combinacion y usa los hechos de politicas.pl.
- `evaluar(+Combinacion, -Cumple, -Razon)`, da `true` y `ninguna` si la combinacion cumple, o `false` y la primera regla violada.
- `evaluar_todas(+Combinaciones, -Resultados)`, en main.pl, usa `findall` y backtracking sobre `consultar_combinacion/2` para evaluar todas sin usar assert ni variables globales.
- `exportar_resultados(+Resultados)`, escribe los resultados en `etapa-3/data/resultados.json`.

**Predicado usable en mas de un modo, `son_incompatibles(?Curso1, ?Curso2)`**

Con los dos argumentos dados verifica si dos cursos son incompatibles, sin importar el orden en que se declaro el par.

```
?- son_incompatibles('MA2105', 'FI1102').
true.
```

Con el segundo argumento libre busca con que cursos es incompatible uno.

```
?- son_incompatibles('FI1102', X).
X = 'MA2105' ;
X = 'EL2113'.
```

Con los dos libres lista todos los pares en ambos sentidos.

```
?- son_incompatibles(A, B).
A = 'EL2113', B = 'FI1102' ;
A = 'FI1102', B = 'MA2105' ;
...
```
