/*
    Sirve para: Registra un cliente nuevo.
*/

CREATE OR ALTER PROCEDURE dbo.sp_Clientes_Crear
    @Documento NVARCHAR(20),
    @Nombres NVARCHAR(80),
    @Apellidos NVARCHAR(80),
    @Telefono NVARCHAR(20) = N'',
    @Correo NVARCHAR(100) = N''
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.Cliente WHERE Documento = @Documento)
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'Ya existe un cliente con ese documento.' AS Mensaje;
        RETURN;
    END

    INSERT INTO dbo.Cliente (Documento, Nombres, Apellidos, Telefono, Correo, FechaRegistro, Activo)
    VALUES (@Documento, @Nombres, @Apellidos, NULLIF(@Telefono, N''), NULLIF(@Correo, N''), SYSDATETIME(), 1);

    SELECT CAST(1 AS BIT) AS Exito, N'Cliente registrado correctamente.' AS Mensaje;
END
GO
