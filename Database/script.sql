/* ============================================================
   SISTEMA DE GESTION DE BARBERIA - Script de base de datos
   Se puede ejecutar varias veces sin dañar los datos.
   ============================================================ */
IF DB_ID('BarberiaDB') IS NULL CREATE DATABASE BarberiaDB;
GO
USE BarberiaDB;
GO

/* ---------- TABLAS ---------- */
IF OBJECT_ID('dbo.Roles') IS NULL
CREATE TABLE Roles (
    Id     INT PRIMARY KEY,
    Nombre NVARCHAR(30) NOT NULL UNIQUE
);
GO
IF OBJECT_ID('dbo.Usuarios') IS NULL
CREATE TABLE Usuarios (
    Id             INT IDENTITY(1,1) PRIMARY KEY,
    NombreCompleto NVARCHAR(100) NOT NULL,
    NombreUsuario  NVARCHAR(50)  NOT NULL UNIQUE,
    ClaveHash      NVARCHAR(200) NOT NULL,
    RolId          INT NOT NULL REFERENCES Roles(Id),
    Activo         BIT NOT NULL DEFAULT 1
);
GO
IF OBJECT_ID('dbo.Clientes') IS NULL
CREATE TABLE Clientes (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    Nombre        NVARCHAR(100) NOT NULL,
    Telefono      NVARCHAR(20)  NULL,
    Correo        NVARCHAR(100) NULL,
    FechaRegistro DATETIME NOT NULL DEFAULT GETDATE()
);
GO
IF OBJECT_ID('dbo.Servicios') IS NULL
CREATE TABLE Servicios (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Nombre      NVARCHAR(100) NOT NULL,
    Precio      DECIMAL(10,2) NOT NULL CHECK (Precio > 0),
    DuracionMin INT NOT NULL CHECK (DuracionMin > 0),
    Activo      BIT NOT NULL DEFAULT 1
);
GO
IF OBJECT_ID('dbo.Citas') IS NULL
CREATE TABLE Citas (
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    ClienteId  INT NOT NULL REFERENCES Clientes(Id),
    BarberoId  INT NOT NULL REFERENCES Usuarios(Id),
    ServicioId INT NOT NULL REFERENCES Servicios(Id),
    FechaHora  DATETIME NOT NULL,
    Estado     NVARCHAR(20) NOT NULL DEFAULT 'Pendiente'
               CHECK (Estado IN ('Pendiente','Completada','Cancelada')),
    Precio     DECIMAL(10,2) NOT NULL,
    Notas      NVARCHAR(300) NULL
);
GO

/* ---------- DATOS INICIALES ---------- */
IF NOT EXISTS (SELECT 1 FROM Roles)
    INSERT INTO Roles (Id, Nombre) VALUES (1, N'Administrador'), (2, N'Recepcionista'), (3, N'Barbero');
GO
IF NOT EXISTS (SELECT 1 FROM Servicios)
    INSERT INTO Servicios (Nombre, Precio, DuracionMin) VALUES
        (N'Corte clásico',      350, 30),
        (N'Arreglo de barba',   200, 20),
        (N'Corte y barba',      500, 50),
        (N'Perfilado de cejas', 100, 10),
        (N'Tinte',              800, 60),
        (N'Tratamiento capilar',600, 40);
GO
IF NOT EXISTS (SELECT 1 FROM Clientes)
    INSERT INTO Clientes (Nombre, Telefono, Correo) VALUES
        (N'Juan Pérez',      '809-555-1001', 'juan@correo.com'),
        (N'Pedro Martínez',  '829-555-1002', 'pedro@correo.com'),
        (N'Miguel Santos',   '849-555-1003', ''),
        (N'Rafael Díaz',     '809-555-1004', 'rafael@correo.com'),
        (N'Andrés Gómez',    '829-555-1005', ''),
        (N'Luis Fernández',  '809-555-1006', 'luisf@correo.com');
GO
-- Los usuarios (con contraseña cifrada) los crea la aplicación en su primer arranque.

/* ---------- PROCEDIMIENTOS: ROLES ---------- */
CREATE OR ALTER PROCEDURE sp_Rol_Listar AS
BEGIN
    SELECT Id, Nombre FROM Roles ORDER BY Id;
END
GO

