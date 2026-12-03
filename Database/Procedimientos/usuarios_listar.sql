/*
    Sirve para: Lista los usuarios para el panel de administración.
*/

CREATE OR ALTER PROCEDURE dbo.sp_Usuarios_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdUsuario, NombreUsuario, Rol, Activo
    FROM dbo.Usuario
    ORDER BY NombreUsuario;
END
GO
