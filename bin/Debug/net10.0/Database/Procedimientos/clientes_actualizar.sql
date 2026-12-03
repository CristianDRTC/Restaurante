/*
    Sirve para: Actualiza los datos de un cliente existente.
*/

CREATE OR ALTER PROCEDURE dbo.sp_Clientes_Actualizar
    @IdCliente INT,
    @Documento NVARCHAR(20),
    @Nombres NVARCHAR(80),
    @Apellidos NVARCHAR(80),
    @Telefono NVARCHAR(20) = N'',
    @Correo NVARCHAR(100) = N''
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Cliente WHERE IdCliente = @IdCliente)
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'El cliente no existe.' AS Mensaje;
        RETURN;
    END

    IF EXISTS (
        SELECT 1 FROM dbo.Cliente
        WHERE Documento = @Documento AND IdCliente <> @IdCliente
    )
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'Ya existe otro cliente con ese documento.' AS Mensaje;
        RETURN;
    END

    UPDATE dbo.Cliente
    SET Documento = @Documento,
        Nombres = @Nombres,
        Apellidos = @Apellidos,
        Telefono = NULLIF(@Telefono, N''),
        Correo = NULLIF(@Correo, N'')
    WHERE IdCliente = @IdCliente;

    SELECT CAST(1 AS BIT) AS Exito, N'Cliente actualizado correctamente.' AS Mensaje;
END
GO