/* ---------- PROCEDIMIENTOS: USUARIOS ---------- */
CREATE OR ALTER PROCEDURE sp_Usuario_Listar AS
BEGIN
    SELECT u.Id, u.NombreCompleto, u.NombreUsuario, u.ClaveHash, u.RolId,
           r.Nombre AS RolNombre, u.Activo
    FROM Usuarios u JOIN Roles r ON r.Id = u.RolId
    ORDER BY u.Id;
END
GO
CREATE OR ALTER PROCEDURE sp_Usuario_Obtener @Id INT AS
BEGIN
    SELECT u.Id, u.NombreCompleto, u.NombreUsuario, u.ClaveHash, u.RolId,
           r.Nombre AS RolNombre, u.Activo
    FROM Usuarios u JOIN Roles r ON r.Id = u.RolId
    WHERE u.Id = @Id;
END
GO
CREATE OR ALTER PROCEDURE sp_Usuario_ObtenerPorNombre @NombreUsuario NVARCHAR(50) AS
BEGIN
    SELECT u.Id, u.NombreCompleto, u.NombreUsuario, u.ClaveHash, u.RolId,
           r.Nombre AS RolNombre, u.Activo
    FROM Usuarios u JOIN Roles r ON r.Id = u.RolId
    WHERE u.NombreUsuario = @NombreUsuario;
END
GO
CREATE OR ALTER PROCEDURE sp_Usuario_Crear
    @NombreCompleto NVARCHAR(100), @NombreUsuario NVARCHAR(50),
    @ClaveHash NVARCHAR(200), @RolId INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM Usuarios WHERE NombreUsuario = @NombreUsuario)
    BEGIN RAISERROR(N'Ya existe un usuario con ese nombre de usuario.', 16, 1); RETURN; END
    INSERT INTO Usuarios (NombreCompleto, NombreUsuario, ClaveHash, RolId, Activo)
    VALUES (@NombreCompleto, @NombreUsuario, @ClaveHash, @RolId, 1);
END
GO
CREATE OR ALTER PROCEDURE sp_Usuario_Actualizar
    @Id INT, @NombreCompleto NVARCHAR(100), @NombreUsuario NVARCHAR(50),
    @RolId INT, @Activo BIT, @ClaveHash NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM Usuarios WHERE NombreUsuario = @NombreUsuario AND Id <> @Id)
    BEGIN RAISERROR(N'Ya existe un usuario con ese nombre de usuario.', 16, 1); RETURN; END
    UPDATE Usuarios
    SET NombreCompleto = @NombreCompleto,
        NombreUsuario  = @NombreUsuario,
        RolId          = @RolId,
        Activo         = @Activo,
        ClaveHash      = CASE WHEN @ClaveHash = '' THEN ClaveHash ELSE @ClaveHash END
    WHERE Id = @Id;
END
GO
CREATE OR ALTER PROCEDURE sp_Usuario_Eliminar @Id INT AS
BEGIN
    DELETE FROM Usuarios WHERE Id = @Id;
END
GO

/* ---------- PROCEDIMIENTOS: CLIENTES ---------- */
CREATE OR ALTER PROCEDURE sp_Cliente_Listar AS
BEGIN
    SELECT Id, Nombre, Telefono, Correo, FechaRegistro FROM Clientes ORDER BY Nombre;
END
GO
CREATE OR ALTER PROCEDURE sp_Cliente_Obtener @Id INT AS
BEGIN
    SELECT Id, Nombre, Telefono, Correo, FechaRegistro FROM Clientes WHERE Id = @Id;
END
GO
CREATE OR ALTER PROCEDURE sp_Cliente_Crear
    @Nombre NVARCHAR(100), @Telefono NVARCHAR(20), @Correo NVARCHAR(100)
AS
BEGIN
    INSERT INTO Clientes (Nombre, Telefono, Correo) VALUES (@Nombre, @Telefono, @Correo);
END
GO
CREATE OR ALTER PROCEDURE sp_Cliente_Actualizar
    @Id INT, @Nombre NVARCHAR(100), @Telefono NVARCHAR(20), @Correo NVARCHAR(100)
AS
BEGIN
    UPDATE Clientes SET Nombre = @Nombre, Telefono = @Telefono, Correo = @Correo WHERE Id = @Id;
