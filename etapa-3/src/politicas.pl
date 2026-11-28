%% Reglas modificables para que una combinacion sea valida

:- module(politicas, [
    porcentaje_maximo/2,
    maximo_area/1,
    incompatible/2
]).

% Porcentaje maximo de creditos por carrera
porcentaje_maximo('CE', 70).
porcentaje_maximo('ME', 70).


% Limite de cursos por area

maximo_area(3).


% Cursos incompatibles
% incompatible(CodigoCurso1, CodigoCurso2)

incompatible('EL2113', 'FI1102').
incompatible('FI1102', 'MA2105').
