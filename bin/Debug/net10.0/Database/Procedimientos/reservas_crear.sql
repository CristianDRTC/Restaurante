/*
    Sirve para: guardar una reserva con los datos del cliente y validar que
    la mesa tenga capacidad y no esté ocupada en ese horario.
*/

CREATE OR ALTER PROCEDURE dbo.sp_Reservas_Crear
    @IdMesa INT,
    @Documento NVARCHAR(20),
    @Nombres NVARCHAR(80),
    @Apellidos NVARCHAR(80),
    @Telefono NVARCHAR(20),
    @Correo NVARCHAR(100) = N'',
    @Fecha DATE,
    @Hora TIME(0),
    @Personas INT,
    @Nota NVARCHAR(300) = N''
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Capacidad INT;

    IF NULLIF(LTRIM(RTRIM(@Documento)), N'') IS NULL
       OR NULLIF(LTRIM(RTRIM(@Nombres)), N'') IS NULL
       OR NULLIF(LTRIM(RTRIM(@Apellidos)), N'') IS NULL
       OR NULLIF(LTRIM(RTRIM(@Telefono)), N'') IS NULL
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'Escribe documento, nombres, apellidos y teléfono.' AS Mensaje;
        RETURN;
    END

    IF @Fecha < CONVERT(DATE, GETDATE())
       OR @Hora < '09:00'
       OR @Hora > '21:00'
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'Elige una fecha futura y una hora entre 09:00 y 21:00.' AS Mensaje;
        RETURN;
    END

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        SELECT @Capacidad = Capacidad
        FROM dbo.Mesa WITH (UPDLOCK, HOLDLOCK)
        WHERE IdMesa = @IdMesa AND Estado = N'Disponible';

        IF @Capacidad IS NULL
        BEGIN
            ROLLBACK TRANSACTION;
            SELECT CAST(0 AS BIT) AS Exito, N'La mesa no existe o no está disponible.' AS Mensaje;
            RETURN;
        END

        IF @Personas < 1 OR @Personas > @Capacidad
        BEGIN
            ROLLBACK TRANSACTION;
            SELECT CAST(0 AS BIT) AS Exito, N'La cantidad de personas supera la capacidad de la mesa.' AS Mensaje;
            RETURN;
        END

        IF EXISTS
        (
            SELECT 1
            FROM dbo.Reserva WITH (UPDLOCK, HOLDLOCK, INDEX(IX_Reserva_Mesa_Fecha_Hora))
            WHERE IdMesa = @IdMesa
              AND Fecha = @Fecha
              AND ABS(DATEDIFF(MINUTE, Hora, @Hora)) < 120
        )
        BEGIN
            ROLLBACK TRANSACTION;
            SELECT CAST(0 AS BIT) AS Exito, N'Esa mesa ya tiene una reserva cerca de esa hora. Elige otro horario.' AS Mensaje;
            RETURN;
        END

        INSERT INTO dbo.Reserva (IdMesa, Nombre, Documento, Nombres, Apellidos, Telefono, Correo, Fecha, Hora, Personas, Nota, Estado)
        VALUES
        (
            @IdMesa,
            CONCAT(LTRIM(RTRIM(@Nombres)), N' ', LTRIM(RTRIM(@Apellidos))),
            LTRIM(RTRIM(@Documento)),
            LTRIM(RTRIM(@Nombres)),
            LTRIM(RTRIM(@Apellidos)),
            LTRIM(RTRIM(@Telefono)),
            NULLIF(LTRIM(RTRIM(@Correo)), N''),
            @Fecha,
            @Hora,
            @Personas,
            NULLIF(LTRIM(RTRIM(@Nota)), N''),
            N'Pendiente'
        );

        COMMIT TRANSACTION;
        SELECT CAST(1 AS BIT) AS Exito, N'¡Reserva confirmada! Te esperamos.' AS Mensaje;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        SELECT CAST(0 AS BIT) AS Exito, N'No se pudo guardar la reserva. Inténtalo de nuevo.' AS Mensaje;
    END CATCH
END
GO