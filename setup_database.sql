IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = N'ParqueosDB')
BEGIN
    CREATE DATABASE [ParqueosDB];
END
GO

USE [ParqueosDB];
GO

-- Drop Constraints & Tables if existing
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Factura]') AND type in (N'U'))
    DROP TABLE [dbo].[Factura];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[IngresoVehiculo]') AND type in (N'U'))
    DROP TABLE [dbo].[IngresoVehiculo];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Vehiculo]') AND type in (N'U'))
    DROP TABLE [dbo].[Vehiculo];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EspacioParqueo]') AND type in (N'U'))
    DROP TABLE [dbo].[EspacioParqueo];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Tarifa]') AND type in (N'U'))
    DROP TABLE [dbo].[Tarifa];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Parqueo]') AND type in (N'U'))
    DROP TABLE [dbo].[Parqueo];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TipoVehiculo]') AND type in (N'U'))
    DROP TABLE [dbo].[TipoVehiculo];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Cliente]') AND type in (N'U'))
    DROP TABLE [dbo].[Cliente];
GO

-- 1. Tabla Cliente
CREATE TABLE [dbo].[Cliente] (
    [ClienteId] INT IDENTITY(1,1) NOT NULL,
    [Nombre] NVARCHAR(100) NOT NULL,
    [Apellidos] NVARCHAR(100) NOT NULL,
    [Cedula] NVARCHAR(20) NOT NULL,
    [Telefono] NVARCHAR(20) NULL,
    [Correo] NVARCHAR(100) NULL,
    [Activo] BIT NOT NULL CONSTRAINT [DF_Cliente_Activo] DEFAULT (1),
    [RowVer] ROWVERSION NOT NULL,
    CONSTRAINT [PK_Cliente] PRIMARY KEY CLUSTERED ([ClienteId] ASC),
    CONSTRAINT [UQ_Cliente_Cedula] UNIQUE ([Cedula])
);
GO

-- 2. Tabla TipoVehiculo
CREATE TABLE [dbo].[TipoVehiculo] (
    [TipoVehiculoId] INT IDENTITY(1,1) NOT NULL,
    [Descripcion] NVARCHAR(50) NOT NULL,
    [Activo] BIT NOT NULL CONSTRAINT [DF_TipoVehiculo_Activo] DEFAULT (1),
    [RowVer] ROWVERSION NOT NULL,
    CONSTRAINT [PK_TipoVehiculo] PRIMARY KEY CLUSTERED ([TipoVehiculoId] ASC),
    CONSTRAINT [UQ_TipoVehiculo] UNIQUE ([Descripcion])
);
GO

-- 3. Tabla Parqueo
CREATE TABLE [dbo].[Parqueo] (
    [ParqueoId] INT IDENTITY(1,1) NOT NULL,
    [NombreParqueo] NVARCHAR(100) NOT NULL,
    [Direccion] NVARCHAR(200) NOT NULL,
    [Telefono] NVARCHAR(20) NULL,
    [CapacidadTotal] INT NOT NULL,
    [Activo] BIT NOT NULL CONSTRAINT [DF_Parqueo_Activo] DEFAULT (1),
    [RowVer] ROWVERSION NOT NULL,
    CONSTRAINT [PK_Parqueo] PRIMARY KEY CLUSTERED ([ParqueoId] ASC),
    CONSTRAINT [CK_Parqueo_Capacidad] CHECK ([CapacidadTotal] > 0)
);
GO

-- 4. Tabla EspacioParqueo
CREATE TABLE [dbo].[EspacioParqueo] (
    [EspacioId] INT IDENTITY(1,1) NOT NULL,
    [ParqueoId] INT NOT NULL,
    [NumeroEspacio] NVARCHAR(20) NOT NULL,
    [Disponible] BIT NOT NULL CONSTRAINT [DF_EspacioParqueo_Disponible] DEFAULT (1),
    [Activo] BIT NOT NULL CONSTRAINT [DF_EspacioParqueo_Activo] DEFAULT (1),
    [RowVer] ROWVERSION NOT NULL,
    CONSTRAINT [PK_EspacioParqueo] PRIMARY KEY CLUSTERED ([EspacioId] ASC),
    CONSTRAINT [FK_EspacioParqueo_Parqueo] FOREIGN KEY ([ParqueoId]) REFERENCES [dbo].[Parqueo] ([ParqueoId]),
    CONSTRAINT [UQ_Espacio] UNIQUE ([ParqueoId], [NumeroEspacio])
);
GO

-- 5. Tabla Tarifa
CREATE TABLE [dbo].[Tarifa] (
    [TarifaId] INT IDENTITY(1,1) NOT NULL,
    [TipoVehiculoId] INT NOT NULL,
    [Descripcion] NVARCHAR(100) NOT NULL,
    [MontoHora] DECIMAL(18,2) NOT NULL,
    [Activo] BIT NOT NULL CONSTRAINT [DF_Tarifa_Activo] DEFAULT (1),
    [RowVer] ROWVERSION NOT NULL,
    CONSTRAINT [PK_Tarifa] PRIMARY KEY CLUSTERED ([TarifaId] ASC),
    CONSTRAINT [FK_Tarifa_TipoVehiculo] FOREIGN KEY ([TipoVehiculoId]) REFERENCES [dbo].[TipoVehiculo] ([TipoVehiculoId]),
    CONSTRAINT [CK_Tarifa_Monto] CHECK ([MontoHora] > 0)
);
GO