END
GO
CREATE OR ALTER PROCEDURE sp_Cliente_Eliminar @Id INT AS
BEGIN
    DELETE FROM Clientes WHERE Id = @Id;
END
GO

/* ---------- PROCEDIMIENTOS: SERVICIOS ---------- */
CREATE OR ALTER PROCEDURE sp_Servicio_Listar AS
BEGIN
    SELECT Id, Nombre, Precio, DuracionMin, Activo FROM Servicios ORDER BY Nombre;
END
GO
CREATE OR ALTER PROCEDURE sp_Servicio_Obtener @Id INT AS
BEGIN
    SELECT Id, Nombre, Precio, DuracionMin, Activo FROM Servicios WHERE Id = @Id;
END
GO
CREATE OR ALTER PROCEDURE sp_Servicio_Crear
    @Nombre NVARCHAR(100), @Precio DECIMAL(10,2), @DuracionMin INT
AS
BEGIN
    INSERT INTO Servicios (Nombre, Precio, DuracionMin, Activo) VALUES (@Nombre, @Precio, @DuracionMin, 1);
END
GO
CREATE OR ALTER PROCEDURE sp_Servicio_Actualizar
    @Id INT, @Nombre NVARCHAR(100), @Precio DECIMAL(10,2), @DuracionMin INT, @Activo BIT
AS
BEGIN
    UPDATE Servicios
    SET Nombre = @Nombre, Precio = @Precio, DuracionMin = @DuracionMin, Activo = @Activo
    WHERE Id = @Id;
END
GO
CREATE OR ALTER PROCEDURE sp_Servicio_Eliminar @Id INT AS
BEGIN
    DELETE FROM Servicios WHERE Id = @Id;
END
GO

/* ---------- PROCEDIMIENTOS: CITAS ---------- */
CREATE OR ALTER PROCEDURE sp_Cita_Listar @BarberoId INT = 0 AS
BEGIN
    SELECT c.Id, cl.Nombre AS ClienteNombre, b.NombreCompleto AS BarberoNombre,
           s.Nombre AS ServicioNombre, c.FechaHora, c.Estado, c.Precio,
           c.BarberoId, c.Notas
    FROM Citas c
    JOIN Clientes cl ON cl.Id = c.ClienteId
    JOIN Usuarios b  ON b.Id  = c.BarberoId
    JOIN Servicios s ON s.Id  = c.ServicioId
    WHERE (@BarberoId = 0 OR c.BarberoId = @BarberoId)
    ORDER BY c.FechaHora DESC;
END
GO
CREATE OR ALTER PROCEDURE sp_Cita_Obtener @Id INT AS
BEGIN
    SELECT Id, ClienteId, BarberoId, ServicioId, FechaHora, Estado, Precio, Notas
    FROM Citas WHERE Id = @Id;
END
GO
CREATE OR ALTER PROCEDURE sp_Cita_Crear
    @ClienteId INT, @BarberoId INT, @ServicioId INT, @FechaHora DATETIME, @Notas NVARCHAR(300)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE Id = @BarberoId AND RolId = 3 AND Activo = 1)
    BEGIN RAISERROR(N'El barbero seleccionado no es válido.', 16, 1); RETURN; END

    DECLARE @Dur INT = (SELECT DuracionMin FROM Servicios WHERE Id = @ServicioId);
    DECLARE @Precio DECIMAL(10,2) = (SELECT Precio FROM Servicios WHERE Id = @ServicioId);
    IF @Dur IS NULL
    BEGIN RAISERROR(N'El servicio seleccionado no existe.', 16, 1); RETURN; END

    -- Regla de negocio: un barbero no puede tener dos citas que se solapen
    IF EXISTS (SELECT 1 FROM Citas c JOIN Servicios s ON s.Id = c.ServicioId
               WHERE c.BarberoId = @BarberoId AND c.Estado <> 'Cancelada'
                 AND c.FechaHora < DATEADD(MINUTE, @Dur, @FechaHora)
                 AND @FechaHora  < DATEADD(MINUTE, s.DuracionMin, c.FechaHora))
    BEGIN RAISERROR(N'El barbero ya tiene una cita en ese horario.', 16, 1); RETURN; END

    INSERT INTO Citas (ClienteId, BarberoId, ServicioId, FechaHora, Estado, Precio, Notas)
    VALUES (@ClienteId, @BarberoId, @ServicioId, @FechaHora, 'Pendiente', @Precio, @Notas);
