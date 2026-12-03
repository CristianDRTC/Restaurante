/*
    Sirve para: Crea una mesa nueva si el número todavía no existe.
*/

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
