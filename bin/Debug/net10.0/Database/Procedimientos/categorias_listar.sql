/*
    Sirve para: Lista las categorías activas de la carta.
*/

CREATE OR ALTER PROCEDURE dbo.sp_Categorias_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdCategoria, Nombre, Descripcion, Activo
    FROM dbo.Categoria
    WHERE Activo = 1
    ORDER BY Nombre;
END
GO
