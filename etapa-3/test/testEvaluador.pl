
% Ejecutar desde la raiz del proyecto
% swipl etapa-3/test/testEvaluador.pl
%
% Usa los valores actuales de politicas.pl, maximo 70% por carrera,
% maximo 3 cursos por area, EL2113 con FI1102 y FI1102 con MA2105 incompatibles.

:- use_module('../src/evaluador.pl').
:- use_module(library(plunit)).
:- initialization(main, main).

main :-
    (run_tests
    -> writeln('Todas las pruebas del evaluador pasaron correctamente.')
    ; halt(1)).


:- begin_tests(evaluador).


% Se prueba el porcentaje maximo exacto de una carrera.
test(balance_limite) :-
    cumple_balance(combinacion(1, [
        curso("CE1106", 1, 7, ["CE"], "software"),
        curso("MI2101", 1, 3, ["ME"], "materiales_mecanica")
    ], 10)).


% Se prueba tener exactamente el maximo de cursos de una misma area.
test(area_limite) :-
    cumple_area(combinacion(2, [
        curso("CE1101", 1, 3, ["CE"], "software"),
        curso("CE1103", 1, 4, ["CE"], "software"),
        curso("CE1106", 1, 3, ["CE"], "software"),
        curso("MI2101", 1, 3, ["ME"], "materiales_mecanica")
    ], 13)).


% Se prueba un par incompatible en orden contrario al declarado.
test(incompatibilidad_orden, [fail]) :-
    cumple_incompatibilidad(combinacion(3, [
        curso("MA2105", 1, 4, ["ME", "CE"], "ciencias_naturales"),
        curso("FI1102", 1, 3, ["CE", "ME"], "ciencias_naturales")
    ], 7)).


% Se prueba el otro par incompatible de las politicas.
test(segundo_par_incompatible, [fail]) :-
    cumple_incompatibilidad(combinacion(4, [
        curso("EL2113", 1, 4, ["CE"], "electronica"),
        curso("FI1102", 1, 3, ["CE", "ME"], "ciencias_naturales")
    ], 7)).


% son_incompatibles en modo de verificacion, con los dos argumentos dados.
test(incompatibles_verificar) :-
    son_incompatibles('MA2105', 'FI1102').

% son_incompatibles en modo de busqueda, con el segundo argumento libre.
test(incompatibles_buscar) :-
    findall(Otro, son_incompatibles('FI1102', Otro), Otros),
    msort(Otros, Ordenados),
    assertion(Ordenados == ['EL2113', 'MA2105']).


:- end_tests(evaluador).
