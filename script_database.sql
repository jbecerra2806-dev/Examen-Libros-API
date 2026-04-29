-- SCRIPT DE CREACIÓN DE BASE DE DATOS - BIBLIOTECA VIRTUAL


-- 1. Limpiar estructura previa 
DROP TABLE IF EXISTS libros;

-- 2. Crear la tabla 
CREATE TABLE libros (
    id SERIAL PRIMARY KEY,
    nombre VARCHAR(255) NOT NULL,
    autor VARCHAR(255) NOT NULL,
    editorial VARCHAR(255) NOT NULL,
    anio INTEGER NOT NULL,
    genero VARCHAR(100) NOT NULL,
    cantidadpaginas INTEGER NOT NULL
);

-- 3. Insertar datos de prueba iniciales
INSERT INTO libros (nombre, autor, editorial, anio, genero, cantidadpaginas) 
VALUES 
('Los perros hambrientos', 'Ciro Alegría', 'Limabook', 1938, 'Obra', 208),
('Cien años de soledad', 'Gabriel García Márquez', 'Editorial', 1967, 'Obra', 471),
('La fiesta del Chivo', 'Mario Vargas Llosa', 'Alfaguara', 2000, 'Obra', 536);
