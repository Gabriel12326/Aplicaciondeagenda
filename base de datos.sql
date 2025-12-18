

-- ============================================
-- CREAR BASE DE DATOS
-- ============================================
CREATE DATABASE AgendaDB;
GO

-- ============================================
-- USAR BASE DE DATOS
-- ============================================
USE AgendaDB;
GO

-- ============================================
-- CREAR TABLA CONTACTOS
-- ============================================
CREATE TABLE Contactos
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Telefono NVARCHAR(20) NOT NULL,
    Direccion NVARCHAR(200) NULL,
    Instagram NVARCHAR(50) NULL,
    Facebook NVARCHAR(100) NULL,
    LinkedIn NVARCHAR(100) NULL,
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- ============================================
-- INSERTAR DATOS DE PRUEBA
-- ============================================
INSERT INTO Contactos
(Nombre, Telefono, Direccion, Instagram, Facebook, LinkedIn)
VALUES
(
    'Carlos Rodríguez',
    '849-555-9012',
    'Calle Duarte #789',
    '@carlosr',
    'carlos.rodriguez@facebook.com',
    'carlos.rodriguez@linkedin.com'
),
(
    'Juan Pérez',
    '809-555-1234',
    'Calle Principal #123',
    '@juanperez',
    'juan.perez@facebook.com',
    'juan.perez@linkedin.com'
),
(
    'María García',
    '829-555-5678',
    'Av. Independencia #456',
    '@mariagarcia',
    'maria.garcia@facebook.com',
    'maria.garcia@linkedin.com'
),
(
    'Gabriel',
    '8092716613',
    'Calle Primera',
    '@gabriel',
    'gabriel@facebook.com',
    'gabriel@linkedin.com'
);
GO

-- ============================================
-- VERIFICAR DATOS
-- ============================================
SELECT
    Id,
    Nombre,
    Telefono,
    Direccion,
    Instagram,
    Facebook,
    LinkedIn,
    FechaCreacion
FROM Contactos;
GO

-- ============================================
-- FIN DEL SCRIPT
-- ============================================
