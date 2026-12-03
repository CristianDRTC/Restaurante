/*
    Sirve para: Cambia el rol de una cuenta entre administrador y usuario.
*/

CREATE OR ALTER PROCEDURE dbo.sp_Usuarios_CambiarRol
    @IdUsuario INT,
    @Rol NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    IF @Rol NOT IN (N'Admin', N'Usuario')
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'Rol no válido.' AS Mensaje;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdUsuario = @IdUsuario)
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'El usuario no existe.' AS Mensaje;
        RETURN;
    END

    UPDATE dbo.Usuario SET Rol = @Rol WHERE IdUsuario = @IdUsuario;

    SELECT CAST(1 AS BIT) AS Exito, N'Rol actualizado correctamente.' AS Mensaje;
END
GO
