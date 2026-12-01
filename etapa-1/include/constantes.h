#ifndef CONSTANTES_H
#define CONSTANTES_H



/* Límites de tamaño */
#define MAX_CURSOS          120  /* plan extendido de las 2 carreras, 107 cursos hoy */
#define MAX_GRUPOS_POR_CURSO 5
#define MAX_BLOQUES_HORARIO  4   /* bloques día/hora por grupo */
#define MAX_REQUISITOS       5
#define MAX_CORREQUISITOS    3
#define MAX_HISTORIAL        100  /* cursos aprobados por el estudiante */
#define MAX_CARRERAS         2

/* Longitudes de cadenas (incluye espacio para '\0') */
#define LEN_CODIGO    10
#define LEN_NOMBRE    80
#define LEN_PROFESOR  60
#define LEN_CARRERA   60
#define LEN_AREA      50

/* Días de la semana usados en los horarios */
#define MAX_DIA       5   

/* rutas de los archivos */
#define ARCHIVO_CATALOGO_ENTRADA   "../data/clean/catalogo.json"
#define ARCHIVO_HISTORIAL_ENTRADA  "../data/student_history/historial.txt"
#define ARCHIVO_CATALOGO_SALIDA    "../data/contracts/catalogo_salido.json"

#endif /* CONSTANTES_H */
