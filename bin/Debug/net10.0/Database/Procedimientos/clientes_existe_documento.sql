/*
    Sirve para: Comprueba si un documento ya pertenece a otro cliente.
*/

CREATE OR ALTER PROCEDURE dbo.sp_Clientes_ExisteDocumento
    @Documento NVARCHAR(20),
    @ExcluirId INT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CAST(CASE WHEN EXISTS (
        SELECT 1 FROM dbo.Cliente
        WHERE Documento = @Documento
          AND (@ExcluirId = 0 OR IdCliente <> @ExcluirId)
    ) THEN 1 ELSE 0 END AS BIT) AS Existe;
END
GO
