/*
    Sirve para: Comprueba si un nombre de usuario ya está registrado.
*/

CREATE OR ALTER PROCEDURE dbo.sp_Usuarios_Existe
    @NombreUsuario NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CAST(CASE WHEN EXISTS (
        SELECT 1 FROM dbo.Usuario WHERE NombreUsuario = @NombreUsuario
    ) THEN 1 ELSE 0 END AS BIT) AS Existe;
END
GO
