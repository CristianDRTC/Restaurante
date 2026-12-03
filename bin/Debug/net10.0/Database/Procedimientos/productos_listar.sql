/*
    Sirve para: Lista los productos disponibles de la carta.
*/

CREATE OR ALTER PROCEDURE dbo.sp_Productos_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdProducto, IdCategoria, Nombre, Descripcion, Precio, Disponible
    FROM dbo.Producto
    WHERE Disponible = 1
    ORDER BY IdCategoria, Nombre;
END
GO
