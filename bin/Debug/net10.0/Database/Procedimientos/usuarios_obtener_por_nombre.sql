/*
    Sirve para: Busca una cuenta por su nombre para iniciar sesión.
*/

CREATE OR ALTER PROCEDURE dbo.sp_Usuarios_ObtenerPorNombre
    @NombreUsuario NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdUsuario, NombreUsuario, Clave, Rol, Activo
    FROM dbo.Usuario
    WHERE NombreUsuario = @NombreUsuario;
END
GO
