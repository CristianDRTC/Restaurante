/*
    Crea la tabla donde se guardan las reservas con los datos del cliente,
    la mesa elegida y la fecha y hora de llegada.
*/
IF OBJECT_ID(N'dbo.Reserva', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Reserva
    (
        IdReserva INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Reserva PRIMARY KEY,
        IdMesa INT NOT NULL,
        Nombre NVARCHAR(100) NOT NULL,
        Documento NVARCHAR(20) NOT NULL CONSTRAINT DF_Reserva_Documento DEFAULT (N''),
        Nombres NVARCHAR(80) NOT NULL CONSTRAINT DF_Reserva_Nombres DEFAULT (N''),
        Apellidos NVARCHAR(80) NOT NULL CONSTRAINT DF_Reserva_Apellidos DEFAULT (N''),
        Telefono NVARCHAR(20) NOT NULL,
        Correo NVARCHAR(100) NULL,
        Fecha DATE NOT NULL,
        Hora TIME(0) NOT NULL,
        Personas INT NOT NULL,
        Nota NVARCHAR(300) NULL,
        Estado NVARCHAR(20) NOT NULL CONSTRAINT DF_Reserva_Estado DEFAULT (N'Pendiente'),
        IdCliente INT NULL,
        FechaCreacion DATETIME2 NOT NULL CONSTRAINT DF_Reserva_FechaCreacion DEFAULT (SYSDATETIME()),
        CONSTRAINT FK_Reserva_Mesa FOREIGN KEY (IdMesa) REFERENCES dbo.Mesa(IdMesa),
        CONSTRAINT CK_Reserva_Personas CHECK (Personas > 0),
        CONSTRAINT CK_Reserva_Estado CHECK (Estado IN (N'Pendiente', N'Confirmada', N'Completada', N'Cancelada'))
    );

    CREATE INDEX IX_Reserva_Mesa_Fecha_Hora ON dbo.Reserva(IdMesa, Fecha, Hora);
END
GO

IF COL_LENGTH(N'dbo.Reserva', N'Documento') IS NULL
    ALTER TABLE dbo.Reserva ADD Documento NVARCHAR(20) NOT NULL CONSTRAINT DF_Reserva_Documento DEFAULT (N'');
GO

IF COL_LENGTH(N'dbo.Reserva', N'Nombres') IS NULL
    ALTER TABLE dbo.Reserva ADD Nombres NVARCHAR(80) NOT NULL CONSTRAINT DF_Reserva_Nombres DEFAULT (N'');
GO

IF COL_LENGTH(N'dbo.Reserva', N'Apellidos') IS NULL
    ALTER TABLE dbo.Reserva ADD Apellidos NVARCHAR(80) NOT NULL CONSTRAINT DF_Reserva_Apellidos DEFAULT (N'');
GO

IF COL_LENGTH(N'dbo.Reserva', N'Estado') IS NULL
    ALTER TABLE dbo.Reserva ADD Estado NVARCHAR(20) NOT NULL CONSTRAINT DF_Reserva_Estado DEFAULT (N'Pendiente');
GO

IF COL_LENGTH(N'dbo.Reserva', N'IdCliente') IS NULL
    ALTER TABLE dbo.Reserva ADD IdCliente INT NULL;
GO

UPDATE dbo.Reserva
SET Nombres = LEFT(Nombre, 80)
WHERE Nombres = N'' AND Nombre <> N'';
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Reserva_Cliente')
    ALTER TABLE dbo.Reserva
    ADD CONSTRAINT FK_Reserva_Cliente FOREIGN KEY (IdCliente) REFERENCES dbo.Cliente(IdCliente);
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Reserva_Estado')
    ALTER TABLE dbo.Reserva
    ADD CONSTRAINT CK_Reserva_Estado CHECK (Estado IN (N'Pendiente', N'Confirmada', N'Completada', N'Cancelada'));
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Reserva_Personas')
    ALTER TABLE dbo.Reserva
    ADD CONSTRAINT CK_Reserva_Personas CHECK (Personas > 0);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Reserva_Mesa_Fecha_Hora' AND object_id = OBJECT_ID(N'dbo.Reserva'))
    CREATE INDEX IX_Reserva_Mesa_Fecha_Hora ON dbo.Reserva(IdMesa, Fecha, Hora);
GO