/*
    Sirve para: Cambia una mesa a disponible, reservada u ocupada.
*/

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
