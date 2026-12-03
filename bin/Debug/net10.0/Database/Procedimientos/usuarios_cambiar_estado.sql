/*
    Sirve para: Activa o desactiva una cuenta de usuario.
*/

CREATE OR ALTER PROCEDURE dbo.sp_Usuarios_CambiarEstado
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdUsuario = @IdUsuario)
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'El usuario no existe.' AS Mensaje;
        RETURN;
    END

    UPDATE dbo.Usuario
    SET Activo = CASE WHEN Activo = 1 THEN 0 ELSE 1 END
    WHERE IdUsuario = @IdUsuario;

    SELECT CAST(1 AS BIT) AS Exito, N'Estado del usuario actualizado.' AS Mensaje;
END
GO
