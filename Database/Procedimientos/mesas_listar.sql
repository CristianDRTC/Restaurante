/*
    Sirve para: Lista todas las mesas y su estado.
*/

CREATE OR ALTER PROCEDURE dbo.sp_Mesas_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdMesa, Numero, Capacidad, Estado
    FROM dbo.Mesa
    ORDER BY Numero;
END
GO
