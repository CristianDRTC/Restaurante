/*
    Sirve para: Busca un cliente por su identificador.
*/

CREATE OR ALTER PROCEDURE dbo.sp_Clientes_Obtener
    @IdCliente INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdCliente, Documento, Nombres, Apellidos, Telefono, Correo, FechaRegistro, Activo
    FROM dbo.Cliente
    WHERE IdCliente = @IdCliente;
END
GO
