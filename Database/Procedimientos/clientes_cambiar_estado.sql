/*
    Sirve para: Activa o desactiva un cliente.
*/

CREATE OR ALTER PROCEDURE dbo.sp_Clientes_CambiarEstado
    @IdCliente INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Cliente WHERE IdCliente = @IdCliente)
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'El cliente no existe.' AS Mensaje;
        RETURN;
    END

    UPDATE dbo.Cliente
    SET Activo = CASE WHEN Activo = 1 THEN 0 ELSE 1 END
    WHERE IdCliente = @IdCliente;

    SELECT CAST(1 AS BIT) AS Exito, N'Estado del cliente actualizado.' AS Mensaje;
END
GO
