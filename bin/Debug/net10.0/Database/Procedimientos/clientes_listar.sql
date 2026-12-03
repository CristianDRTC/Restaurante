/*
    Sirve para: Busca y lista clientes por documento o nombre.
*/

CREATE OR ALTER PROCEDURE dbo.sp_Clientes_Listar
    @Buscar NVARCHAR(100) = N''
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IdCliente, Documento, Nombres, Apellidos, Telefono, Correo, FechaRegistro, Activo
    FROM dbo.Cliente
    WHERE @Buscar = N''
       OR Documento LIKE N'%' + @Buscar + N'%'
       OR Nombres LIKE N'%' + @Buscar + N'%'
       OR Apellidos LIKE N'%' + @Buscar + N'%'
    ORDER BY Apellidos, Nombres;
END
GO
