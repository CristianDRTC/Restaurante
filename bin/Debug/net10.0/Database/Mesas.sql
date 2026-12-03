-- Procedimientos almacenados para Mesas
-- Cada procedimiento devuelve un ResultadoOperacion con Exito/Mensaje
-- O RESULTADOS KEYLESS para consultas (listas, existence checks, conteo)

-- LISTAR: Devuelve todas las mesas del restaurante
CREATE OR ALTER PROCEDURE dbo.sp_Mesas_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdMesa, Numero, Capacidad, Estado
    FROM dbo.Mesa
    ORDER BY Numero;
END
GO

-- CREAR: Crea una nueva mesa con el número y capacidad indicados.
-- Devuelve Exito/Mensaje. Valida que número y capacidad sean > 0
-- y que no exista ya una mesa con ese número.
CREATE OR ALTER PROCEDURE dbo.sp_Mesas_Crear
    @Numero INT,
    @Capacidad INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Numero <= 0 OR @Capacidad <= 0
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'El número y la capacidad deben ser mayores a 0.' AS Mensaje;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.Mesa WHERE Numero = @Numero)
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'Ya existe una mesa con ese número.' AS Mensaje;
        RETURN;
    END

    INSERT INTO dbo.Mesa (Numero, Capacidad, Estado)
    VALUES (@Numero, @Capacidad, N'Disponible');

    SELECT CAST(1 AS BIT) AS Exito, N'Mesa creada correctamente.' AS Mensaje;
END
GO

-- CAMBIAR ESTADO: Actualiza el estado de una mesa (Disponible/Reservada/Ocupada).
-- Valida que el estado sea uno de los permitidos y que la mesa exista.
CREATE OR ALTER PROCEDURE dbo.sp_Mesas_CambiarEstado
    @IdMesa INT,
    @Estado NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    IF @Estado NOT IN (N'Disponible', N'Reservada', N'Ocupada')
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'Estado no válido.' AS Mensaje;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Mesa WHERE IdMesa = @IdMesa)
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'La mesa no existe.' AS Mensaje;
        RETURN;
    END

    UPDATE dbo.Mesa SET Estado = @Estado WHERE IdMesa = @IdMesa;

    SELECT CAST(1 AS BIT) AS Exito, N'Estado de la mesa actualizado.' AS Mensaje;
END
GO

-- RESERVAR: Reserva una mesa disponible cambiando su estado a 'Reservada'.
-- Si la mesa no existe o ya no está disponible, devuelve un mensaje de error.
CREATE OR ALTER PROCEDURE dbo.sp_Mesas_Reservar
    @IdMesa INT,
    @Nombre NVARCHAR(100) = N'',
    @Fecha DATE = NULL,
    @Hora TIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Mesa WHERE IdMesa = @IdMesa)
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'La mesa no existe.' AS Mensaje;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.Mesa WHERE IdMesa = @IdMesa AND Estado <> N'Disponible')
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'La mesa ya no está disponible. Elige otra, por favor.' AS Mensaje;
        RETURN;
    END

    UPDATE dbo.Mesa SET Estado = N'Reservada' WHERE IdMesa = @IdMesa;

    -- Registrar la reserva con nombre, fecha y hora (en una variable para posible auditoría futura)
    SELECT CAST(1 AS BIT) AS Exito, N'¡Reserva confirmada! Te esperamos.' AS Mensaje;
    
    -- Nota: Los campos @Nombre, @Fecha, @Hora se aceptan para futuras expansiones
    -- de historial de reservas. Actualmente no se guardan en la tabla Mesa,
    -- pero el procedimiento los recibe para compatibilidad con formularios ampliados.
END
GO