END
GO
CREATE OR ALTER PROCEDURE sp_Cita_Actualizar
    @Id INT, @ClienteId INT, @BarberoId INT, @ServicioId INT,
    @FechaHora DATETIME, @Estado NVARCHAR(20), @Notas NVARCHAR(300)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE Id = @BarberoId AND RolId = 3)
    BEGIN RAISERROR(N'El barbero seleccionado no es válido.', 16, 1); RETURN; END

    DECLARE @Dur INT = (SELECT DuracionMin FROM Servicios WHERE Id = @ServicioId);
    DECLARE @Precio DECIMAL(10,2) = (SELECT Precio FROM Servicios WHERE Id = @ServicioId);
    IF @Dur IS NULL
    BEGIN RAISERROR(N'El servicio seleccionado no existe.', 16, 1); RETURN; END

    IF @Estado <> 'Cancelada' AND EXISTS (
               SELECT 1 FROM Citas c JOIN Servicios s ON s.Id = c.ServicioId
               WHERE c.BarberoId = @BarberoId AND c.Estado <> 'Cancelada' AND c.Id <> @Id
                 AND c.FechaHora < DATEADD(MINUTE, @Dur, @FechaHora)
                 AND @FechaHora  < DATEADD(MINUTE, s.DuracionMin, c.FechaHora))
    BEGIN RAISERROR(N'El barbero ya tiene una cita en ese horario.', 16, 1); RETURN; END

    UPDATE Citas
    SET ClienteId = @ClienteId, BarberoId = @BarberoId, ServicioId = @ServicioId,
        FechaHora = @FechaHora, Estado = @Estado, Precio = @Precio, Notas = @Notas
    WHERE Id = @Id;
END
GO
CREATE OR ALTER PROCEDURE sp_Cita_CambiarEstado @Id INT, @Estado NVARCHAR(20) AS
BEGIN
    UPDATE Citas SET Estado = @Estado WHERE Id = @Id;
END
GO
CREATE OR ALTER PROCEDURE sp_Cita_Eliminar @Id INT AS
BEGIN
    DELETE FROM Citas WHERE Id = @Id;
END
GO

/* ---------- PROCEDIMIENTOS: REPORTES (solo citas Completadas) ---------- */
CREATE OR ALTER PROCEDURE sp_Reporte_IngresosPorDia @Desde DATETIME, @Hasta DATETIME AS
BEGIN
    SELECT CAST(FechaHora AS DATE) AS Fecha,
           COUNT(*) AS TotalCitas,
           ISNULL(SUM(Precio), 0) AS Ingresos
    FROM Citas
    WHERE Estado = 'Completada'
      AND FechaHora >= @Desde AND FechaHora < DATEADD(DAY, 1, @Hasta)
    GROUP BY CAST(FechaHora AS DATE)
    ORDER BY Fecha;
END
GO
CREATE OR ALTER PROCEDURE sp_Reporte_ServiciosPopulares @Desde DATETIME, @Hasta DATETIME AS
BEGIN
    SELECT s.Nombre AS Servicio, COUNT(*) AS Cantidad, ISNULL(SUM(c.Precio), 0) AS Ingresos
    FROM Citas c JOIN Servicios s ON s.Id = c.ServicioId
    WHERE c.Estado = 'Completada'
      AND c.FechaHora >= @Desde AND c.FechaHora < DATEADD(DAY, 1, @Hasta)
    GROUP BY s.Nombre
    ORDER BY Cantidad DESC, Ingresos DESC;
END
GO
CREATE OR ALTER PROCEDURE sp_Reporte_PorBarbero @Desde DATETIME, @Hasta DATETIME AS
BEGIN
    SELECT b.NombreCompleto AS Barbero, COUNT(*) AS CitasCompletadas, ISNULL(SUM(c.Precio), 0) AS Ingresos
    FROM Citas c JOIN Usuarios b ON b.Id = c.BarberoId
    WHERE c.Estado = 'Completada'
      AND c.FechaHora >= @Desde AND c.FechaHora < DATEADD(DAY, 1, @Hasta)
    GROUP BY b.NombreCompleto
    ORDER BY Ingresos DESC;
END
GO
