
:- module(evaluador, [
    cumple_balance/1,
    cumple_area/1,
    cumple_incompatibilidad/1,
    son_incompatibles/2
]).

:- use_module('politicas.pl').
:- use_module(library(lists)).


% Compara los datos del JSON con los de las politicas.
mismo_valor(Dato, Valor) :-
    (string(Dato)
    -> atom_string(Valor, Dato)
    ; Dato = Valor).


% Calcula los creditos de una carrera.
% Si un curso es compartido, reparte sus creditos.
creditos_carrera(Cursos, Carrera, Total) :-
    findall(Parte,
            (member(curso(_, _, Creditos, Carreras, _), Cursos),
             member(CarreraCurso, Carreras),
             mismo_valor(CarreraCurso, Carrera),
             length(Carreras, Cantidad),
             Cantidad > 0,
             Parte is Creditos / Cantidad),
            Partes),
    sum_list(Partes, Total).


% Revisa que las carreras no superen el porcentaje permitido.
cumple_balance(combinacion(_, Cursos, CreditosTotales)) :-
    forall(
        porcentaje_maximo(Carrera, Maximo),
        (creditos_carrera(Cursos, Carrera, CreditosCarrera),
         CreditosCarrera * 100 =< CreditosTotales * Maximo)
    ).


% Revisa que no haya mas cursos por area de los permitidos.
cumple_area(combinacion(_, Cursos, _)) :-
    maximo_area(Maximo),
    \+ (
        member(curso(_, _, _, _, Area), Cursos),
        findall(1,
                member(curso(_, _, _, _, Area), Cursos),
                Coincidencias),
        length(Coincidencias, Cantidad),
        Cantidad > Maximo
    ).


% son_incompatibles(?Curso1, ?Curso2)
% La relacion es simetrica, no importa en que orden se declaro el par.
% Sirve en varios modos, para preguntar si dos cursos son incompatibles,
% para buscar con que cursos es incompatible uno, o para listar todos los pares.
son_incompatibles(Curso1, Curso2) :-
    incompatible(Curso1, Curso2).
son_incompatibles(Curso1, Curso2) :-
    incompatible(Curso2, Curso1).


% Revisa que no se matriculen dos cursos incompatibles juntos.
cumple_incompatibilidad(combinacion(_, Cursos, _)) :-
    \+ (
        member(curso(Dato1, _, _, _, _), Cursos),
        member(curso(Dato2, _, _, _, _), Cursos),
        mismo_valor(Dato1, Codigo1),
        mismo_valor(Dato2, Codigo2),
        son_incompatibles(Codigo1, Codigo2)
    ).
