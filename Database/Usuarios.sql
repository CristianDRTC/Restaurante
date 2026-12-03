-- Procedimientos almacenados para Usuarios
-- Cada procedimiento devuelve un ResultadoOperacion con Exito/Mensaje
-- o ResultadoExiste/ResultadoConteo para validaciones y conteos

-- LISTAR: Devuelve todos los usuarios del sistema con su rol y estado
CREATE OR ALTER PROCEDURE dbo.sp_Usuarios_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdUsuario, NombreUsuario, Rol, Activo
    FROM dbo.Usuario
    ORDER BY NombreUsuario;
END
GO

-- OBTENER POR NOMBRE: Busca un usuario por su nombre de usuario.
-- Se usa en el login para verificar credenciales.
CREATE OR ALTER PROCEDURE dbo.sp_Usuarios_ObtenerPorNombre
    @NombreUsuario NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdUsuario, NombreUsuario, Clave, Rol, Activo
    FROM dbo.Usuario
    WHERE NombreUsuario = @NombreUsuario;
END
GO

-- EXISTE: Verifica si un nombre de usuario ya está en uso.
-- Devuelve un ResultadoExiste con un campo Existe (bit).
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

-- CREAR: Crea una nueva cuenta de usuario con nombre, clave y rol.
-- Valida que el nombre de usuario no exista antes de insertar.
-- Devuelve Exito/Mensaje.
CREATE OR ALTER PROCEDURE dbo.sp_Usuarios_Crear
    @NombreUsuario NVARCHAR(50),
    @Clave NVARCHAR(255),
    @Rol NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE NombreUsuario = @NombreUsuario)
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'Ese nombre de usuario ya está en uso.' AS Mensaje;
        RETURN;
    END

    INSERT INTO dbo.Usuario (NombreUsuario, Clave, Rol, Activo)
    VALUES (@NombreUsuario, @Clave, @Rol, 1);

    SELECT CAST(1 AS BIT) AS Exito, N'Cuenta creada correctamente.' AS Mensaje;
END
GO

-- CAMBIAR ESTADO: Activa o desactiva un usuario (invierte el valor actual).
-- No permite desactivar tu propia cuenta (el controlador lo impedirá).
CREATE OR ALTER PROCEDURE dbo.sp_Usuarios_CambiarEstado
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdUsuario = @IdUsuario)
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'El usuario no existe.' AS Mensaje;
        RETURN;
    END

    UPDATE dbo.Usuario
    SET Activo = CASE WHEN Activo = 1 THEN 0 ELSE 1 END
    WHERE IdUsuario = @IdUsuario;

    SELECT CAST(1 AS BIT) AS Exito, N'Estado del usuario actualizado.' AS Mensaje;
END
GO

-- CAMBIAR ROL: Cambia el rol de un usuario entre Admin y Usuario.
-- No permite cambiar el rol de tu propia cuenta mientras estás conectado.
CREATE OR ALTER PROCEDURE dbo.sp_Usuarios_CambiarRol
    @IdUsuario INT,
    @Rol NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    IF @Rol NOT IN (N'Admin', N'Usuario')
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'Rol no válido.' AS Mensaje;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdUsuario = @IdUsuario)
    BEGIN
        SELECT CAST(0 AS BIT) AS Exito, N'El usuario no existe.' AS Mensaje;
        RETURN;
    END

    UPDATE dbo.Usuario SET Rol = @Rol WHERE IdUsuario = @IdUsuario;

    SELECT CAST(1 AS BIT) AS Exito, N'Rol actualizado correctamente.' AS Mensaje;
END
GO