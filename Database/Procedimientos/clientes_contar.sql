/*
    Sirve para: Cuenta los clientes registrados.
*/

CREATE OR ALTER PROCEDURE dbo.sp_Clientes_Contar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS Total FROM dbo.Cliente;
END
GO
