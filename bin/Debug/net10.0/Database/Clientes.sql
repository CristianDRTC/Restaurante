-- Procedimientos almacenados para Clientes
-- Cada procedimiento devuelve un ResultadoOperacion con Exito/Mensaje
-- o ResultadoExiste/ResultadoConteo para validaciones y conteos

-- LISTAR: Devuelve todos los clientes, con búsqueda opcional por documento, nombre o apellido.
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

-- OBTENER: Devuelve los datos de un cliente específico por su ID.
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

-- EXISTE DOCUMENTO: Verifica si un documento ya está registrado en el sistema.
-- Puede excluir un ID específico (para permitir editar sin duplicados).
-- Devuelve un ResultadoExiste con un campo Existe (bit).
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

-- CREAR: Registra un nuevo cliente con documento, nombres, apellidos, teléfono y correo.
-- Valida que el documento no exista antes de insertar.
-- La fecha de registro se establece automáticamente con SYSDATETIME().
-- Devuelve Exito/Mensaje.
CREATE OR ALTER PROCEDURE dbo.sp_Clientes_Crear
    @Documento NVARCHAR(20),
    @Nombres NVARCHAR(80),
    @Apellidos NVARCHAR(80),
    @Telefono NVARCHAR(20) = N'',
    @Correo NVARCHAR(100) = N''
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.Cliente WHERE Documento = @Documento)
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'Ya existe un cliente con ese documento.' AS Mensaje;
        RETURN;
    END

    INSERT INTO dbo.Cliente (Documento, Nombres, Apellidos, Telefono, Correo, FechaRegistro, Activo)
    VALUES (@Documento, @Nombres, @Apellidos, NULLIF(@Telefono, N''), NULLIF(@Correo, N''), SYSDATETIME(), 1);

    SELECT CAST(1 AS BIT) AS Exito, N'Cliente registrado correctamente.' AS Mensaje;
END
GO

-- ACTUALIZAR: Actualiza los datos de un cliente existente.
-- Valida que el cliente exista y que el documento no esté duplicado en otro registro.
CREATE OR ALTER PROCEDURE dbo.sp_Clientes_Actualizar
    @IdCliente INT,
    @Documento NVARCHAR(20),
    @Nombres NVARCHAR(80),
    @Apellidos NVARCHAR(80),
    @Telefono NVARCHAR(20) = N'',
    @Correo NVARCHAR(100) = N''
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Cliente WHERE IdCliente = @IdCliente)
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'El cliente no existe.' AS Mensaje;
        RETURN;
    END

    IF EXISTS (
        SELECT 1 FROM dbo.Cliente
        WHERE Documento = @Documento AND IdCliente <> @IdCliente
    )
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'Ya existe otro cliente con ese documento.' AS Mensaje;
        RETURN;
    END

    UPDATE dbo.Cliente
    SET Documento = @Documento,
        Nombres = @Nombres,
        Apellidos = @Apellidos,
        Telefono = NULLIF(@Telefono, N''),
        Correo = NULLIF(@Correo, N')
    WHERE IdCliente = @IdCliente;

    SELECT CAST(1 AS BIT) AS Exito, N'Cliente actualizado correctamente.' AS Mensaje;
END
GO

-- CAMBIAR ESTADO: Activa o desactiva un cliente sin borrar su historial.
CREATE OR ALTER PROCEDURE dbo.sp_Clientes_CambiarEstado
    @IdCliente INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Cliente WHERE IdCliente = @IdCliente)
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'El cliente no existe.' AS Mensaje;
        RETURN;
    END

    UPDATE dbo.Cliente
    SET Activo = CASE WHEN Activo = 1 THEN 0 ELSE 1 END
    WHERE IdCliente = @IdCliente;

    SELECT CAST(1 AS BIT) AS Exito, N'Estado del cliente actualizado.' AS Mensaje;
END
GO

-- CONTAR: Devuelve el total de clientes registrados en el sistema.
CREATE OR ALTER PROCEDURE dbo.sp_Clientes_Contar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS Total FROM dbo.Cliente;
END
GO