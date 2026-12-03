/*
    Sirve para: Crea una cuenta nueva y evita nombres repetidos.
*/

CREATE OR ALTER PROCEDURE dbo.sp_Usuarios_Crear
    @NombreUsuario NVARCHAR(50),
    @Clave NVARCHAR(255),
    @Rol NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE NombreUsuario = @NombreUsuario)
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'Ese nombre de usuario ya está en uso.' AS Mensaje;
        RETURN;
    END

    INSERT INTO dbo.Usuario (NombreUsuario, Clave, Rol, Activo)
    VALUES (@NombreUsuario, @Clave, @Rol, 1);

    SELECT CAST(1 AS BIT) AS Exito, N'Cuenta creada correctamente.' AS Mensaje;
END
GO