-- 6. Tabla Vehiculo
CREATE TABLE [dbo].[Vehiculo] (
    [VehiculoId] INT IDENTITY(1,1) NOT NULL,
    [ClienteId] INT NOT NULL,
    [TipoVehiculoId] INT NOT NULL,
    [Placa] NVARCHAR(20) NOT NULL,
    [Marca] NVARCHAR(50) NOT NULL,
    [Modelo] NVARCHAR(50) NULL,
    [Color] NVARCHAR(30) NULL,
    [Activo] BIT NOT NULL CONSTRAINT [DF_Vehiculo_Activo] DEFAULT (1),
    [RowVer] ROWVERSION NOT NULL,
    CONSTRAINT [PK_Vehiculo] PRIMARY KEY CLUSTERED ([VehiculoId] ASC),
    CONSTRAINT [FK_Vehiculo_Cliente] FOREIGN KEY ([ClienteId]) REFERENCES [dbo].[Cliente] ([ClienteId]),
    CONSTRAINT [FK_Vehiculo_TipoVehiculo] FOREIGN KEY ([TipoVehiculoId]) REFERENCES [dbo].[TipoVehiculo] ([TipoVehiculoId]),
    CONSTRAINT [UQ_Vehiculo_Placa] UNIQUE ([Placa])
);
GO

-- 7. Tabla IngresoVehiculo
CREATE TABLE [dbo].[IngresoVehiculo] (
    [IngresoId] INT IDENTITY(1,1) NOT NULL,
    [VehiculoId] INT NOT NULL,
    [EspacioId] INT NOT NULL,
    [FechaIngreso] DATETIME NOT NULL CONSTRAINT [DF_IngresoVehiculo_FechaIngreso] DEFAULT (GETDATE()),
    [FechaSalida] DATETIME NULL,
    [Estado] NVARCHAR(20) NOT NULL CONSTRAINT [DF_IngresoVehiculo_Estado] DEFAULT ('ACTIVO'),
    [RowVer] ROWVERSION NOT NULL,
    CONSTRAINT [PK_IngresoVehiculo] PRIMARY KEY CLUSTERED ([IngresoId] ASC),
    CONSTRAINT [FK_IngresoVehiculo_Vehiculo] FOREIGN KEY ([VehiculoId]) REFERENCES [dbo].[Vehiculo] ([VehiculoId]),
    CONSTRAINT [FK_IngresoVehiculo_EspacioParqueo] FOREIGN KEY ([EspacioId]) REFERENCES [dbo].[EspacioParqueo] ([EspacioId])
);
GO

-- 8. Tabla Factura
CREATE TABLE [dbo].[Factura] (
    [FacturaId] INT IDENTITY(1,1) NOT NULL,
    [IngresoId] INT NOT NULL,
    [FechaFactura] DATETIME NOT NULL CONSTRAINT [DF_Factura_FechaFactura] DEFAULT (GETDATE()),
    [HorasCobradas] INT NOT NULL,
    [MontoTotal] DECIMAL(18,2) NOT NULL,
    [RowVer] ROWVERSION NOT NULL,
    CONSTRAINT [PK_Factura] PRIMARY KEY CLUSTERED ([FacturaId] ASC),
    CONSTRAINT [FK_Factura_IngresoVehiculo] FOREIGN KEY ([IngresoId]) REFERENCES [dbo].[IngresoVehiculo] ([IngresoId]),
    CONSTRAINT [CK_Factura_Monto] CHECK ([MontoTotal] >= 0)
);
GO

-- Datos Semilla (Seed Data)
INSERT INTO [dbo].[TipoVehiculo] ([Descripcion]) VALUES
(N'Automóvil'),
(N'Motocicleta'),
(N'Camioneta / SUV');

INSERT INTO [dbo].[Parqueo] ([NombreParqueo], [Direccion], [Telefono], [CapacidadTotal]) VALUES
(N'Parqueo Central San José', N'Av. Segunda, Calle 3, San José', N'+506 2222-1111', 10);

INSERT INTO [dbo].[EspacioParqueo] ([ParqueoId], [NumeroEspacio], [Disponible]) VALUES
(1, N'A-01', 1),
(1, N'A-02', 1),
(1, N'A-03', 1),
(1, N'A-04', 1),
(1, N'A-05', 1),
(1, N'B-01', 1),
(1, N'B-02', 1),
(1, N'B-03', 1),
(1, N'B-04', 1),
(1, N'B-05', 1);

INSERT INTO [dbo].[Tarifa] ([TipoVehiculoId], [Descripcion], [MontoHora]) VALUES
(1, N'Tarifa Estándar Automóvil', 1200.00),
(2, N'Tarifa Motocicleta', 600.00),
(3, N'Tarifa Camioneta/SUV', 1500.00);

INSERT INTO [dbo].[Cliente] ([Nombre], [Apellidos], [Cedula], [Telefono], [Correo]) VALUES
(N'Juan', N'Pérez Gómez', N'109870654', N'8888-1234', N'juan.perez@example.com'),
(N'María', N'Rodríguez Mora', N'205430987', N'8765-4321', N'maria.rodriguez@example.com');

INSERT INTO [dbo].[Vehiculo] ([ClienteId], [TipoVehiculoId], [Placa], [Marca], [Modelo], [Color]) VALUES
(1, 1, N'ABC-123', N'Toyota', N'Corolla', N'Rojo'),
(2, 3, N'XYZ-789', N'Hyundai', N'Tucson', N'Gris');
GO
