CREATE DATABASE TecniHogarDB;
USE TecniHogarDB;
GO

CREATE SEQUENCE dbo.SeqReserva AS INT START WITH 1 INCREMENT BY 1;

CREATE TABLE dbo.Rol (
    IdRol TINYINT NOT NULL CONSTRAINT PK_Rol PRIMARY KEY,
    Nombre VARCHAR(20) NOT NULL,
    Descripcion NVARCHAR(100) NULL,
    CONSTRAINT UQ_Rol_Nombre UNIQUE (Nombre)
);
GO
CREATE TABLE dbo.Usuario (
    IdUsuario INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Usuario PRIMARY KEY,
    IdRol TINYINT NOT NULL,
    Correo VARCHAR(120) NOT NULL,
    ClaveHash VARBINARY(64) NOT NULL,
    ClaveSalt VARBINARY(32) NOT NULL,
    Nombres NVARCHAR(80) NOT NULL,
    Apellidos NVARCHAR(80) NOT NULL,
    TipoDocumento CHAR(3) NOT NULL,
    NumeroDocumento VARCHAR(15) NOT NULL,
    Telefono VARCHAR(15) NOT NULL,
    Estado VARCHAR(12) NOT NULL,
    MotivoSuspension NVARCHAR(200) NULL,
    FechaRegistro DATETIME2(0) NOT NULL CONSTRAINT DF_Usuario_FechaRegistro DEFAULT (SYSDATETIME()),
    UltimoAcceso DATETIME2(0) NULL,
    CONSTRAINT FK_Usuario_IdRol FOREIGN KEY (IdRol) REFERENCES dbo.Rol(IdRol),
    CONSTRAINT UQ_Usuario_Correo UNIQUE (Correo),
    CONSTRAINT CK_Usuario_TipoDocumento CHECK (TipoDocumento IN ('DNI','CE','PAS')),
    CONSTRAINT CK_Usuario_Estado CHECK (Estado IN ('ACTIVO','PENDIENTE','SUSPENDIDO','INACTIVO')),
    CONSTRAINT UQ_Usuario_Documento UNIQUE (TipoDocumento, NumeroDocumento)
);
GO
CREATE TABLE dbo.Departamento (
    IdDepartamento CHAR(2) NOT NULL CONSTRAINT PK_Departamento PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL,
    CONSTRAINT UQ_Departamento_Nombre UNIQUE (Nombre)
);
GO
CREATE TABLE dbo.Provincia (
    IdProvincia CHAR(4) NOT NULL CONSTRAINT PK_Provincia PRIMARY KEY,
    IdDepartamento CHAR(2) NOT NULL,
    Nombre NVARCHAR(60) NOT NULL,
    CONSTRAINT FK_Provincia_IdDepartamento FOREIGN KEY (IdDepartamento) REFERENCES dbo.Departamento(IdDepartamento)
);
GO
CREATE TABLE dbo.Distrito (
    IdDistrito CHAR(6) NOT NULL CONSTRAINT PK_Distrito PRIMARY KEY,
    IdProvincia CHAR(4) NOT NULL,
    Nombre NVARCHAR(60) NOT NULL,
    Latitud DECIMAL(9,6) NOT NULL,
    Longitud DECIMAL(9,6) NOT NULL,
    CargoDesplazamiento DECIMAL(8,2) NOT NULL CONSTRAINT DF_Distrito_CargoDesplazamiento DEFAULT (0),
    EsCobertura BIT NOT NULL CONSTRAINT DF_Distrito_EsCobertura DEFAULT (0),
    Estado BIT NOT NULL CONSTRAINT DF_Distrito_Estado DEFAULT (1),
    CONSTRAINT FK_Distrito_IdProvincia FOREIGN KEY (IdProvincia) REFERENCES dbo.Provincia(IdProvincia)
);
GO
CREATE TABLE dbo.Cliente (
    IdCliente INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Cliente PRIMARY KEY,
    IdUsuario INT NOT NULL,
    Direccion NVARCHAR(200) NOT NULL,
    IdDistrito CHAR(6) NOT NULL,
    Referencia NVARCHAR(150) NULL,
    Latitud DECIMAL(9,6) NULL,
    Longitud DECIMAL(9,6) NULL,
    CONSTRAINT FK_Cliente_IdUsuario FOREIGN KEY (IdUsuario) REFERENCES dbo.Usuario(IdUsuario),
    CONSTRAINT UQ_Cliente_IdUsuario UNIQUE (IdUsuario),
    CONSTRAINT FK_Cliente_IdDistrito FOREIGN KEY (IdDistrito) REFERENCES dbo.Distrito(IdDistrito)
);
GO
CREATE TABLE dbo.Especialidad (
    IdEspecialidad INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Especialidad PRIMARY KEY,
    Nombre NVARCHAR(60) NOT NULL,
    Descripcion NVARCHAR(200) NULL,
    Icono VARCHAR(40) NULL,
    Estado BIT NOT NULL CONSTRAINT DF_Especialidad_Estado DEFAULT (1),
    CONSTRAINT UQ_Especialidad_Nombre UNIQUE (Nombre)
);
GO
CREATE TABLE dbo.Tecnico (
    IdTecnico INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Tecnico PRIMARY KEY,
    IdUsuario INT NOT NULL,
    AniosExperiencia TINYINT NOT NULL,
    Descripcion NVARCHAR(500) NOT NULL,
    FotoRuta VARCHAR(250) NULL,
    EstadoVerificacion VARCHAR(12) NOT NULL CONSTRAINT DF_Tecnico_EstadoVerificacion DEFAULT ('PENDIENTE'),
    FechaVerificacion DATETIME2(0) NULL,
    IdUsuarioVerificador INT NULL,
    Latitud DECIMAL(9,6) NULL,
    Longitud DECIMAL(9,6) NULL,
    PuntajePromedio DECIMAL(3,2) NOT NULL CONSTRAINT DF_Tecnico_PuntajePromedio DEFAULT (0),
    TotalCalificaciones INT NOT NULL CONSTRAINT DF_Tecnico_TotalCalificaciones DEFAULT (0),
    CONSTRAINT FK_Tecnico_IdUsuario FOREIGN KEY (IdUsuario) REFERENCES dbo.Usuario(IdUsuario),
    CONSTRAINT UQ_Tecnico_IdUsuario UNIQUE (IdUsuario),
    CONSTRAINT CK_Tecnico_EstadoVerificacion CHECK (EstadoVerificacion IN ('PENDIENTE','EN_REVISION','OBSERVADO','VERIFICADO','RECHAZADO')),
    CONSTRAINT FK_Tecnico_IdUsuarioVerificador FOREIGN KEY (IdUsuarioVerificador) REFERENCES dbo.Usuario(IdUsuario)
);
GO
CREATE TABLE dbo.TecnicoEspecialidad (
    IdTecnico INT NOT NULL,
    IdEspecialidad INT NOT NULL,
    CONSTRAINT PK_TecnicoEspecialidad PRIMARY KEY (IdTecnico, IdEspecialidad),
    CONSTRAINT FK_TecnicoEspecialidad_IdTecnico FOREIGN KEY (IdTecnico) REFERENCES dbo.Tecnico(IdTecnico),
    CONSTRAINT FK_TecnicoEspecialidad_IdEspecialidad FOREIGN KEY (IdEspecialidad) REFERENCES dbo.Especialidad(IdEspecialidad)
);
GO
CREATE TABLE dbo.TecnicoDistrito (
    IdTecnico INT NOT NULL,
    IdDistrito CHAR(6) NOT NULL,
    CONSTRAINT PK_TecnicoDistrito PRIMARY KEY (IdTecnico, IdDistrito),
    CONSTRAINT FK_TecnicoDistrito_IdTecnico FOREIGN KEY (IdTecnico) REFERENCES dbo.Tecnico(IdTecnico),
    CONSTRAINT FK_TecnicoDistrito_IdDistrito FOREIGN KEY (IdDistrito) REFERENCES dbo.Distrito(IdDistrito)
);
GO
CREATE TABLE dbo.DocumentoTecnico (
    IdDocumento INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DocumentoTecnico PRIMARY KEY,
    IdTecnico INT NOT NULL,
    TipoDocumento VARCHAR(15) NOT NULL,
    NombreOriginal NVARCHAR(150) NOT NULL,
    RutaArchivo VARCHAR(250) NOT NULL,
    ContentType VARCHAR(60) NOT NULL,
    TamanoBytes INT NOT NULL,
    Estado VARCHAR(10) NOT NULL CONSTRAINT DF_DocumentoTecnico_Estado DEFAULT ('PENDIENTE'),
    Observacion NVARCHAR(250) NULL,
    FechaSubida DATETIME2(0) NOT NULL CONSTRAINT DF_DocumentoTecnico_FechaSubida DEFAULT (SYSDATETIME()),
    FechaRevision DATETIME2(0) NULL,
    IdUsuarioRevisor INT NULL,
    CONSTRAINT FK_DocumentoTecnico_IdTecnico FOREIGN KEY (IdTecnico) REFERENCES dbo.Tecnico(IdTecnico),
    CONSTRAINT CK_DocumentoTecnico_TipoDocumento CHECK (TipoDocumento IN ('DNI','ANTECEDENTES','CERTIFICADO','FOTO')),
    CONSTRAINT CK_DocumentoTecnico_Estado CHECK (Estado IN ('PENDIENTE','APROBADO','RECHAZADO')),
    CONSTRAINT FK_DocumentoTecnico_IdUsuarioRevisor FOREIGN KEY (IdUsuarioRevisor) REFERENCES dbo.Usuario(IdUsuario)
);
GO
CREATE TABLE dbo.Servicio (
    IdServicio INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Servicio PRIMARY KEY,
    IdEspecialidad INT NOT NULL,
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(300) NULL,
    PrecioBase DECIMAL(10,2) NOT NULL,
    DuracionMinutos SMALLINT NOT NULL,
    Estado BIT NOT NULL CONSTRAINT DF_Servicio_Estado DEFAULT (1),
    CONSTRAINT FK_Servicio_IdEspecialidad FOREIGN KEY (IdEspecialidad) REFERENCES dbo.Especialidad(IdEspecialidad),
    CONSTRAINT CK_Servicio_PrecioBase CHECK (PrecioBase > 0),
    CONSTRAINT CK_Servicio_DuracionMinutos CHECK (DuracionMinutos > 0),
    CONSTRAINT UQ_Servicio_Nombre UNIQUE (IdEspecialidad, Nombre)
);
GO
CREATE TABLE dbo.Material (
    IdMaterial INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Material PRIMARY KEY,
    Codigo VARCHAR(20) NOT NULL,
    IdEspecialidad INT NOT NULL,
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(250) NULL,
    UnidadMedida VARCHAR(20) NOT NULL,
    PrecioUnitario DECIMAL(10,2) NOT NULL,
    Stock INT NOT NULL CONSTRAINT DF_Material_Stock DEFAULT (0),
    StockMinimo INT NOT NULL CONSTRAINT DF_Material_StockMinimo DEFAULT (0),
    Estado BIT NOT NULL CONSTRAINT DF_Material_Estado DEFAULT (1),
    CONSTRAINT UQ_Material_Codigo UNIQUE (Codigo),
    CONSTRAINT FK_Material_IdEspecialidad FOREIGN KEY (IdEspecialidad) REFERENCES dbo.Especialidad(IdEspecialidad),
    CONSTRAINT CK_Material_PrecioUnitario CHECK (PrecioUnitario > 0),
    CONSTRAINT CK_Material_Stock CHECK (Stock >= 0)
);
GO
CREATE TABLE dbo.Disponibilidad (
    IdDisponibilidad INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Disponibilidad PRIMARY KEY,
    IdTecnico INT NOT NULL,
    DiaSemana TINYINT NOT NULL,
    HoraInicio TIME(0) NOT NULL,
    HoraFin TIME(0) NOT NULL,
    Estado BIT NOT NULL CONSTRAINT DF_Disponibilidad_Estado DEFAULT (1),
    CONSTRAINT FK_Disponibilidad_IdTecnico FOREIGN KEY (IdTecnico) REFERENCES dbo.Tecnico(IdTecnico),
    CONSTRAINT CK_Disponibilidad_DiaSemana CHECK (DiaSemana BETWEEN 1 AND 7),
    CONSTRAINT CK_Disponibilidad_Horas CHECK (HoraFin > HoraInicio)
);
GO
CREATE TABLE dbo.BloqueoAgenda (
    IdBloqueo INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_BloqueoAgenda PRIMARY KEY,
    IdTecnico INT NOT NULL,
    Fecha DATE NOT NULL,
    HoraInicio TIME(0) NOT NULL,
    HoraFin TIME(0) NOT NULL,
    Motivo NVARCHAR(150) NULL,
    CONSTRAINT FK_BloqueoAgenda_IdTecnico FOREIGN KEY (IdTecnico) REFERENCES dbo.Tecnico(IdTecnico),
    CONSTRAINT CK_Bloqueo_Horas CHECK (HoraFin > HoraInicio)
);
GO
CREATE TABLE dbo.EstadoReserva (
    IdEstado TINYINT NOT NULL CONSTRAINT PK_EstadoReserva PRIMARY KEY,
    Nombre VARCHAR(15) NOT NULL,
    Descripcion NVARCHAR(100) NULL,
    CONSTRAINT UQ_EstadoReserva_Nombre UNIQUE (Nombre)
);
GO
CREATE TABLE dbo.Reserva (
    IdReserva INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Reserva PRIMARY KEY,
    NumeroReserva VARCHAR(20) NOT NULL,
    IdCliente INT NOT NULL,
    IdTecnico INT NOT NULL,
    Fecha DATE NOT NULL,
    HoraInicio TIME(0) NOT NULL,
    HoraFin TIME(0) NOT NULL,
    DuracionMinutos SMALLINT NOT NULL,
    DireccionServicio NVARCHAR(200) NOT NULL,
    IdDistrito CHAR(6) NOT NULL,
    Referencia NVARCHAR(150) NULL,
    Latitud DECIMAL(9,6) NULL,
    Longitud DECIMAL(9,6) NULL,
    Subtotal DECIMAL(10,2) NOT NULL,
    CargoDesplazamiento DECIMAL(8,2) NOT NULL,
    IGV DECIMAL(10,2) NOT NULL,
    TotalEstimado DECIMAL(10,2) NOT NULL,
    MontoAnticipo DECIMAL(10,2) NOT NULL,
    CostoFinal DECIMAL(10,2) NULL,
    DetalleCostoFinal NVARCHAR(300) NULL,
    IdEstado TINYINT NOT NULL,
    Observaciones NVARCHAR(300) NULL,
    MotivoCierre NVARCHAR(200) NULL,
    FechaRegistro DATETIME2(0) NOT NULL CONSTRAINT DF_Reserva_FechaRegistro DEFAULT (SYSDATETIME()),
    FechaRespuesta DATETIME2(0) NULL,
    FechaInicioServicio DATETIME2(0) NULL,
    FechaFinServicio DATETIME2(0) NULL,
    CONSTRAINT UQ_Reserva_NumeroReserva UNIQUE (NumeroReserva),
    CONSTRAINT FK_Reserva_IdCliente FOREIGN KEY (IdCliente) REFERENCES dbo.Cliente(IdCliente),
    CONSTRAINT FK_Reserva_IdTecnico FOREIGN KEY (IdTecnico) REFERENCES dbo.Tecnico(IdTecnico),
    CONSTRAINT FK_Reserva_IdDistrito FOREIGN KEY (IdDistrito) REFERENCES dbo.Distrito(IdDistrito),
    CONSTRAINT FK_Reserva_IdEstado FOREIGN KEY (IdEstado) REFERENCES dbo.EstadoReserva(IdEstado),
    CONSTRAINT CK_Reserva_Horas CHECK (HoraFin > HoraInicio),
    INDEX IX_Reserva_Agenda NONCLUSTERED (IdTecnico, Fecha, IdEstado)
);
GO
CREATE TABLE dbo.ReservaServicio (
    IdReservaServicio INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ReservaServicio PRIMARY KEY,
    IdReserva INT NOT NULL,
    IdServicio INT NOT NULL,
    Cantidad SMALLINT NOT NULL,
    PrecioUnitario DECIMAL(10,2) NOT NULL,
    DuracionMinutos SMALLINT NOT NULL,
    Subtotal DECIMAL(10,2) NOT NULL,
    CONSTRAINT FK_ReservaServicio_IdReserva FOREIGN KEY (IdReserva) REFERENCES dbo.Reserva(IdReserva),
    CONSTRAINT FK_ReservaServicio_IdServicio FOREIGN KEY (IdServicio) REFERENCES dbo.Servicio(IdServicio),
    CONSTRAINT CK_ReservaServicio_Cantidad CHECK (Cantidad BETWEEN 1 AND 10),
    CONSTRAINT UQ_ReservaServicio UNIQUE (IdReserva, IdServicio)
);
GO
CREATE TABLE dbo.ReservaMaterial (
    IdReservaMaterial INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ReservaMaterial PRIMARY KEY,
    IdReserva INT NOT NULL,
    IdMaterial INT NOT NULL,
    Cantidad INT NOT NULL,
    PrecioUnitario DECIMAL(10,2) NOT NULL,
    Subtotal DECIMAL(10,2) NOT NULL,
    CONSTRAINT FK_ReservaMaterial_IdReserva FOREIGN KEY (IdReserva) REFERENCES dbo.Reserva(IdReserva),
    CONSTRAINT FK_ReservaMaterial_IdMaterial FOREIGN KEY (IdMaterial) REFERENCES dbo.Material(IdMaterial),
    CONSTRAINT CK_ReservaMaterial_Cantidad CHECK (Cantidad > 0),
    CONSTRAINT UQ_ReservaMaterial UNIQUE (IdReserva, IdMaterial)
);
GO
CREATE TABLE dbo.HistorialEstadoReserva (
    IdHistorial INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_HistorialEstadoReserva PRIMARY KEY,
    IdReserva INT NOT NULL,
    IdEstadoAnterior TINYINT NULL,
    IdEstadoNuevo TINYINT NOT NULL,
    IdUsuario INT NULL,
    Fecha DATETIME2(0) NOT NULL CONSTRAINT DF_HistorialEstadoReserva_Fecha DEFAULT (SYSDATETIME()),
    Comentario NVARCHAR(250) NULL,
    CONSTRAINT FK_HistorialEstadoReserva_IdReserva FOREIGN KEY (IdReserva) REFERENCES dbo.Reserva(IdReserva),
    CONSTRAINT FK_HistorialEstadoReserva_IdEstadoAnterior FOREIGN KEY (IdEstadoAnterior) REFERENCES dbo.EstadoReserva(IdEstado),
    CONSTRAINT FK_HistorialEstadoReserva_IdEstadoNuevo FOREIGN KEY (IdEstadoNuevo) REFERENCES dbo.EstadoReserva(IdEstado),
    CONSTRAINT FK_HistorialEstadoReserva_IdUsuario FOREIGN KEY (IdUsuario) REFERENCES dbo.Usuario(IdUsuario)
);
GO
CREATE TABLE dbo.Pago (
    IdPago INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Pago PRIMARY KEY,
    IdReserva INT NOT NULL,
    TipoPago VARCHAR(10) NOT NULL,
    Metodo VARCHAR(10) NOT NULL,
    Monto DECIMAL(10,2) NOT NULL,
    Estado VARCHAR(10) NOT NULL,
    NumeroOperacion VARCHAR(30) NOT NULL,
    UltimosDigitos CHAR(4) NULL,
    FechaPago DATETIME2(0) NOT NULL CONSTRAINT DF_Pago_FechaPago DEFAULT (SYSDATETIME()),
    IdUsuarioRegistro INT NULL,
    CONSTRAINT FK_Pago_IdReserva FOREIGN KEY (IdReserva) REFERENCES dbo.Reserva(IdReserva),
    CONSTRAINT CK_Pago_TipoPago CHECK (TipoPago IN ('ANTICIPO','SALDO','REEMBOLSO')),
    CONSTRAINT CK_Pago_Metodo CHECK (Metodo IN ('TARJETA','YAPE','PLIN','EFECTIVO')),
    CONSTRAINT CK_Pago_Monto CHECK (Monto > 0),
    CONSTRAINT CK_Pago_Estado CHECK (Estado IN ('APROBADO','RECHAZADO')),
    CONSTRAINT UQ_Pago_NumeroOperacion UNIQUE (NumeroOperacion),
    CONSTRAINT FK_Pago_IdUsuarioRegistro FOREIGN KEY (IdUsuarioRegistro) REFERENCES dbo.Usuario(IdUsuario)
);
GO
CREATE TABLE dbo.Calificacion (
    IdCalificacion INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Calificacion PRIMARY KEY,
    IdReserva INT NOT NULL,
    IdCliente INT NOT NULL,
    IdTecnico INT NOT NULL,
    Puntuacion TINYINT NOT NULL,
    Comentario NVARCHAR(500) NULL,
    Fecha DATETIME2(0) NOT NULL CONSTRAINT DF_Calificacion_Fecha DEFAULT (SYSDATETIME()),
    Visible BIT NOT NULL CONSTRAINT DF_Calificacion_Visible DEFAULT (1),
    CONSTRAINT FK_Calificacion_IdReserva FOREIGN KEY (IdReserva) REFERENCES dbo.Reserva(IdReserva),
    CONSTRAINT UQ_Calificacion_IdReserva UNIQUE (IdReserva),
    CONSTRAINT FK_Calificacion_IdCliente FOREIGN KEY (IdCliente) REFERENCES dbo.Cliente(IdCliente),
    CONSTRAINT FK_Calificacion_IdTecnico FOREIGN KEY (IdTecnico) REFERENCES dbo.Tecnico(IdTecnico),
    CONSTRAINT CK_Calificacion_Puntuacion CHECK (Puntuacion BETWEEN 1 AND 5)
);
GO
CREATE TABLE dbo.Reclamo (
    IdReclamo INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Reclamo PRIMARY KEY,
    Tipo VARCHAR(8) NOT NULL,
    IdReserva INT NOT NULL,
    IdCliente INT NOT NULL,
    IdTecnico INT NULL,
    Detalle NVARCHAR(1000) NOT NULL,
    PedidoConsumidor NVARCHAR(500) NOT NULL,
    Estado VARCHAR(12) NOT NULL CONSTRAINT DF_Reclamo_Estado DEFAULT ('ABIERTO'),
    Respuesta NVARCHAR(1000) NULL,
    IdUsuarioAtiende INT NULL,
    FechaRegistro DATETIME2(0) NOT NULL CONSTRAINT DF_Reclamo_FechaRegistro DEFAULT (SYSDATETIME()),
    FechaRespuesta DATETIME2(0) NULL,
    CONSTRAINT CK_Reclamo_Tipo CHECK (Tipo IN ('RECLAMO','QUEJA')),
    CONSTRAINT FK_Reclamo_IdReserva FOREIGN KEY (IdReserva) REFERENCES dbo.Reserva(IdReserva),
    CONSTRAINT FK_Reclamo_IdCliente FOREIGN KEY (IdCliente) REFERENCES dbo.Cliente(IdCliente),
    CONSTRAINT FK_Reclamo_IdTecnico FOREIGN KEY (IdTecnico) REFERENCES dbo.Tecnico(IdTecnico),
    CONSTRAINT CK_Reclamo_Estado CHECK (Estado IN ('ABIERTO','EN_REVISION','RESUELTO','RECHAZADO')),
    CONSTRAINT FK_Reclamo_IdUsuarioAtiende FOREIGN KEY (IdUsuarioAtiende) REFERENCES dbo.Usuario(IdUsuario)
);
GO
CREATE TABLE dbo.Notificacion (
    IdNotificacion INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Notificacion PRIMARY KEY,
    IdUsuario INT NOT NULL,
    Tipo VARCHAR(20) NOT NULL,
    Titulo NVARCHAR(80) NOT NULL,
    Mensaje NVARCHAR(250) NOT NULL,
    Url VARCHAR(150) NULL,
    Fecha DATETIME2(0) NOT NULL CONSTRAINT DF_Notificacion_Fecha DEFAULT (SYSDATETIME()),
    Leida BIT NOT NULL CONSTRAINT DF_Notificacion_Leida DEFAULT (0),
    CONSTRAINT FK_Notificacion_IdUsuario FOREIGN KEY (IdUsuario) REFERENCES dbo.Usuario(IdUsuario),
    INDEX IX_Notificacion_Usuario NONCLUSTERED (IdUsuario, Leida, Fecha DESC)
);
GO
CREATE TABLE dbo.Parametro (
    Clave VARCHAR(40) NOT NULL CONSTRAINT PK_Parametro PRIMARY KEY,
    Valor VARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(200) NULL
);
GO

CREATE TYPE dbo.TipoItemServicio AS TABLE (IdServicio INT NOT NULL PRIMARY KEY, Cantidad SMALLINT NOT NULL);
CREATE TYPE dbo.TipoItemMaterial AS TABLE (IdMaterial INT NOT NULL PRIMARY KEY, Cantidad INT NOT NULL);
GO
-- Distancia en kilómetros entre dos coordenadas (fórmula de Haversine)
CREATE FUNCTION dbo.fn_DistanciaKm (@Lat1 DECIMAL(9,6), @Lng1 DECIMAL(9,6), @Lat2 DECIMAL(9,6), @Lng2 DECIMAL(9,6))
RETURNS FLOAT
AS
BEGIN
    DECLARE @a FLOAT =
        POWER(SIN(RADIANS(@Lat2 - @Lat1) / 2), 2) +
        COS(RADIANS(@Lat1)) * COS(RADIANS(@Lat2)) * POWER(SIN(RADIANS(@Lng2 - @Lng1) / 2), 2);
    IF @a > 1 SET @a = 1;
    RETURN 2 * 6371 * ASIN(SQRT(@a));
END
GO

CREATE PROCEDURE dbo.usp_Reserva_Registrar
    @IdCliente INT, @IdTecnico INT, @Fecha DATE, @HoraInicio TIME(0),
    @DireccionServicio NVARCHAR(200), @IdDistrito CHAR(6), @Referencia NVARCHAR(150) = NULL,
    @Latitud DECIMAL(9,6) = NULL, @Longitud DECIMAL(9,6) = NULL, @Observaciones NVARCHAR(300) = NULL,
    @Servicios dbo.TipoItemServicio READONLY, @Materiales dbo.TipoItemMaterial READONLY,
    @Metodo VARCHAR(10), @NumeroOperacion VARCHAR(30), @UltimosDigitos CHAR(4) = NULL, @IdUsuario INT,
    @IdReserva INT OUTPUT, @NumeroReserva VARCHAR(20) OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Igv DECIMAL(5,2)  = CAST((SELECT Valor FROM dbo.Parametro WHERE Clave = 'IGV_PORC') AS DECIMAL(5,2)),
            @PorcAnt DECIMAL(5,2) = CAST((SELECT Valor FROM dbo.Parametro WHERE Clave = 'ANTICIPO_PORC') AS DECIMAL(5,2)),
            @Gran INT = CAST((SELECT Valor FROM dbo.Parametro WHERE Clave = 'GRANULARIDAD_MIN') AS INT),
            @HorasMin INT = CAST((SELECT Valor FROM dbo.Parametro WHERE Clave = 'HORAS_MIN_ANTICIPACION') AS INT),
            @DiasMax INT = CAST((SELECT Valor FROM dbo.Parametro WHERE Clave = 'DIAS_MAX_RESERVA') AS INT);
    DECLARE @Subtotal DECIMAL(10,2), @Cargo DECIMAL(8,2), @IgvMonto DECIMAL(10,2), @Total DECIMAL(10,2),
            @Anticipo DECIMAL(10,2), @Dur INT, @HoraFin TIME(0), @Inicio DATETIME2(0), @Dia TINYINT, @Seq INT;
    SET @IdReserva = 0; SET @NumeroReserva = NULL;
    BEGIN TRY
        BEGIN TRAN;
        IF NOT EXISTS (SELECT 1 FROM dbo.Tecnico t JOIN dbo.Usuario u ON u.IdUsuario = t.IdUsuario
                       WHERE t.IdTecnico = @IdTecnico AND t.EstadoVerificacion = 'VERIFICADO' AND u.Estado = 'ACTIVO')
            THROW 50001, 'El técnico no está disponible.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.Distrito d JOIN dbo.TecnicoDistrito td ON td.IdDistrito = d.IdDistrito
                       WHERE d.IdDistrito = @IdDistrito AND d.EsCobertura = 1 AND d.Estado = 1 AND td.IdTecnico = @IdTecnico)
            THROW 50002, 'El distrito no tiene cobertura para este técnico.', 1;
        IF NOT EXISTS (SELECT 1 FROM @Servicios) THROW 50004, 'El carrito no tiene servicios.', 1;
        IF EXISTS (SELECT 1 FROM @Servicios s
                   LEFT JOIN dbo.Servicio sv ON sv.IdServicio = s.IdServicio AND sv.Estado = 1
                   LEFT JOIN dbo.TecnicoEspecialidad te ON te.IdEspecialidad = sv.IdEspecialidad AND te.IdTecnico = @IdTecnico
                   WHERE sv.IdServicio IS NULL OR te.IdTecnico IS NULL)
            THROW 50003, 'Hay servicios no válidos para este técnico.', 1;
        IF (SELECT COUNT(*) FROM @Materiales) <> (SELECT COUNT(*) FROM @Materiales m JOIN dbo.Material mt ON mt.IdMaterial = m.IdMaterial)
            THROW 50011, 'Hay materiales no válidos.', 1;
        -- Totales con precios y duraciones vigentes (el servidor no confía en el navegador)
        SELECT @Subtotal = ISNULL(SUM(s.Cantidad * sv.PrecioBase), 0), @Dur = ISNULL(SUM(s.Cantidad * sv.DuracionMinutos), 0)
        FROM @Servicios s JOIN dbo.Servicio sv ON sv.IdServicio = s.IdServicio;
        SELECT @Subtotal = @Subtotal + ISNULL(SUM(m.Cantidad * mt.PrecioUnitario), 0)
        FROM @Materiales m JOIN dbo.Material mt ON mt.IdMaterial = m.IdMaterial;
        SELECT @Cargo = CargoDesplazamiento FROM dbo.Distrito WHERE IdDistrito = @IdDistrito;
        SET @Dur = CEILING(@Dur * 1.0 / @Gran) * @Gran;
        SET @HoraFin = DATEADD(MINUTE, @Dur, @HoraInicio);
        IF @HoraFin <= @HoraInicio THROW 50005, 'El servicio excede el horario del día.', 1;
        SET @Inicio = DATEADD(SECOND, DATEDIFF(SECOND, CAST('00:00:00' AS TIME), @HoraInicio), CAST(@Fecha AS DATETIME2(0)));
        IF @Inicio < DATEADD(HOUR, @HorasMin, SYSDATETIME()) OR @Fecha > DATEADD(DAY, @DiasMax, CAST(SYSDATETIME() AS DATE))
            THROW 50006, 'La fecha u hora está fuera del rango permitido.', 1;
        SET @Dia = ((DATEPART(WEEKDAY, @Fecha) + @@DATEFIRST - 2) % 7) + 1;   -- 1 = lunes
        IF NOT EXISTS (SELECT 1 FROM dbo.Disponibilidad WHERE IdTecnico = @IdTecnico AND DiaSemana = @Dia AND Estado = 1
                       AND HoraInicio <= @HoraInicio AND HoraFin >= @HoraFin)
            THROW 50007, 'El horario está fuera de la disponibilidad del técnico.', 1;
        -- Bloqueo del rango de la agenda para impedir reservas simultáneas (RN-13)
        IF EXISTS (SELECT 1 FROM dbo.Reserva WITH (UPDLOCK, HOLDLOCK)
                   WHERE IdTecnico = @IdTecnico AND Fecha = @Fecha AND IdEstado IN (1, 2, 3)
                     AND HoraInicio < @HoraFin AND HoraFin > @HoraInicio)
            THROW 50008, 'El horario ya no está disponible.', 1;
        IF EXISTS (SELECT 1 FROM dbo.BloqueoAgenda WHERE IdTecnico = @IdTecnico AND Fecha = @Fecha
                   AND HoraInicio < @HoraFin AND HoraFin > @HoraInicio)
            THROW 50009, 'El técnico bloqueó ese horario.', 1;
        IF EXISTS (SELECT 1 FROM @Materiales m JOIN dbo.Material mt WITH (UPDLOCK) ON mt.IdMaterial = m.IdMaterial
                   WHERE mt.Estado = 0 OR mt.Stock < m.Cantidad)
            THROW 50010, 'Stock insuficiente o material no disponible.', 1;
        SET @IgvMonto = ROUND((@Subtotal + @Cargo) * @Igv / 100, 2);
        SET @Total = @Subtotal + @Cargo + @IgvMonto;
        SET @Anticipo = ROUND(@Total * @PorcAnt / 100, 2);
        SET @Seq = NEXT VALUE FOR dbo.SeqReserva;
        SET @NumeroReserva = CONCAT('RES-', YEAR(SYSDATETIME()), '-', RIGHT(CONCAT('000000', @Seq), 6));
        INSERT dbo.Reserva (NumeroReserva, IdCliente, IdTecnico, Fecha, HoraInicio, HoraFin, DuracionMinutos, DireccionServicio,
                            IdDistrito, Referencia, Latitud, Longitud, Subtotal, CargoDesplazamiento, IGV, TotalEstimado,
                            MontoAnticipo, IdEstado, Observaciones)
        VALUES (@NumeroReserva, @IdCliente, @IdTecnico, @Fecha, @HoraInicio, @HoraFin, @Dur, @DireccionServicio,
                @IdDistrito, @Referencia, @Latitud, @Longitud, @Subtotal, @Cargo, @IgvMonto, @Total, @Anticipo, 1, @Observaciones);
        SET @IdReserva = SCOPE_IDENTITY();
        INSERT dbo.ReservaServicio (IdReserva, IdServicio, Cantidad, PrecioUnitario, DuracionMinutos, Subtotal)
        SELECT @IdReserva, s.IdServicio, s.Cantidad, sv.PrecioBase, sv.DuracionMinutos, s.Cantidad * sv.PrecioBase
        FROM @Servicios s JOIN dbo.Servicio sv ON sv.IdServicio = s.IdServicio;
        INSERT dbo.ReservaMaterial (IdReserva, IdMaterial, Cantidad, PrecioUnitario, Subtotal)
        SELECT @IdReserva, m.IdMaterial, m.Cantidad, mt.PrecioUnitario, m.Cantidad * mt.PrecioUnitario
        FROM @Materiales m JOIN dbo.Material mt ON mt.IdMaterial = m.IdMaterial;
        UPDATE mt SET mt.Stock = mt.Stock - m.Cantidad
        FROM dbo.Material mt JOIN @Materiales m ON m.IdMaterial = mt.IdMaterial;
        INSERT dbo.Pago (IdReserva, TipoPago, Metodo, Monto, Estado, NumeroOperacion, UltimosDigitos, IdUsuarioRegistro)
        VALUES (@IdReserva, 'ANTICIPO', @Metodo, @Anticipo, 'APROBADO', @NumeroOperacion, @UltimosDigitos, @IdUsuario);
        INSERT dbo.HistorialEstadoReserva (IdReserva, IdEstadoAnterior, IdEstadoNuevo, IdUsuario, Comentario)
        VALUES (@IdReserva, NULL, 1, @IdUsuario, N'Reserva registrada con anticipo');
        INSERT dbo.Notificacion (IdUsuario, Tipo, Titulo, Mensaje, Url)
        SELECT t.IdUsuario, 'RESERVA', N'Nueva solicitud', CONCAT(N'Solicitud ', @NumeroReserva, N' pendiente de respuesta'),
               CONCAT('/Solicitud/Index?id=', @IdReserva)
        FROM dbo.Tecnico t WHERE t.IdTecnico = @IdTecnico;
        COMMIT;
        SET @Mensaje = N'Reserva registrada correctamente.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SET @IdReserva = 0; SET @NumeroReserva = NULL;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'Ocurrió un error al registrar la reserva.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Reserva_Cerrar
    @IdReserva INT, @NuevoEstado VARCHAR(15), @IdUsuario INT = NULL, @Motivo NVARCHAR(200) = NULL,
    @EsCliente BIT = 0, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Propia BIT = IIF(@@TRANCOUNT = 0, 1, 0);
    DECLARE @Estado TINYINT, @IdNuevo TINYINT, @Fecha DATE, @Hora TIME(0), @Anticipo DECIMAL(10,2), @Reembolso DECIMAL(10,2),
            @HorasMin INT, @IdUsuCli INT, @IdUsuTec INT, @Num VARCHAR(20);
    BEGIN TRY
        IF @Propia = 1 BEGIN TRAN;
        SELECT @Estado = r.IdEstado, @Fecha = r.Fecha, @Hora = r.HoraInicio, @Num = r.NumeroReserva,
               @IdUsuCli = c.IdUsuario, @IdUsuTec = t.IdUsuario
        FROM dbo.Reserva r WITH (UPDLOCK)
        JOIN dbo.Cliente c ON c.IdCliente = r.IdCliente JOIN dbo.Tecnico t ON t.IdTecnico = r.IdTecnico
        WHERE r.IdReserva = @IdReserva;
        IF @Estado IS NULL THROW 50020, 'La reserva no existe.', 1;
        IF @Estado NOT IN (1, 2) THROW 50021, 'La reserva no puede cerrarse en su estado actual.', 1;
        IF @NuevoEstado NOT IN ('RECHAZADA', 'CANCELADA', 'VENCIDA') THROW 50022, 'Estado de cierre inválido.', 1;
        IF @NuevoEstado = 'RECHAZADA' AND @Estado <> 1 THROW 50023, 'Solo se rechazan solicitudes pendientes.', 1;
        SELECT @IdNuevo = IdEstado FROM dbo.EstadoReserva WHERE Nombre = @NuevoEstado;
        SELECT @Anticipo = ISNULL(SUM(CASE WHEN TipoPago = 'ANTICIPO' THEN Monto WHEN TipoPago = 'REEMBOLSO' THEN -Monto END), 0)
        FROM dbo.Pago WHERE IdReserva = @IdReserva AND Estado = 'APROBADO';
        SET @HorasMin = CAST((SELECT Valor FROM dbo.Parametro WHERE Clave = 'HORAS_CANCELACION') AS INT);
        SET @Reembolso = @Anticipo;                                   -- RN-18, RN-19: 100 % por defecto
        IF @NuevoEstado = 'CANCELADA' AND @EsCliente = 1 AND @Estado = 2
           AND DATEADD(SECOND, DATEDIFF(SECOND, CAST('00:00:00' AS TIME), @Hora), CAST(@Fecha AS DATETIME2(0)))
               < DATEADD(HOUR, @HorasMin, SYSDATETIME())
            SET @Reembolso = 0;                                       -- anticipo retenido (menos de 24 h)
        UPDATE dbo.Reserva SET IdEstado = @IdNuevo, MotivoCierre = @Motivo, FechaRespuesta = SYSDATETIME()
        WHERE IdReserva = @IdReserva;
        IF @Reembolso > 0
            INSERT dbo.Pago (IdReserva, TipoPago, Metodo, Monto, Estado, NumeroOperacion, IdUsuarioRegistro)
            SELECT TOP (1) @IdReserva, 'REEMBOLSO', Metodo, @Reembolso, 'APROBADO',
                   CONCAT('RF-', @Num, '-', FORMAT(SYSDATETIME(), 'HHmmss')), @IdUsuario
            FROM dbo.Pago WHERE IdReserva = @IdReserva AND TipoPago = 'ANTICIPO' ORDER BY IdPago;
        UPDATE mt SET mt.Stock = mt.Stock + rm.Cantidad                -- RN-15: restituye el stock
        FROM dbo.Material mt JOIN dbo.ReservaMaterial rm ON rm.IdMaterial = mt.IdMaterial
        WHERE rm.IdReserva = @IdReserva;
        INSERT dbo.HistorialEstadoReserva (IdReserva, IdEstadoAnterior, IdEstadoNuevo, IdUsuario, Comentario)
        VALUES (@IdReserva, @Estado, @IdNuevo, @IdUsuario, @Motivo);
        INSERT dbo.Notificacion (IdUsuario, Tipo, Titulo, Mensaje, Url)
        VALUES (@IdUsuCli, 'RESERVA', CONCAT(N'Reserva ', @NuevoEstado), CONCAT(N'La reserva ', @Num, N' quedó ', @NuevoEstado), CONCAT('/Reserva/Detalle/', @IdReserva)),
               (@IdUsuTec, 'RESERVA', CONCAT(N'Reserva ', @NuevoEstado), CONCAT(N'La reserva ', @Num, N' quedó ', @NuevoEstado), CONCAT('/Historial/Index?id=', @IdReserva));
        IF @Propia = 1 COMMIT;
        SET @Mensaje = CONCAT(N'Reserva ', @NuevoEstado, N'. Reembolso: S/ ', CONVERT(VARCHAR(20), @Reembolso));
    END TRY
    BEGIN CATCH
        IF @Propia = 0 THROW;                                          -- la transacción externa decide el rollback
        IF @@TRANCOUNT > 0 ROLLBACK;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo cerrar la reserva.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Reserva_Finalizar
    @IdReserva INT, @IdTecnico INT, @CostoFinal DECIMAL(10,2), @DetalleCostoFinal NVARCHAR(300) = NULL,
    @Saldo DECIMAL(10,2) OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Estado TINYINT, @Total DECIMAL(10,2), @Tope DECIMAL(5,2), @Anticipo DECIMAL(10,2),
            @IdUsuCli INT, @IdUsuTec INT, @Num VARCHAR(20);
    SET @Saldo = 0;
    BEGIN TRY
        BEGIN TRAN;
        SELECT @Estado = r.IdEstado, @Total = r.TotalEstimado, @Num = r.NumeroReserva, @IdUsuCli = c.IdUsuario
        FROM dbo.Reserva r WITH (UPDLOCK) JOIN dbo.Cliente c ON c.IdCliente = r.IdCliente
        WHERE r.IdReserva = @IdReserva AND r.IdTecnico = @IdTecnico;
        IF @Estado IS NULL THROW 50030, 'La reserva no existe o no pertenece al técnico.', 1;
        IF @Estado <> 3 THROW 50031, 'Solo se puede finalizar un servicio EN_PROCESO.', 1;
        SET @Tope = CAST((SELECT Valor FROM dbo.Parametro WHERE Clave = 'TOPE_COSTO_FINAL_PORC') AS DECIMAL(5,2));
        IF @CostoFinal <= 0 OR @CostoFinal > @Total * @Tope / 100 THROW 50032, 'El costo final excede el tope permitido.', 1;
        IF @CostoFinal <> @Total AND NULLIF(LTRIM(RTRIM(@DetalleCostoFinal)), '') IS NULL
            THROW 50033, 'Debe detallar la diferencia con la cotización.', 1;
        SELECT @Anticipo = ISNULL(SUM(CASE WHEN TipoPago = 'ANTICIPO' THEN Monto WHEN TipoPago = 'REEMBOLSO' THEN -Monto END), 0)
        FROM dbo.Pago WHERE IdReserva = @IdReserva AND Estado = 'APROBADO';
        SET @Saldo = CASE WHEN @CostoFinal > @Anticipo THEN @CostoFinal - @Anticipo ELSE 0 END;   -- RN-21
        SELECT @IdUsuTec = IdUsuario FROM dbo.Tecnico WHERE IdTecnico = @IdTecnico;
        UPDATE dbo.Reserva SET IdEstado = 4, CostoFinal = @CostoFinal, DetalleCostoFinal = @DetalleCostoFinal,
                               FechaFinServicio = SYSDATETIME() WHERE IdReserva = @IdReserva;
        INSERT dbo.HistorialEstadoReserva (IdReserva, IdEstadoAnterior, IdEstadoNuevo, IdUsuario, Comentario)
        VALUES (@IdReserva, 3, 4, @IdUsuTec, CONCAT(N'Costo final S/ ', CONVERT(VARCHAR(20), @CostoFinal)));
        INSERT dbo.Notificacion (IdUsuario, Tipo, Titulo, Mensaje, Url)
        VALUES (@IdUsuCli, 'PAGO', N'Servicio finalizado', CONCAT(N'Reserva ', @Num, N': saldo a pagar S/ ', CONVERT(VARCHAR(20), @Saldo)),
                CONCAT('/Reserva/Detalle/', @IdReserva));
        COMMIT;
        SET @Mensaje = N'Servicio finalizado.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SET @Saldo = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo finalizar el servicio.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Pago_RegistrarSaldo
    @IdReserva INT, @IdUsuario INT, @Metodo VARCHAR(10), @NumeroOperacion VARCHAR(30) = NULL,
    @UltimosDigitos CHAR(4) = NULL, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Estado TINYINT, @Costo DECIMAL(10,2), @Anticipo DECIMAL(10,2), @Saldo DECIMAL(10,2),
            @Exceso DECIMAL(10,2), @MetodoAnt VARCHAR(10), @IdUsuCli INT, @IdUsuTec INT, @Num VARCHAR(20);
    BEGIN TRY
        BEGIN TRAN;
        SELECT @Estado = r.IdEstado, @Costo = r.CostoFinal, @Num = r.NumeroReserva, @IdUsuCli = c.IdUsuario, @IdUsuTec = t.IdUsuario
        FROM dbo.Reserva r WITH (UPDLOCK)
        JOIN dbo.Cliente c ON c.IdCliente = r.IdCliente JOIN dbo.Tecnico t ON t.IdTecnico = r.IdTecnico
        WHERE r.IdReserva = @IdReserva;
        IF @Estado IS NULL THROW 50040, 'La reserva no existe.', 1;
        IF @Estado <> 4 THROW 50041, 'La reserva no está pendiente de pago del saldo.', 1;
        SELECT @Anticipo = ISNULL(SUM(CASE WHEN TipoPago = 'ANTICIPO' THEN Monto WHEN TipoPago = 'REEMBOLSO' THEN -Monto END), 0)
        FROM dbo.Pago WHERE IdReserva = @IdReserva AND Estado = 'APROBADO';
        SELECT TOP (1) @MetodoAnt = Metodo FROM dbo.Pago WHERE IdReserva = @IdReserva AND TipoPago = 'ANTICIPO' ORDER BY IdPago;
        SET @Saldo  = CASE WHEN @Costo > @Anticipo THEN @Costo - @Anticipo ELSE 0 END;
        SET @Exceso = CASE WHEN @Anticipo > @Costo THEN @Anticipo - @Costo ELSE 0 END;
        IF @Saldo > 0 AND @Metodo <> 'EFECTIVO' AND @NumeroOperacion IS NULL THROW 50042, 'Falta el número de operación.', 1;
        IF @Saldo > 0
            INSERT dbo.Pago (IdReserva, TipoPago, Metodo, Monto, Estado, NumeroOperacion, UltimosDigitos, IdUsuarioRegistro)
            VALUES (@IdReserva, 'SALDO', @Metodo, @Saldo, 'APROBADO',
                    ISNULL(@NumeroOperacion, CONCAT('EF-', @IdReserva, '-', FORMAT(SYSDATETIME(), 'yyMMddHHmmss'))), @UltimosDigitos, @IdUsuario);
        IF @Exceso > 0                                                   -- RN-21: devuelve el excedente del anticipo
            INSERT dbo.Pago (IdReserva, TipoPago, Metodo, Monto, Estado, NumeroOperacion, IdUsuarioRegistro)
            VALUES (@IdReserva, 'REEMBOLSO', @MetodoAnt, @Exceso, 'APROBADO',
                    CONCAT('RF-', @Num, '-', FORMAT(SYSDATETIME(), 'HHmmss')), @IdUsuario);
        UPDATE dbo.Reserva SET IdEstado = 5 WHERE IdReserva = @IdReserva;
        INSERT dbo.HistorialEstadoReserva (IdReserva, IdEstadoAnterior, IdEstadoNuevo, IdUsuario, Comentario)
        VALUES (@IdReserva, 4, 5, @IdUsuario, N'Saldo cancelado; servicio completado');
        INSERT dbo.Notificacion (IdUsuario, Tipo, Titulo, Mensaje, Url)
        VALUES (@IdUsuCli, 'PAGO', N'Servicio completado', CONCAT(N'La reserva ', @Num, N' fue completada. Ya puedes calificar al técnico.'), CONCAT('/Reserva/Detalle/', @IdReserva)),
               (@IdUsuTec, 'PAGO', N'Pago registrado', CONCAT(N'La reserva ', @Num, N' fue completada.'), CONCAT('/Historial/Index?id=', @IdReserva));
        COMMIT;
        SET @Mensaje = N'Pago registrado. Servicio completado.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo registrar el pago.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Calificacion_Registrar
    @IdReserva INT, @IdCliente INT, @Puntuacion TINYINT, @Comentario NVARCHAR(500) = NULL, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @IdTecnico INT, @Estado TINYINT;
    BEGIN TRY
        BEGIN TRAN;
        SELECT @IdTecnico = IdTecnico, @Estado = IdEstado FROM dbo.Reserva WITH (UPDLOCK)
        WHERE IdReserva = @IdReserva AND IdCliente = @IdCliente;
        IF @IdTecnico IS NULL THROW 50050, 'La reserva no existe o no pertenece al cliente.', 1;
        IF @Estado <> 5 THROW 50051, 'Solo se califican servicios COMPLETADOS.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Calificacion WHERE IdReserva = @IdReserva) THROW 50052, 'El servicio ya fue calificado.', 1;
        IF @Puntuacion NOT BETWEEN 1 AND 5 THROW 50053, 'El puntaje debe estar entre 1 y 5.', 1;
        INSERT dbo.Calificacion (IdReserva, IdCliente, IdTecnico, Puntuacion, Comentario)
        VALUES (@IdReserva, @IdCliente, @IdTecnico, @Puntuacion, @Comentario);
        UPDATE t SET t.TotalCalificaciones = x.Total, t.PuntajePromedio = x.Prom
        FROM dbo.Tecnico t
        CROSS APPLY (SELECT COUNT(*) AS Total, CAST(AVG(CAST(c.Puntuacion AS DECIMAL(5,2))) AS DECIMAL(3,2)) AS Prom
                     FROM dbo.Calificacion c WHERE c.IdTecnico = t.IdTecnico AND c.Visible = 1) x
        WHERE t.IdTecnico = @IdTecnico;
        COMMIT;
        SET @Mensaje = N'Gracias por calificar el servicio.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo registrar la calificación.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Reporte_Reservas
    @Desde DATE = NULL, @Hasta DATE = NULL, @IdEstado TINYINT = NULL, @IdEspecialidad INT = NULL,
    @IdDistrito CHAR(6) = NULL, @IdTecnico INT = NULL,       -- el controlador fuerza @IdTecnico si el perfil es Técnico
    @Pagina INT = 1, @Tam INT = 10                            -- @Pagina = 0 devuelve todas las filas (exportación)
AS
BEGIN
    SET NOCOUNT ON;
    ;WITH F AS (
        SELECT r.IdReserva, r.NumeroReserva, r.Fecha, r.HoraInicio, e.Nombre AS Estado,
               CONCAT(uc.Nombres, ' ', uc.Apellidos) AS Cliente, CONCAT(ut.Nombres, ' ', ut.Apellidos) AS Tecnico,
               d.Nombre AS Distrito, r.TotalEstimado, r.CostoFinal
        FROM dbo.Reserva r
        JOIN dbo.EstadoReserva e ON e.IdEstado = r.IdEstado
        JOIN dbo.Cliente c ON c.IdCliente = r.IdCliente JOIN dbo.Usuario uc ON uc.IdUsuario = c.IdUsuario
        JOIN dbo.Tecnico t ON t.IdTecnico = r.IdTecnico JOIN dbo.Usuario ut ON ut.IdUsuario = t.IdUsuario
        JOIN dbo.Distrito d ON d.IdDistrito = r.IdDistrito
        WHERE (@Desde IS NULL OR r.Fecha >= @Desde) AND (@Hasta IS NULL OR r.Fecha <= @Hasta)
          AND (@IdEstado IS NULL OR r.IdEstado = @IdEstado) AND (@IdDistrito IS NULL OR r.IdDistrito = @IdDistrito)
          AND (@IdTecnico IS NULL OR r.IdTecnico = @IdTecnico)
          AND (@IdEspecialidad IS NULL OR EXISTS (SELECT 1 FROM dbo.ReservaServicio rs JOIN dbo.Servicio s ON s.IdServicio = rs.IdServicio
                                                  WHERE rs.IdReserva = r.IdReserva AND s.IdEspecialidad = @IdEspecialidad)))
    SELECT F.*, COUNT(*) OVER () AS TotalRegistros, SUM(ISNULL(F.CostoFinal, F.TotalEstimado)) OVER () AS MontoTotal
    FROM F
    ORDER BY F.Fecha DESC, F.HoraInicio DESC
    OFFSET (CASE WHEN @Pagina <= 0 THEN 0 ELSE (@Pagina - 1) * @Tam END) ROWS
    FETCH NEXT (CASE WHEN @Pagina <= 0 THEN 2147483647 ELSE @Tam END) ROWS ONLY;
END
GO
CREATE PROCEDURE dbo.usp_Tecnico_Buscar
    @IdEspecialidad INT = NULL, @IdDistrito CHAR(6) = NULL, @PuntajeMin DECIMAL(3,2) = 0, @Fecha DATE = NULL,
    @Lat DECIMAL(9,6) = NULL, @Lng DECIMAL(9,6) = NULL, @Orden VARCHAR(12) = 'PUNTAJE', @Pagina INT = 1, @Tam INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT t.IdTecnico, u.Nombres, u.Apellidos, t.AniosExperiencia, t.PuntajePromedio, t.TotalCalificaciones,
           t.FotoRuta, t.Latitud, t.Longitud,
           CASE WHEN @Lat IS NULL OR t.Latitud IS NULL THEN NULL
                ELSE dbo.fn_DistanciaKm(@Lat, @Lng, t.Latitud, t.Longitud) END AS DistanciaKm,
           COUNT(*) OVER () AS TotalRegistros
    FROM dbo.Tecnico t JOIN dbo.Usuario u ON u.IdUsuario = t.IdUsuario
    WHERE t.EstadoVerificacion = 'VERIFICADO' AND u.Estado = 'ACTIVO' AND t.PuntajePromedio >= @PuntajeMin       -- RN-05
      AND EXISTS (SELECT 1 FROM dbo.TecnicoEspecialidad te WHERE te.IdTecnico = t.IdTecnico
                  AND (@IdEspecialidad IS NULL OR te.IdEspecialidad = @IdEspecialidad))
      AND EXISTS (SELECT 1 FROM dbo.TecnicoDistrito td WHERE td.IdTecnico = t.IdTecnico
                  AND (@IdDistrito IS NULL OR td.IdDistrito = @IdDistrito))
      AND EXISTS (SELECT 1 FROM dbo.Disponibilidad d WHERE d.IdTecnico = t.IdTecnico AND d.Estado = 1
                  AND (@Fecha IS NULL OR d.DiaSemana = ((DATEPART(WEEKDAY, @Fecha) + @@DATEFIRST - 2) % 7) + 1))
    ORDER BY CASE WHEN @Orden = 'DISTANCIA' AND @Lat IS NOT NULL AND t.Latitud IS NOT NULL
                  THEN dbo.fn_DistanciaKm(@Lat, @Lng, t.Latitud, t.Longitud) END ASC,
             t.PuntajePromedio DESC, t.TotalCalificaciones DESC
    OFFSET (@Pagina - 1) * @Tam ROWS FETCH NEXT @Tam ROWS ONLY;
END
GO
CREATE PROCEDURE dbo.usp_Reserva_VencerPendientes
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Horas INT = CAST((SELECT Valor FROM dbo.Parametro WHERE Clave = 'HORAS_VENCIMIENTO') AS INT);
    DECLARE @Id INT, @Msg NVARCHAR(300);
    DECLARE cur CURSOR LOCAL FAST_FORWARD FOR
        SELECT IdReserva FROM dbo.Reserva WHERE IdEstado = 1 AND FechaRegistro < DATEADD(HOUR, -@Horas, SYSDATETIME());
    OPEN cur; FETCH NEXT FROM cur INTO @Id;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        -- Cada reserva se cierra en su propia transacción (RN-17); un error no detiene a las demás
        EXEC dbo.usp_Reserva_Cerrar @IdReserva = @Id, @NuevoEstado = 'VENCIDA', @IdUsuario = NULL,
             @Motivo = N'Sin respuesta del técnico en el plazo establecido', @EsCliente = 0, @Mensaje = @Msg OUTPUT;
        FETCH NEXT FROM cur INTO @Id;
    END
    CLOSE cur; DEALLOCATE cur;
END
GO
-- ============================================================================
-- Cuenta y perfiles
-- ============================================================================
CREATE PROCEDURE dbo.usp_Usuario_RegistrarCliente
    @Correo VARCHAR(120), @ClaveHash VARBINARY(64), @ClaveSalt VARBINARY(32),
    @Nombres NVARCHAR(80), @Apellidos NVARCHAR(80), @TipoDocumento CHAR(3), @NumeroDocumento VARCHAR(15),
    @Telefono VARCHAR(15), @Direccion NVARCHAR(200), @IdDistrito CHAR(6), @Referencia NVARCHAR(150) = NULL,
    @Latitud DECIMAL(9,6) = NULL, @Longitud DECIMAL(9,6) = NULL,
    @IdUsuario INT OUTPUT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @IdUsuario = 0; SET @Ok = 0;
    BEGIN TRY
        BEGIN TRAN;
        IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE Correo = @Correo)
            THROW 50060, 'El correo ya está registrado.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE TipoDocumento = @TipoDocumento AND NumeroDocumento = @NumeroDocumento)
            THROW 50061, 'El documento de identidad ya está registrado.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.Distrito WHERE IdDistrito = @IdDistrito AND Estado = 1)
            THROW 50062, 'El distrito seleccionado no es válido.', 1;
        INSERT dbo.Usuario (IdRol, Correo, ClaveHash, ClaveSalt, Nombres, Apellidos, TipoDocumento, NumeroDocumento, Telefono, Estado)
        VALUES (2, @Correo, @ClaveHash, @ClaveSalt, @Nombres, @Apellidos, @TipoDocumento, @NumeroDocumento, @Telefono, 'ACTIVO');
        SET @IdUsuario = SCOPE_IDENTITY();
        INSERT dbo.Cliente (IdUsuario, Direccion, IdDistrito, Referencia, Latitud, Longitud)
        VALUES (@IdUsuario, @Direccion, @IdDistrito, @Referencia, @Latitud, @Longitud);
        COMMIT;
        SET @Ok = 1; SET @Mensaje = N'Cuenta creada correctamente.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SET @IdUsuario = 0; SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            WHEN ERROR_NUMBER() IN (2601, 2627) THEN N'El correo o el documento ya están registrados.'
                            ELSE N'No se pudo registrar la cuenta.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Usuario_RegistrarTecnico
    @Correo VARCHAR(120), @ClaveHash VARBINARY(64), @ClaveSalt VARBINARY(32),
    @Nombres NVARCHAR(80), @Apellidos NVARCHAR(80), @TipoDocumento CHAR(3), @NumeroDocumento VARCHAR(15),
    @Telefono VARCHAR(15), @AniosExperiencia TINYINT, @Descripcion NVARCHAR(500),
    @Especialidades VARCHAR(200), @Distritos VARCHAR(500),
    @Latitud DECIMAL(9,6) = NULL, @Longitud DECIMAL(9,6) = NULL,
    @IdUsuario INT OUTPUT, @IdTecnico INT OUTPUT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @IdUsuario = 0; SET @IdTecnico = 0; SET @Ok = 0;
    BEGIN TRY
        BEGIN TRAN;
        IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE Correo = @Correo)
            THROW 50060, 'El correo ya está registrado.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE TipoDocumento = @TipoDocumento AND NumeroDocumento = @NumeroDocumento)
            THROW 50061, 'El documento de identidad ya está registrado.', 1;
        IF NOT EXISTS (SELECT 1 FROM STRING_SPLIT(@Especialidades, ',') s
                       JOIN dbo.Especialidad e ON e.IdEspecialidad = TRY_CAST(LTRIM(RTRIM(s.value)) AS INT) AND e.Estado = 1)
            THROW 50063, 'Seleccione al menos una especialidad válida.', 1;
        IF NOT EXISTS (SELECT 1 FROM STRING_SPLIT(@Distritos, ',') s
                       JOIN dbo.Distrito d ON d.IdDistrito = LTRIM(RTRIM(s.value)) AND d.Estado = 1 AND d.EsCobertura = 1)
            THROW 50064, 'Seleccione al menos un distrito de atención con cobertura.', 1;
        INSERT dbo.Usuario (IdRol, Correo, ClaveHash, ClaveSalt, Nombres, Apellidos, TipoDocumento, NumeroDocumento, Telefono, Estado)
        VALUES (3, @Correo, @ClaveHash, @ClaveSalt, @Nombres, @Apellidos, @TipoDocumento, @NumeroDocumento, @Telefono, 'PENDIENTE');
        SET @IdUsuario = SCOPE_IDENTITY();
        INSERT dbo.Tecnico (IdUsuario, AniosExperiencia, Descripcion, Latitud, Longitud)
        VALUES (@IdUsuario, @AniosExperiencia, @Descripcion, @Latitud, @Longitud);
        SET @IdTecnico = SCOPE_IDENTITY();
        INSERT dbo.TecnicoEspecialidad (IdTecnico, IdEspecialidad)
        SELECT DISTINCT @IdTecnico, e.IdEspecialidad
        FROM STRING_SPLIT(@Especialidades, ',') s
        JOIN dbo.Especialidad e ON e.IdEspecialidad = TRY_CAST(LTRIM(RTRIM(s.value)) AS INT) AND e.Estado = 1;
        INSERT dbo.TecnicoDistrito (IdTecnico, IdDistrito)
        SELECT DISTINCT @IdTecnico, d.IdDistrito
        FROM STRING_SPLIT(@Distritos, ',') s
        JOIN dbo.Distrito d ON d.IdDistrito = LTRIM(RTRIM(s.value)) AND d.Estado = 1 AND d.EsCobertura = 1;
        INSERT dbo.Notificacion (IdUsuario, Tipo, Titulo, Mensaje, Url)
        VALUES (@IdUsuario, 'CUENTA', N'Bienvenido a TecniHogar', N'Sube tus documentos (DNI, antecedentes y certificado) para iniciar la verificación.', '/Documento/Index');
        COMMIT;
        SET @Ok = 1; SET @Mensaje = N'Cuenta creada. Sube tus documentos para iniciar la verificación.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SET @IdUsuario = 0; SET @IdTecnico = 0; SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            WHEN ERROR_NUMBER() IN (2601, 2627) THEN N'El correo o el documento ya están registrados.'
                            ELSE N'No se pudo registrar la cuenta.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Usuario_Autenticar @Correo VARCHAR(120)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.IdUsuario, u.IdRol, r.Nombre AS Rol, u.Correo, u.ClaveHash, u.ClaveSalt, u.Nombres, u.Apellidos,
           u.Estado, u.MotivoSuspension, c.IdCliente, t.IdTecnico, t.EstadoVerificacion
    FROM dbo.Usuario u
    JOIN dbo.Rol r ON r.IdRol = u.IdRol
    LEFT JOIN dbo.Cliente c ON c.IdUsuario = u.IdUsuario
    LEFT JOIN dbo.Tecnico t ON t.IdUsuario = u.IdUsuario
    WHERE u.Correo = @Correo;
END
GO
CREATE PROCEDURE dbo.usp_Usuario_ObtenerEstado @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.IdUsuario, u.Estado, u.MotivoSuspension, t.EstadoVerificacion
    FROM dbo.Usuario u
    LEFT JOIN dbo.Tecnico t ON t.IdUsuario = u.IdUsuario
    WHERE u.IdUsuario = @IdUsuario;
END
GO
CREATE PROCEDURE dbo.usp_Usuario_RegistrarAcceso @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Usuario SET UltimoAcceso = SYSDATETIME() WHERE IdUsuario = @IdUsuario;
END
GO
CREATE PROCEDURE dbo.usp_Usuario_CambiarClave
    @IdUsuario INT, @ClaveHash VARBINARY(64), @ClaveSalt VARBINARY(32),
    @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @Ok = 0;
    BEGIN TRY
        BEGIN TRAN;
        UPDATE dbo.Usuario SET ClaveHash = @ClaveHash, ClaveSalt = @ClaveSalt WHERE IdUsuario = @IdUsuario;
        IF @@ROWCOUNT = 0 THROW 50070, 'El usuario no existe.', 1;
        INSERT dbo.Notificacion (IdUsuario, Tipo, Titulo, Mensaje, Url)
        VALUES (@IdUsuario, 'CUENTA', N'Contraseña actualizada', N'La contraseña de tu cuenta fue modificada.', NULL);
        COMMIT;
        SET @Ok = 1; SET @Mensaje = N'Contraseña actualizada correctamente.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo cambiar la contraseña.' END;
    END CATCH
END
GO
-- ============================================================================
-- Usuarios (administrador)
-- ============================================================================
CREATE PROCEDURE dbo.usp_Usuario_Listar
    @Buscar NVARCHAR(100) = NULL, @IdRol TINYINT = NULL, @Estado VARCHAR(12) = NULL,
    @Pagina INT = 1, @Tam INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.IdUsuario, u.IdRol, r.Nombre AS Rol, u.Correo, u.Nombres, u.Apellidos,
           CONCAT(u.Nombres, ' ', u.Apellidos) AS NombreCompleto, u.TipoDocumento, u.NumeroDocumento, u.Telefono,
           u.Estado, u.MotivoSuspension, u.FechaRegistro, u.UltimoAcceso, COUNT(*) OVER () AS TotalRegistros
    FROM dbo.Usuario u
    JOIN dbo.Rol r ON r.IdRol = u.IdRol
    WHERE (@IdRol IS NULL OR u.IdRol = @IdRol)
      AND (@Estado IS NULL OR u.Estado = @Estado)
      AND (@Buscar IS NULL OR u.Nombres LIKE '%' + @Buscar + '%' OR u.Apellidos LIKE '%' + @Buscar + '%'
           OR u.Correo LIKE '%' + @Buscar + '%' OR u.NumeroDocumento LIKE '%' + @Buscar + '%')
    ORDER BY u.IdUsuario DESC
    OFFSET (CASE WHEN @Pagina <= 0 THEN 0 ELSE (@Pagina - 1) * @Tam END) ROWS
    FETCH NEXT (CASE WHEN @Pagina <= 0 THEN 2147483647 ELSE @Tam END) ROWS ONLY;
END
GO
CREATE PROCEDURE dbo.usp_Usuario_Obtener @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.IdUsuario, u.IdRol, r.Nombre AS Rol, u.Correo, u.Nombres, u.Apellidos, u.TipoDocumento, u.NumeroDocumento,
           u.Telefono, u.Estado, u.MotivoSuspension, u.FechaRegistro, u.UltimoAcceso
    FROM dbo.Usuario u
    JOIN dbo.Rol r ON r.IdRol = u.IdRol
    WHERE u.IdUsuario = @IdUsuario;
END
GO
CREATE PROCEDURE dbo.usp_Usuario_Insertar
    @Correo VARCHAR(120), @ClaveHash VARBINARY(64), @ClaveSalt VARBINARY(32),
    @Nombres NVARCHAR(80), @Apellidos NVARCHAR(80), @TipoDocumento CHAR(3), @NumeroDocumento VARCHAR(15),
    @Telefono VARCHAR(15), @IdRol TINYINT = 1,
    @IdUsuario INT OUTPUT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @IdUsuario = 0; SET @Ok = 0;
    BEGIN TRY
        IF @IdRol <> 1 THROW 50071, 'Desde este mantenimiento solo se crean administradores.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE Correo = @Correo)
            THROW 50060, 'El correo ya está registrado.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE TipoDocumento = @TipoDocumento AND NumeroDocumento = @NumeroDocumento)
            THROW 50061, 'El documento de identidad ya está registrado.', 1;
        INSERT dbo.Usuario (IdRol, Correo, ClaveHash, ClaveSalt, Nombres, Apellidos, TipoDocumento, NumeroDocumento, Telefono, Estado)
        VALUES (@IdRol, @Correo, @ClaveHash, @ClaveSalt, @Nombres, @Apellidos, @TipoDocumento, @NumeroDocumento, @Telefono, 'ACTIVO');
        SET @IdUsuario = SCOPE_IDENTITY();
        SET @Ok = 1; SET @Mensaje = N'Usuario creado correctamente.';
    END TRY
    BEGIN CATCH
        SET @IdUsuario = 0; SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            WHEN ERROR_NUMBER() IN (2601, 2627) THEN N'El correo o el documento ya están registrados.'
                            ELSE N'No se pudo crear el usuario.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Usuario_Actualizar
    @IdUsuario INT, @Correo VARCHAR(120), @Nombres NVARCHAR(80), @Apellidos NVARCHAR(80),
    @TipoDocumento CHAR(3), @NumeroDocumento VARCHAR(15), @Telefono VARCHAR(15),
    @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @Ok = 0;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdUsuario = @IdUsuario) THROW 50070, 'El usuario no existe.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE Correo = @Correo AND IdUsuario <> @IdUsuario)
            THROW 50060, 'El correo ya está registrado.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE TipoDocumento = @TipoDocumento AND NumeroDocumento = @NumeroDocumento AND IdUsuario <> @IdUsuario)
            THROW 50061, 'El documento de identidad ya está registrado.', 1;
        UPDATE dbo.Usuario
        SET Correo = @Correo, Nombres = @Nombres, Apellidos = @Apellidos, TipoDocumento = @TipoDocumento,
            NumeroDocumento = @NumeroDocumento, Telefono = @Telefono
        WHERE IdUsuario = @IdUsuario;
        SET @Ok = 1; SET @Mensaje = N'Usuario actualizado correctamente.';
    END TRY
    BEGIN CATCH
        SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            WHEN ERROR_NUMBER() IN (2601, 2627) THEN N'El correo o el documento ya están registrados.'
                            ELSE N'No se pudo actualizar el usuario.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Usuario_Suspender
    @IdUsuario INT, @Motivo NVARCHAR(200), @IdAdmin INT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @IdRol TINYINT, @Estado VARCHAR(12), @IdReserva INT, @Msg NVARCHAR(300), @Canceladas INT = 0;
    SET @Ok = 0;
    BEGIN TRY
        BEGIN TRAN;
        SELECT @IdRol = IdRol, @Estado = Estado FROM dbo.Usuario WITH (UPDLOCK) WHERE IdUsuario = @IdUsuario;
        IF @IdRol IS NULL THROW 50070, 'El usuario no existe.', 1;
        IF NULLIF(LTRIM(RTRIM(@Motivo)), '') IS NULL THROW 50071, 'Debe indicar el motivo de la suspensión.', 1;
        IF @Estado = 'SUSPENDIDO' THROW 50072, 'La cuenta ya está suspendida.', 1;
        IF @IdRol = 1 AND NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdRol = 1 AND Estado = 'ACTIVO' AND IdUsuario <> @IdUsuario)
            THROW 50073, 'No se puede suspender al último administrador activo.', 1;
        UPDATE dbo.Usuario SET Estado = 'SUSPENDIDO', MotivoSuspension = @Motivo WHERE IdUsuario = @IdUsuario;
        IF @IdRol = 3
        BEGIN
            DECLARE cur CURSOR LOCAL FAST_FORWARD FOR
                SELECT r.IdReserva
                FROM dbo.Reserva r
                JOIN dbo.Tecnico t ON t.IdTecnico = r.IdTecnico
                WHERE t.IdUsuario = @IdUsuario AND r.IdEstado IN (1, 2);
            OPEN cur;
            FETCH NEXT FROM cur INTO @IdReserva;
            WHILE @@FETCH_STATUS = 0
            BEGIN
                EXEC dbo.usp_Reserva_Cerrar @IdReserva = @IdReserva, @NuevoEstado = 'CANCELADA', @IdUsuario = @IdAdmin,
                     @Motivo = N'Cancelada por suspensión del técnico', @EsCliente = 0, @Mensaje = @Msg OUTPUT;
                SET @Canceladas += 1;
                FETCH NEXT FROM cur INTO @IdReserva;
            END
            CLOSE cur; DEALLOCATE cur;
        END
        INSERT dbo.Notificacion (IdUsuario, Tipo, Titulo, Mensaje, Url)
        VALUES (@IdUsuario, 'CUENTA', N'Cuenta suspendida', LEFT(CONCAT(N'Tu cuenta fue suspendida. Motivo: ', @Motivo), 250), NULL);
        COMMIT;
        SET @Ok = 1;
        SET @Mensaje = CONCAT(N'Cuenta suspendida. Reservas canceladas con reembolso: ', @Canceladas, N'.');
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo suspender la cuenta.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Usuario_Reactivar
    @IdUsuario INT, @IdAdmin INT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @Ok = 0;
    BEGIN TRY
        UPDATE u
        SET u.Estado = CASE WHEN u.IdRol = 3 AND ISNULL(t.EstadoVerificacion, '') <> 'VERIFICADO' THEN 'PENDIENTE' ELSE 'ACTIVO' END,
            u.MotivoSuspension = NULL
        FROM dbo.Usuario u
        LEFT JOIN dbo.Tecnico t ON t.IdUsuario = u.IdUsuario
        WHERE u.IdUsuario = @IdUsuario AND u.Estado IN ('SUSPENDIDO', 'INACTIVO');
        IF @@ROWCOUNT = 0 THROW 50074, 'La cuenta no está suspendida ni inactiva.', 1;
        INSERT dbo.Notificacion (IdUsuario, Tipo, Titulo, Mensaje, Url)
        VALUES (@IdUsuario, 'CUENTA', N'Cuenta reactivada', N'Tu cuenta fue reactivada por un administrador.', NULL);
        SET @Ok = 1; SET @Mensaje = N'Cuenta reactivada.';
    END TRY
    BEGIN CATCH
        SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo reactivar la cuenta.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Usuario_RestablecerClave
    @IdUsuario INT, @ClaveHash VARBINARY(64), @ClaveSalt VARBINARY(32), @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @Ok = 0;
    BEGIN TRY
        UPDATE dbo.Usuario SET ClaveHash = @ClaveHash, ClaveSalt = @ClaveSalt WHERE IdUsuario = @IdUsuario;
        IF @@ROWCOUNT = 0 THROW 50070, 'El usuario no existe.', 1;
        INSERT dbo.Notificacion (IdUsuario, Tipo, Titulo, Mensaje, Url)
        VALUES (@IdUsuario, 'CUENTA', N'Contraseña restablecida', N'Un administrador restableció tu contraseña. Cámbiala al iniciar sesión.', '/Cuenta/CambiarClave');
        SET @Ok = 1; SET @Mensaje = N'Contraseña restablecida.';
    END TRY
    BEGIN CATCH
        SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo restablecer la contraseña.' END;
    END CATCH
END
GO
-- ============================================================================
-- Clientes
-- ============================================================================
CREATE PROCEDURE dbo.usp_Cliente_Listar
    @Buscar NVARCHAR(100) = NULL, @Estado VARCHAR(12) = NULL, @Pagina INT = 1, @Tam INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.IdCliente, u.IdUsuario, u.Nombres, u.Apellidos, CONCAT(u.Nombres, ' ', u.Apellidos) AS NombreCompleto,
           u.TipoDocumento, u.NumeroDocumento, u.Correo, u.Telefono, c.Direccion, c.IdDistrito, d.Nombre AS Distrito,
           u.Estado, COUNT(*) OVER () AS TotalRegistros
    FROM dbo.Cliente c
    JOIN dbo.Usuario u ON u.IdUsuario = c.IdUsuario
    JOIN dbo.Distrito d ON d.IdDistrito = c.IdDistrito
    WHERE (@Estado IS NULL OR u.Estado = @Estado)
      AND (@Buscar IS NULL OR u.Nombres LIKE '%' + @Buscar + '%' OR u.Apellidos LIKE '%' + @Buscar + '%'
           OR u.Correo LIKE '%' + @Buscar + '%' OR u.NumeroDocumento LIKE '%' + @Buscar + '%')
    ORDER BY u.Apellidos, u.Nombres
    OFFSET (CASE WHEN @Pagina <= 0 THEN 0 ELSE (@Pagina - 1) * @Tam END) ROWS
    FETCH NEXT (CASE WHEN @Pagina <= 0 THEN 2147483647 ELSE @Tam END) ROWS ONLY;
END
GO
CREATE PROCEDURE dbo.usp_Cliente_Obtener @IdCliente INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.IdCliente, u.IdUsuario, u.Nombres, u.Apellidos, u.TipoDocumento, u.NumeroDocumento, u.Correo, u.Telefono,
           c.Direccion, c.IdDistrito, d.Nombre AS Distrito, d.EsCobertura AS DistritoConCobertura,
           p.IdProvincia, p.IdDepartamento, c.Referencia, c.Latitud, c.Longitud, u.Estado
    FROM dbo.Cliente c
    JOIN dbo.Usuario u ON u.IdUsuario = c.IdUsuario
    JOIN dbo.Distrito d ON d.IdDistrito = c.IdDistrito
    JOIN dbo.Provincia p ON p.IdProvincia = d.IdProvincia
    WHERE c.IdCliente = @IdCliente;
END
GO
CREATE PROCEDURE dbo.usp_Cliente_Insertar
    @Correo VARCHAR(120), @ClaveHash VARBINARY(64), @ClaveSalt VARBINARY(32),
    @Nombres NVARCHAR(80), @Apellidos NVARCHAR(80), @TipoDocumento CHAR(3), @NumeroDocumento VARCHAR(15),
    @Telefono VARCHAR(15), @Direccion NVARCHAR(200), @IdDistrito CHAR(6), @Referencia NVARCHAR(150) = NULL,
    @Latitud DECIMAL(9,6) = NULL, @Longitud DECIMAL(9,6) = NULL,
    @IdCliente INT OUTPUT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @IdUsuario INT;
    SET @IdCliente = 0;
    EXEC dbo.usp_Usuario_RegistrarCliente @Correo = @Correo, @ClaveHash = @ClaveHash, @ClaveSalt = @ClaveSalt,
         @Nombres = @Nombres, @Apellidos = @Apellidos, @TipoDocumento = @TipoDocumento, @NumeroDocumento = @NumeroDocumento,
         @Telefono = @Telefono, @Direccion = @Direccion, @IdDistrito = @IdDistrito, @Referencia = @Referencia,
         @Latitud = @Latitud, @Longitud = @Longitud,
         @IdUsuario = @IdUsuario OUTPUT, @Ok = @Ok OUTPUT, @Mensaje = @Mensaje OUTPUT;
    IF @Ok = 1 SELECT @IdCliente = IdCliente FROM dbo.Cliente WHERE IdUsuario = @IdUsuario;
END
GO
CREATE PROCEDURE dbo.usp_Cliente_Actualizar
    @IdCliente INT, @Telefono VARCHAR(15), @Direccion NVARCHAR(200), @IdDistrito CHAR(6),
    @Referencia NVARCHAR(150) = NULL, @Latitud DECIMAL(9,6) = NULL, @Longitud DECIMAL(9,6) = NULL,
    @Correo VARCHAR(120) = NULL, @Nombres NVARCHAR(80) = NULL, @Apellidos NVARCHAR(80) = NULL,
    @TipoDocumento CHAR(3) = NULL, @NumeroDocumento VARCHAR(15) = NULL,
    @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @IdUsuario INT, @TipoDoc CHAR(3), @NumDoc VARCHAR(15);
    SET @Ok = 0;
    BEGIN TRY
        BEGIN TRAN;
        SELECT @IdUsuario = c.IdUsuario, @TipoDoc = ISNULL(@TipoDocumento, u.TipoDocumento), @NumDoc = ISNULL(@NumeroDocumento, u.NumeroDocumento)
        FROM dbo.Cliente c JOIN dbo.Usuario u ON u.IdUsuario = c.IdUsuario
        WHERE c.IdCliente = @IdCliente;
        IF @IdUsuario IS NULL THROW 50075, 'El cliente no existe.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.Distrito WHERE IdDistrito = @IdDistrito AND Estado = 1)
            THROW 50062, 'El distrito seleccionado no es válido.', 1;
        IF @Correo IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.Usuario WHERE Correo = @Correo AND IdUsuario <> @IdUsuario)
            THROW 50060, 'El correo ya está registrado.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE TipoDocumento = @TipoDoc AND NumeroDocumento = @NumDoc AND IdUsuario <> @IdUsuario)
            THROW 50061, 'El documento de identidad ya está registrado.', 1;
        UPDATE dbo.Usuario
        SET Telefono = @Telefono, Correo = ISNULL(@Correo, Correo), Nombres = ISNULL(@Nombres, Nombres),
            Apellidos = ISNULL(@Apellidos, Apellidos), TipoDocumento = @TipoDoc, NumeroDocumento = @NumDoc
        WHERE IdUsuario = @IdUsuario;
        UPDATE dbo.Cliente
        SET Direccion = @Direccion, IdDistrito = @IdDistrito, Referencia = @Referencia, Latitud = @Latitud, Longitud = @Longitud
        WHERE IdCliente = @IdCliente;
        COMMIT;
        SET @Ok = 1; SET @Mensaje = N'Datos actualizados correctamente.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            WHEN ERROR_NUMBER() IN (2601, 2627) THEN N'El correo o el documento ya están registrados.'
                            ELSE N'No se pudo actualizar el cliente.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Cliente_CambiarEstado
    @IdCliente INT, @Activo BIT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @IdUsuario INT;
    SET @Ok = 0;
    BEGIN TRY
        SELECT @IdUsuario = IdUsuario FROM dbo.Cliente WHERE IdCliente = @IdCliente;
        IF @IdUsuario IS NULL THROW 50075, 'El cliente no existe.', 1;
        IF @Activo = 0 AND EXISTS (SELECT 1 FROM dbo.Reserva WHERE IdCliente = @IdCliente AND IdEstado IN (1, 2, 3, 4))
            THROW 50076, 'No se puede desactivar: el cliente tiene reservas en curso.', 1;
        UPDATE dbo.Usuario SET Estado = CASE WHEN @Activo = 1 THEN 'ACTIVO' ELSE 'INACTIVO' END WHERE IdUsuario = @IdUsuario;
        SET @Ok = 1; SET @Mensaje = CASE WHEN @Activo = 1 THEN N'Cliente activado.' ELSE N'Cliente desactivado.' END;
    END TRY
    BEGIN CATCH
        SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo cambiar el estado del cliente.' END;
    END CATCH
END
GO
-- ============================================================================
-- Técnicos
-- ============================================================================
CREATE PROCEDURE dbo.usp_Tecnico_Listar
    @Buscar NVARCHAR(100) = NULL, @EstadoVerificacion VARCHAR(12) = NULL, @Estado VARCHAR(12) = NULL,
    @Pagina INT = 1, @Tam INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT t.IdTecnico, u.IdUsuario, u.Nombres, u.Apellidos, CONCAT(u.Nombres, ' ', u.Apellidos) AS NombreCompleto,
           u.NumeroDocumento, u.Correo, u.Telefono, t.AniosExperiencia, t.EstadoVerificacion, u.Estado,
           t.PuntajePromedio, t.TotalCalificaciones,
           (SELECT STRING_AGG(e.Nombre, ', ') FROM dbo.TecnicoEspecialidad te
            JOIN dbo.Especialidad e ON e.IdEspecialidad = te.IdEspecialidad WHERE te.IdTecnico = t.IdTecnico) AS Especialidades,
           (SELECT STRING_AGG(d.Nombre, ', ') FROM dbo.TecnicoDistrito td
            JOIN dbo.Distrito d ON d.IdDistrito = td.IdDistrito WHERE td.IdTecnico = t.IdTecnico) AS Distritos,
           COUNT(*) OVER () AS TotalRegistros
    FROM dbo.Tecnico t
    JOIN dbo.Usuario u ON u.IdUsuario = t.IdUsuario
    WHERE (@Estado IS NULL OR u.Estado = @Estado)
      AND (@EstadoVerificacion IS NULL OR t.EstadoVerificacion = @EstadoVerificacion)
      AND (@Buscar IS NULL OR u.Nombres LIKE '%' + @Buscar + '%' OR u.Apellidos LIKE '%' + @Buscar + '%'
           OR u.Correo LIKE '%' + @Buscar + '%' OR u.NumeroDocumento LIKE '%' + @Buscar + '%')
    ORDER BY u.Apellidos, u.Nombres
    OFFSET (CASE WHEN @Pagina <= 0 THEN 0 ELSE (@Pagina - 1) * @Tam END) ROWS
    FETCH NEXT (CASE WHEN @Pagina <= 0 THEN 2147483647 ELSE @Tam END) ROWS ONLY;
END
GO
CREATE PROCEDURE dbo.usp_Tecnico_Obtener @IdTecnico INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT t.IdTecnico, t.IdUsuario, u.Correo, u.Nombres, u.Apellidos, u.TipoDocumento, u.NumeroDocumento, u.Telefono,
           u.Estado, t.AniosExperiencia, t.Descripcion, t.FotoRuta, t.EstadoVerificacion, t.FechaVerificacion,
           t.Latitud, t.Longitud, t.PuntajePromedio, t.TotalCalificaciones,
           (SELECT STRING_AGG(CAST(te.IdEspecialidad AS VARCHAR(10)), ',') FROM dbo.TecnicoEspecialidad te
            WHERE te.IdTecnico = t.IdTecnico) AS IdsEspecialidad,
           (SELECT STRING_AGG(td.IdDistrito, ',') FROM dbo.TecnicoDistrito td WHERE td.IdTecnico = t.IdTecnico) AS IdsDistrito,
           CAST(CASE WHEN EXISTS (SELECT 1 FROM dbo.Disponibilidad dp WHERE dp.IdTecnico = t.IdTecnico AND dp.Estado = 1)
                     THEN 1 ELSE 0 END AS BIT) AS TieneDisponibilidad
    FROM dbo.Tecnico t
    JOIN dbo.Usuario u ON u.IdUsuario = t.IdUsuario
    WHERE t.IdTecnico = @IdTecnico;
END
GO
CREATE PROCEDURE dbo.usp_Tecnico_Insertar
    @Correo VARCHAR(120), @ClaveHash VARBINARY(64), @ClaveSalt VARBINARY(32),
    @Nombres NVARCHAR(80), @Apellidos NVARCHAR(80), @TipoDocumento CHAR(3), @NumeroDocumento VARCHAR(15),
    @Telefono VARCHAR(15), @AniosExperiencia TINYINT, @Descripcion NVARCHAR(500),
    @Especialidades VARCHAR(200), @Distritos VARCHAR(500),
    @Latitud DECIMAL(9,6) = NULL, @Longitud DECIMAL(9,6) = NULL,
    @IdTecnico INT OUTPUT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @IdUsuario INT;
    EXEC dbo.usp_Usuario_RegistrarTecnico @Correo = @Correo, @ClaveHash = @ClaveHash, @ClaveSalt = @ClaveSalt,
         @Nombres = @Nombres, @Apellidos = @Apellidos, @TipoDocumento = @TipoDocumento, @NumeroDocumento = @NumeroDocumento,
         @Telefono = @Telefono, @AniosExperiencia = @AniosExperiencia, @Descripcion = @Descripcion,
         @Especialidades = @Especialidades, @Distritos = @Distritos, @Latitud = @Latitud, @Longitud = @Longitud,
         @IdUsuario = @IdUsuario OUTPUT, @IdTecnico = @IdTecnico OUTPUT, @Ok = @Ok OUTPUT, @Mensaje = @Mensaje OUTPUT;
END
GO
CREATE PROCEDURE dbo.usp_Tecnico_Actualizar
    @IdTecnico INT, @AniosExperiencia TINYINT, @Descripcion NVARCHAR(500), @Telefono VARCHAR(15) = NULL,
    @Especialidades VARCHAR(200) = NULL, @Distritos VARCHAR(500) = NULL,
    @Latitud DECIMAL(9,6) = NULL, @Longitud DECIMAL(9,6) = NULL, @FotoRuta VARCHAR(250) = NULL,
    @Correo VARCHAR(120) = NULL, @Nombres NVARCHAR(80) = NULL, @Apellidos NVARCHAR(80) = NULL,
    @TipoDocumento CHAR(3) = NULL, @NumeroDocumento VARCHAR(15) = NULL, @Estricto BIT = 0,
    @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @IdUsuario INT, @TipoDoc CHAR(3), @NumDoc VARCHAR(15);
    SET @Ok = 0;
    BEGIN TRY
        BEGIN TRAN;
        SELECT @IdUsuario = t.IdUsuario, @TipoDoc = ISNULL(@TipoDocumento, u.TipoDocumento), @NumDoc = ISNULL(@NumeroDocumento, u.NumeroDocumento)
        FROM dbo.Tecnico t JOIN dbo.Usuario u ON u.IdUsuario = t.IdUsuario
        WHERE t.IdTecnico = @IdTecnico;
        IF @IdUsuario IS NULL THROW 50080, 'El técnico no existe.', 1;
        IF @Correo IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.Usuario WHERE Correo = @Correo AND IdUsuario <> @IdUsuario)
            THROW 50060, 'El correo ya está registrado.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE TipoDocumento = @TipoDoc AND NumeroDocumento = @NumDoc AND IdUsuario <> @IdUsuario)
            THROW 50061, 'El documento de identidad ya está registrado.', 1;
        UPDATE dbo.Usuario
        SET Telefono = ISNULL(@Telefono, Telefono), Correo = ISNULL(@Correo, Correo), Nombres = ISNULL(@Nombres, Nombres),
            Apellidos = ISNULL(@Apellidos, Apellidos), TipoDocumento = @TipoDoc, NumeroDocumento = @NumDoc
        WHERE IdUsuario = @IdUsuario;
        UPDATE dbo.Tecnico
        SET AniosExperiencia = @AniosExperiencia, Descripcion = @Descripcion, Latitud = @Latitud, Longitud = @Longitud,
            FotoRuta = ISNULL(@FotoRuta, FotoRuta)
        WHERE IdTecnico = @IdTecnico;
        IF @Especialidades IS NOT NULL
        BEGIN
            DELETE dbo.TecnicoEspecialidad WHERE IdTecnico = @IdTecnico;
            INSERT dbo.TecnicoEspecialidad (IdTecnico, IdEspecialidad)
            SELECT DISTINCT @IdTecnico, e.IdEspecialidad
            FROM STRING_SPLIT(@Especialidades, ',') s
            JOIN dbo.Especialidad e ON e.IdEspecialidad = TRY_CAST(LTRIM(RTRIM(s.value)) AS INT) AND e.Estado = 1;
        END
        IF @Distritos IS NOT NULL
        BEGIN
            DELETE dbo.TecnicoDistrito WHERE IdTecnico = @IdTecnico;
            INSERT dbo.TecnicoDistrito (IdTecnico, IdDistrito)
            SELECT DISTINCT @IdTecnico, d.IdDistrito
            FROM STRING_SPLIT(@Distritos, ',') s
            JOIN dbo.Distrito d ON d.IdDistrito = LTRIM(RTRIM(s.value)) AND d.Estado = 1 AND d.EsCobertura = 1;
        END
        IF @Estricto = 1 AND (NOT EXISTS (SELECT 1 FROM dbo.TecnicoEspecialidad WHERE IdTecnico = @IdTecnico)
                              OR NOT EXISTS (SELECT 1 FROM dbo.TecnicoDistrito WHERE IdTecnico = @IdTecnico))
            THROW 50081, 'El técnico debe tener al menos una especialidad y un distrito de atención.', 1;
        COMMIT;
        SET @Ok = 1; SET @Mensaje = N'Datos actualizados correctamente.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            WHEN ERROR_NUMBER() IN (2601, 2627) THEN N'El correo o el documento ya están registrados.'
                            ELSE N'No se pudo actualizar el técnico.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Tecnico_CambiarEstado
    @IdTecnico INT, @Activo BIT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @IdUsuario INT, @Verificacion VARCHAR(12);
    SET @Ok = 0;
    BEGIN TRY
        SELECT @IdUsuario = IdUsuario, @Verificacion = EstadoVerificacion FROM dbo.Tecnico WHERE IdTecnico = @IdTecnico;
        IF @IdUsuario IS NULL THROW 50080, 'El técnico no existe.', 1;
        IF @Activo = 0 AND EXISTS (SELECT 1 FROM dbo.Reserva WHERE IdTecnico = @IdTecnico AND IdEstado IN (1, 2, 3, 4))
            THROW 50082, 'No se puede desactivar: el técnico tiene reservas en curso.', 1;
        UPDATE dbo.Usuario
        SET Estado = CASE WHEN @Activo = 0 THEN 'INACTIVO' WHEN @Verificacion = 'VERIFICADO' THEN 'ACTIVO' ELSE 'PENDIENTE' END
        WHERE IdUsuario = @IdUsuario;
        SET @Ok = 1; SET @Mensaje = CASE WHEN @Activo = 1 THEN N'Técnico activado.' ELSE N'Técnico desactivado.' END;
    END TRY
    BEGIN CATCH
        SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo cambiar el estado del técnico.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Tecnico_ObtenerPerfil @IdTecnico INT, @SoloVisible BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Visible BIT = 0;
    IF EXISTS (SELECT 1 FROM dbo.Tecnico t JOIN dbo.Usuario u ON u.IdUsuario = t.IdUsuario
               WHERE t.IdTecnico = @IdTecnico AND t.EstadoVerificacion = 'VERIFICADO' AND u.Estado = 'ACTIVO'
                 AND EXISTS (SELECT 1 FROM dbo.TecnicoEspecialidad te WHERE te.IdTecnico = t.IdTecnico)
                 AND EXISTS (SELECT 1 FROM dbo.TecnicoDistrito td WHERE td.IdTecnico = t.IdTecnico)
                 AND EXISTS (SELECT 1 FROM dbo.Disponibilidad dp WHERE dp.IdTecnico = t.IdTecnico AND dp.Estado = 1))
        SET @Visible = 1;
    SELECT t.IdTecnico, u.Nombres, u.Apellidos, t.AniosExperiencia, t.Descripcion, t.FotoRuta, t.PuntajePromedio,
           t.TotalCalificaciones, t.Latitud, t.Longitud, t.EstadoVerificacion, @Visible AS Visible
    FROM dbo.Tecnico t
    JOIN dbo.Usuario u ON u.IdUsuario = t.IdUsuario
    WHERE t.IdTecnico = @IdTecnico AND (@SoloVisible = 0 OR @Visible = 1);
    SELECT e.IdEspecialidad, e.Nombre, e.Icono
    FROM dbo.TecnicoEspecialidad te
    JOIN dbo.Especialidad e ON e.IdEspecialidad = te.IdEspecialidad
    WHERE te.IdTecnico = @IdTecnico AND (@SoloVisible = 0 OR @Visible = 1)
    ORDER BY e.Nombre;
    SELECT d.IdDistrito, d.Nombre
    FROM dbo.TecnicoDistrito td
    JOIN dbo.Distrito d ON d.IdDistrito = td.IdDistrito
    WHERE td.IdTecnico = @IdTecnico AND (@SoloVisible = 0 OR @Visible = 1)
    ORDER BY d.Nombre;
END
GO
CREATE PROCEDURE dbo.usp_Tecnico_HorariosLibres @IdTecnico INT, @Fecha DATE, @DuracionMin INT = 60
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Gran INT = CAST((SELECT Valor FROM dbo.Parametro WHERE Clave = 'GRANULARIDAD_MIN') AS INT),
            @HorasMin INT = CAST((SELECT Valor FROM dbo.Parametro WHERE Clave = 'HORAS_MIN_ANTICIPACION') AS INT),
            @DiasMax INT = CAST((SELECT Valor FROM dbo.Parametro WHERE Clave = 'DIAS_MAX_RESERVA') AS INT),
            @Dia TINYINT = ((DATEPART(WEEKDAY, @Fecha) + @@DATEFIRST - 2) % 7) + 1,
            @Bloques INT;
    SET @DuracionMin = CEILING(ISNULL(NULLIF(@DuracionMin, 0), @Gran) * 1.0 / @Gran) * @Gran;
    SET @Bloques = @DuracionMin / @Gran;
    IF @Fecha < CAST(SYSDATETIME() AS DATE) OR @Fecha > DATEADD(DAY, @DiasMax, CAST(SYSDATETIME() AS DATE)) RETURN;
    ;WITH N AS (
        SELECT TOP (1440 / @Gran) CAST((ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) - 1) * @Gran AS INT) AS Ini
        FROM sys.all_objects
    ),
    Libres AS (
        SELECT N.Ini
        FROM N
        WHERE EXISTS (SELECT 1 FROM dbo.Disponibilidad d
                      WHERE d.IdTecnico = @IdTecnico AND d.DiaSemana = @Dia AND d.Estado = 1
                        AND DATEDIFF(MINUTE, CAST('00:00:00' AS TIME), d.HoraInicio) <= N.Ini
                        AND DATEDIFF(MINUTE, CAST('00:00:00' AS TIME), d.HoraFin) >= N.Ini + @Gran)
          AND NOT EXISTS (SELECT 1 FROM dbo.BloqueoAgenda b
                          WHERE b.IdTecnico = @IdTecnico AND b.Fecha = @Fecha
                            AND DATEDIFF(MINUTE, CAST('00:00:00' AS TIME), b.HoraInicio) < N.Ini + @Gran
                            AND DATEDIFF(MINUTE, CAST('00:00:00' AS TIME), b.HoraFin) > N.Ini)
          AND NOT EXISTS (SELECT 1 FROM dbo.Reserva r
                          WHERE r.IdTecnico = @IdTecnico AND r.Fecha = @Fecha AND r.IdEstado IN (1, 2, 3)
                            AND DATEDIFF(MINUTE, CAST('00:00:00' AS TIME), r.HoraInicio) < N.Ini + @Gran
                            AND DATEDIFF(MINUTE, CAST('00:00:00' AS TIME), r.HoraFin) > N.Ini)
    )
    SELECT CAST(DATEADD(MINUTE, L.Ini, CAST('00:00:00' AS TIME(0))) AS TIME(0)) AS Inicio,
           CAST(DATEADD(MINUTE, (L.Ini + @DuracionMin) % 1440, CAST('00:00:00' AS TIME(0))) AS TIME(0)) AS Fin
    FROM Libres L
    WHERE L.Ini + @DuracionMin <= 1440
      AND (SELECT COUNT(*) FROM Libres L2 WHERE L2.Ini >= L.Ini AND L2.Ini < L.Ini + @DuracionMin) = @Bloques
      AND DATEADD(MINUTE, L.Ini, CAST(@Fecha AS DATETIME2(0))) >= DATEADD(HOUR, @HorasMin, SYSDATETIME())
    ORDER BY L.Ini;
END
GO
CREATE PROCEDURE dbo.usp_Tecnico_Verificar
    @IdTecnico INT, @Resultado VARCHAR(12), @Observacion NVARCHAR(250) = NULL, @IdAdmin INT,
    @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @IdUsuario INT, @Aprobados INT;
    SET @Ok = 0;
    BEGIN TRY
        BEGIN TRAN;
        SELECT @IdUsuario = IdUsuario FROM dbo.Tecnico WITH (UPDLOCK) WHERE IdTecnico = @IdTecnico;
        IF @IdUsuario IS NULL THROW 50080, 'El técnico no existe.', 1;
        IF @Resultado NOT IN ('VERIFICADO', 'OBSERVADO', 'RECHAZADO') THROW 50083, 'Resultado de verificación inválido.', 1;
        IF @Resultado IN ('OBSERVADO', 'RECHAZADO') AND NULLIF(LTRIM(RTRIM(@Observacion)), '') IS NULL
            THROW 50084, 'Debe indicar la observación o el motivo.', 1;
        IF @Resultado = 'VERIFICADO'
        BEGIN
            SELECT @Aprobados = COUNT(*)
            FROM (SELECT d.TipoDocumento, d.Estado,
                         ROW_NUMBER() OVER (PARTITION BY d.TipoDocumento ORDER BY d.FechaSubida DESC, d.IdDocumento DESC) AS rn
                  FROM dbo.DocumentoTecnico d
                  WHERE d.IdTecnico = @IdTecnico AND d.TipoDocumento IN ('DNI', 'ANTECEDENTES', 'CERTIFICADO')) x
            WHERE x.rn = 1 AND x.Estado = 'APROBADO';
            IF @Aprobados < 3 THROW 50085, 'Los tres documentos obligatorios (DNI, antecedentes y certificado) deben estar aprobados.', 1;
        END
        UPDATE dbo.Tecnico
        SET EstadoVerificacion = @Resultado, FechaVerificacion = SYSDATETIME(), IdUsuarioVerificador = @IdAdmin
        WHERE IdTecnico = @IdTecnico;
        IF @Resultado = 'VERIFICADO'
            UPDATE dbo.Usuario SET Estado = 'ACTIVO' WHERE IdUsuario = @IdUsuario AND Estado = 'PENDIENTE';
        INSERT dbo.Notificacion (IdUsuario, Tipo, Titulo, Mensaje, Url)
        VALUES (@IdUsuario, 'VERIFICACION',
                CASE @Resultado WHEN 'VERIFICADO' THEN N'Cuenta verificada' WHEN 'OBSERVADO' THEN N'Documentos observados' ELSE N'Verificación rechazada' END,
                CASE @Resultado WHEN 'VERIFICADO' THEN N'Tu cuenta fue verificada. Configura tu disponibilidad para recibir solicitudes.'
                                ELSE LEFT(CONCAT(N'Revisión de documentos: ', @Observacion), 250) END,
                CASE @Resultado WHEN 'VERIFICADO' THEN '/Disponibilidad/Index' ELSE '/Documento/Index' END);
        COMMIT;
        SET @Ok = 1; SET @Mensaje = CONCAT(N'Técnico marcado como ', @Resultado, N'.');
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo registrar la verificación.' END;
    END CATCH
END
GO
-- ============================================================================
-- Documentos del técnico
-- ============================================================================
CREATE PROCEDURE dbo.usp_Documento_Insertar
    @IdTecnico INT, @TipoDocumento VARCHAR(15), @NombreOriginal NVARCHAR(150), @RutaArchivo VARCHAR(250),
    @ContentType VARCHAR(60), @TamanoBytes INT,
    @IdDocumento INT OUTPUT, @EnRevision BIT OUTPUT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Verificacion VARCHAR(12), @Cargados INT, @Nombre NVARCHAR(170);
    SET @IdDocumento = 0; SET @EnRevision = 0; SET @Ok = 0;
    BEGIN TRY
        BEGIN TRAN;
        SELECT @Verificacion = t.EstadoVerificacion, @Nombre = CONCAT(u.Nombres, ' ', u.Apellidos)
        FROM dbo.Tecnico t WITH (UPDLOCK) JOIN dbo.Usuario u ON u.IdUsuario = t.IdUsuario
        WHERE t.IdTecnico = @IdTecnico;
        IF @Verificacion IS NULL THROW 50080, 'El técnico no existe.', 1;
        IF @Verificacion IN ('VERIFICADO', 'RECHAZADO') THROW 50086, 'No se pueden cargar documentos en el estado actual de verificación.', 1;
        INSERT dbo.DocumentoTecnico (IdTecnico, TipoDocumento, NombreOriginal, RutaArchivo, ContentType, TamanoBytes)
        VALUES (@IdTecnico, @TipoDocumento, @NombreOriginal, @RutaArchivo, @ContentType, @TamanoBytes);
        SET @IdDocumento = SCOPE_IDENTITY();
        SELECT @Cargados = COUNT(*)
        FROM (SELECT d.TipoDocumento, d.Estado,
                     ROW_NUMBER() OVER (PARTITION BY d.TipoDocumento ORDER BY d.FechaSubida DESC, d.IdDocumento DESC) AS rn
              FROM dbo.DocumentoTecnico d
              WHERE d.IdTecnico = @IdTecnico AND d.TipoDocumento IN ('DNI', 'ANTECEDENTES', 'CERTIFICADO')) x
        WHERE x.rn = 1 AND x.Estado IN ('PENDIENTE', 'APROBADO');
        IF @Cargados = 3 AND @Verificacion IN ('PENDIENTE', 'OBSERVADO')
        BEGIN
            UPDATE dbo.Tecnico SET EstadoVerificacion = 'EN_REVISION' WHERE IdTecnico = @IdTecnico;
            INSERT dbo.Notificacion (IdUsuario, Tipo, Titulo, Mensaje, Url)
            SELECT a.IdUsuario, 'VERIFICACION', N'Técnico por verificar',
                   LEFT(CONCAT(N'El técnico ', @Nombre, N' envió sus documentos para revisión.'), 250), '/Verificacion/Index'
            FROM dbo.Usuario a WHERE a.IdRol = 1 AND a.Estado = 'ACTIVO';
            SET @EnRevision = 1;
        END
        COMMIT;
        SET @Ok = 1;
        SET @Mensaje = CASE WHEN @EnRevision = 1 THEN N'Documento cargado. Tu verificación pasó a revisión.' ELSE N'Documento cargado correctamente.' END;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SET @IdDocumento = 0; SET @EnRevision = 0; SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo registrar el documento.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Documento_ListarPorTecnico @IdTecnico INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.IdDocumento, d.IdTecnico, d.TipoDocumento, d.NombreOriginal, d.ContentType, d.TamanoBytes, d.Estado,
           d.Observacion, d.FechaSubida, d.FechaRevision,
           CAST(CASE WHEN ROW_NUMBER() OVER (PARTITION BY d.TipoDocumento ORDER BY d.FechaSubida DESC, d.IdDocumento DESC) = 1
                     THEN 1 ELSE 0 END AS BIT) AS EsVigente
    FROM dbo.DocumentoTecnico d
    WHERE d.IdTecnico = @IdTecnico
    ORDER BY d.TipoDocumento, d.FechaSubida DESC, d.IdDocumento DESC;
END
GO
CREATE PROCEDURE dbo.usp_Documento_Obtener @IdDocumento INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.IdDocumento, d.IdTecnico, t.IdUsuario AS IdUsuarioTecnico, d.TipoDocumento, d.NombreOriginal, d.RutaArchivo,
           d.ContentType, d.TamanoBytes, d.Estado, d.Observacion, d.FechaSubida, d.FechaRevision
    FROM dbo.DocumentoTecnico d
    JOIN dbo.Tecnico t ON t.IdTecnico = d.IdTecnico
    WHERE d.IdDocumento = @IdDocumento;
END
GO
CREATE PROCEDURE dbo.usp_Documento_Revisar
    @IdDocumento INT, @Aprobado BIT, @Observacion NVARCHAR(250) = NULL, @IdAdmin INT,
    @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @IdTecnico INT, @IdUsuarioTec INT, @Tipo VARCHAR(15), @Verificacion VARCHAR(12);
    SET @Ok = 0;
    BEGIN TRY
        BEGIN TRAN;
        SELECT @IdTecnico = d.IdTecnico, @Tipo = d.TipoDocumento, @IdUsuarioTec = t.IdUsuario, @Verificacion = t.EstadoVerificacion
        FROM dbo.DocumentoTecnico d WITH (UPDLOCK) JOIN dbo.Tecnico t ON t.IdTecnico = d.IdTecnico
        WHERE d.IdDocumento = @IdDocumento;
        IF @IdTecnico IS NULL THROW 50087, 'El documento no existe.', 1;
        IF @Aprobado = 0 AND NULLIF(LTRIM(RTRIM(@Observacion)), '') IS NULL
            THROW 50084, 'Debe indicar la observación o el motivo.', 1;
        UPDATE dbo.DocumentoTecnico
        SET Estado = CASE WHEN @Aprobado = 1 THEN 'APROBADO' ELSE 'RECHAZADO' END,
            Observacion = CASE WHEN @Aprobado = 1 THEN NULL ELSE @Observacion END,
            FechaRevision = SYSDATETIME(), IdUsuarioRevisor = @IdAdmin
        WHERE IdDocumento = @IdDocumento;
        IF @Aprobado = 0 AND @Verificacion IN ('PENDIENTE', 'EN_REVISION')
            UPDATE dbo.Tecnico SET EstadoVerificacion = 'OBSERVADO' WHERE IdTecnico = @IdTecnico;
        INSERT dbo.Notificacion (IdUsuario, Tipo, Titulo, Mensaje, Url)
        VALUES (@IdUsuarioTec, 'VERIFICACION',
                CASE WHEN @Aprobado = 1 THEN N'Documento aprobado' ELSE N'Documento rechazado' END,
                CASE WHEN @Aprobado = 1 THEN CONCAT(N'Tu documento ', @Tipo, N' fue aprobado.')
                     ELSE LEFT(CONCAT(N'Tu documento ', @Tipo, N' fue rechazado: ', @Observacion), 250) END,
                '/Documento/Index');
        COMMIT;
        SET @Ok = 1; SET @Mensaje = CASE WHEN @Aprobado = 1 THEN N'Documento aprobado.' ELSE N'Documento rechazado.' END;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo registrar la revisión.' END;
    END CATCH
END
GO
-- ============================================================================
-- Especialidades
-- ============================================================================
CREATE PROCEDURE dbo.usp_Especialidad_Listar
    @Buscar NVARCHAR(100) = NULL, @Estado BIT = NULL, @Pagina INT = 1, @Tam INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT e.IdEspecialidad, e.Nombre, e.Descripcion, e.Icono, e.Estado,
           (SELECT COUNT(*) FROM dbo.Servicio s WHERE s.IdEspecialidad = e.IdEspecialidad AND s.Estado = 1) AS ServiciosActivos,
           COUNT(*) OVER () AS TotalRegistros
    FROM dbo.Especialidad e
    WHERE (@Estado IS NULL OR e.Estado = @Estado)
      AND (@Buscar IS NULL OR e.Nombre LIKE '%' + @Buscar + '%' OR e.Descripcion LIKE '%' + @Buscar + '%')
    ORDER BY e.Nombre
    OFFSET (CASE WHEN @Pagina <= 0 THEN 0 ELSE (@Pagina - 1) * @Tam END) ROWS
    FETCH NEXT (CASE WHEN @Pagina <= 0 THEN 2147483647 ELSE @Tam END) ROWS ONLY;
END
GO
CREATE PROCEDURE dbo.usp_Especialidad_Obtener @IdEspecialidad INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdEspecialidad, Nombre, Descripcion, Icono, Estado FROM dbo.Especialidad WHERE IdEspecialidad = @IdEspecialidad;
END
GO
CREATE PROCEDURE dbo.usp_Especialidad_Insertar
    @Nombre NVARCHAR(60), @Descripcion NVARCHAR(200) = NULL, @Icono VARCHAR(40) = NULL,
    @IdEspecialidad INT OUTPUT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @IdEspecialidad = 0; SET @Ok = 0;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM dbo.Especialidad WHERE Nombre = @Nombre) THROW 50090, 'Ya existe una especialidad con ese nombre.', 1;
        INSERT dbo.Especialidad (Nombre, Descripcion, Icono) VALUES (@Nombre, @Descripcion, @Icono);
        SET @IdEspecialidad = SCOPE_IDENTITY();
        SET @Ok = 1; SET @Mensaje = N'Especialidad registrada correctamente.';
    END TRY
    BEGIN CATCH
        SET @IdEspecialidad = 0; SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            WHEN ERROR_NUMBER() IN (2601, 2627) THEN N'Ya existe una especialidad con ese nombre.'
                            ELSE N'No se pudo registrar la especialidad.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Especialidad_Actualizar
    @IdEspecialidad INT, @Nombre NVARCHAR(60), @Descripcion NVARCHAR(200) = NULL, @Icono VARCHAR(40) = NULL,
    @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @Ok = 0;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Especialidad WHERE IdEspecialidad = @IdEspecialidad) THROW 50090, 'La especialidad no existe.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Especialidad WHERE Nombre = @Nombre AND IdEspecialidad <> @IdEspecialidad)
            THROW 50090, 'Ya existe una especialidad con ese nombre.', 1;
        UPDATE dbo.Especialidad SET Nombre = @Nombre, Descripcion = @Descripcion, Icono = @Icono WHERE IdEspecialidad = @IdEspecialidad;
        SET @Ok = 1; SET @Mensaje = N'Especialidad actualizada correctamente.';
    END TRY
    BEGIN CATCH
        SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            WHEN ERROR_NUMBER() IN (2601, 2627) THEN N'Ya existe una especialidad con ese nombre.'
                            ELSE N'No se pudo actualizar la especialidad.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Especialidad_CambiarEstado
    @IdEspecialidad INT, @Estado BIT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @Ok = 0;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Especialidad WHERE IdEspecialidad = @IdEspecialidad) THROW 50090, 'La especialidad no existe.', 1;
        IF @Estado = 0 AND EXISTS (SELECT 1 FROM dbo.Servicio WHERE IdEspecialidad = @IdEspecialidad AND Estado = 1)
            THROW 50094, 'No se puede desactivar: la especialidad tiene servicios activos.', 1;
        UPDATE dbo.Especialidad SET Estado = @Estado WHERE IdEspecialidad = @IdEspecialidad;
        SET @Ok = 1; SET @Mensaje = CASE WHEN @Estado = 1 THEN N'Especialidad activada.' ELSE N'Especialidad desactivada.' END;
    END TRY
    BEGIN CATCH
        SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo cambiar el estado.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Especialidad_Combo
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdEspecialidad, Nombre, Icono FROM dbo.Especialidad WHERE Estado = 1 ORDER BY Nombre;
END
GO
-- ============================================================================
-- Servicios
-- ============================================================================
CREATE PROCEDURE dbo.usp_Servicio_Listar
    @Buscar NVARCHAR(100) = NULL, @IdEspecialidad INT = NULL, @Estado BIT = NULL, @Pagina INT = 1, @Tam INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT s.IdServicio, s.IdEspecialidad, e.Nombre AS Especialidad, s.Nombre, s.Descripcion, s.PrecioBase,
           s.DuracionMinutos, s.Estado, COUNT(*) OVER () AS TotalRegistros
    FROM dbo.Servicio s
    JOIN dbo.Especialidad e ON e.IdEspecialidad = s.IdEspecialidad
    WHERE (@IdEspecialidad IS NULL OR s.IdEspecialidad = @IdEspecialidad)
      AND (@Estado IS NULL OR s.Estado = @Estado)
      AND (@Buscar IS NULL OR s.Nombre LIKE '%' + @Buscar + '%' OR s.Descripcion LIKE '%' + @Buscar + '%')
    ORDER BY e.Nombre, s.Nombre
    OFFSET (CASE WHEN @Pagina <= 0 THEN 0 ELSE (@Pagina - 1) * @Tam END) ROWS
    FETCH NEXT (CASE WHEN @Pagina <= 0 THEN 2147483647 ELSE @Tam END) ROWS ONLY;
END
GO
CREATE PROCEDURE dbo.usp_Servicio_Obtener @IdServicio INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT s.IdServicio, s.IdEspecialidad, e.Nombre AS Especialidad, s.Nombre, s.Descripcion, s.PrecioBase,
           s.DuracionMinutos, s.Estado, e.Estado AS EspecialidadActiva
    FROM dbo.Servicio s
    JOIN dbo.Especialidad e ON e.IdEspecialidad = s.IdEspecialidad
    WHERE s.IdServicio = @IdServicio;
END
GO
CREATE PROCEDURE dbo.usp_Servicio_Insertar
    @IdEspecialidad INT, @Nombre NVARCHAR(100), @Descripcion NVARCHAR(300) = NULL, @PrecioBase DECIMAL(10,2),
    @DuracionMinutos SMALLINT, @IdServicio INT OUTPUT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @IdServicio = 0; SET @Ok = 0;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Especialidad WHERE IdEspecialidad = @IdEspecialidad AND Estado = 1)
            THROW 50090, 'La especialidad no es válida.', 1;
        IF @PrecioBase <= 0 THROW 50090, 'El precio base debe ser mayor a cero.', 1;
        IF @DuracionMinutos <= 0 THROW 50090, 'La duración debe ser mayor a cero.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Servicio WHERE IdEspecialidad = @IdEspecialidad AND Nombre = @Nombre)
            THROW 50090, 'Ya existe un servicio con ese nombre en la especialidad.', 1;
        INSERT dbo.Servicio (IdEspecialidad, Nombre, Descripcion, PrecioBase, DuracionMinutos)
        VALUES (@IdEspecialidad, @Nombre, @Descripcion, @PrecioBase, @DuracionMinutos);
        SET @IdServicio = SCOPE_IDENTITY();
        SET @Ok = 1; SET @Mensaje = N'Servicio registrado correctamente.';
    END TRY
    BEGIN CATCH
        SET @IdServicio = 0; SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            WHEN ERROR_NUMBER() IN (2601, 2627) THEN N'Ya existe un servicio con ese nombre en la especialidad.'
                            ELSE N'No se pudo registrar el servicio.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Servicio_Actualizar
    @IdServicio INT, @IdEspecialidad INT, @Nombre NVARCHAR(100), @Descripcion NVARCHAR(300) = NULL, @PrecioBase DECIMAL(10,2),
    @DuracionMinutos SMALLINT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @Ok = 0;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Servicio WHERE IdServicio = @IdServicio) THROW 50090, 'El servicio no existe.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.Especialidad WHERE IdEspecialidad = @IdEspecialidad AND Estado = 1)
            THROW 50090, 'La especialidad no es válida.', 1;
        IF @PrecioBase <= 0 THROW 50090, 'El precio base debe ser mayor a cero.', 1;
        IF @DuracionMinutos <= 0 THROW 50090, 'La duración debe ser mayor a cero.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Servicio WHERE IdEspecialidad = @IdEspecialidad AND Nombre = @Nombre AND IdServicio <> @IdServicio)
            THROW 50090, 'Ya existe un servicio con ese nombre en la especialidad.', 1;
        UPDATE dbo.Servicio
        SET IdEspecialidad = @IdEspecialidad, Nombre = @Nombre, Descripcion = @Descripcion,
            PrecioBase = @PrecioBase, DuracionMinutos = @DuracionMinutos
        WHERE IdServicio = @IdServicio;
        SET @Ok = 1; SET @Mensaje = N'Servicio actualizado correctamente.';
    END TRY
    BEGIN CATCH
        SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            WHEN ERROR_NUMBER() IN (2601, 2627) THEN N'Ya existe un servicio con ese nombre en la especialidad.'
                            ELSE N'No se pudo actualizar el servicio.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Servicio_CambiarEstado
    @IdServicio INT, @Estado BIT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @Ok = 0;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Servicio WHERE IdServicio = @IdServicio) THROW 50090, 'El servicio no existe.', 1;
        IF @Estado = 1 AND NOT EXISTS (SELECT 1 FROM dbo.Servicio s JOIN dbo.Especialidad e ON e.IdEspecialidad = s.IdEspecialidad
                                       WHERE s.IdServicio = @IdServicio AND e.Estado = 1)
            THROW 50094, 'No se puede activar: la especialidad del servicio está desactivada.', 1;
        UPDATE dbo.Servicio SET Estado = @Estado WHERE IdServicio = @IdServicio;
        SET @Ok = 1; SET @Mensaje = CASE WHEN @Estado = 1 THEN N'Servicio activado.' ELSE N'Servicio desactivado.' END;
    END TRY
    BEGIN CATCH
        SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo cambiar el estado.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Servicio_Catalogo
    @Buscar NVARCHAR(100) = NULL, @IdEspecialidad INT = NULL, @PrecioMin DECIMAL(10,2) = NULL, @PrecioMax DECIMAL(10,2) = NULL,
    @Orden VARCHAR(12) = 'NOMBRE', @Pagina INT = 1, @Tam INT = 12
AS
BEGIN
    SET NOCOUNT ON;
    SELECT s.IdServicio, s.IdEspecialidad, e.Nombre AS Especialidad, e.Icono, s.Nombre, s.Descripcion, s.PrecioBase,
           s.DuracionMinutos, COUNT(*) OVER () AS TotalRegistros
    FROM dbo.Servicio s
    JOIN dbo.Especialidad e ON e.IdEspecialidad = s.IdEspecialidad
    WHERE s.Estado = 1 AND e.Estado = 1
      AND (@IdEspecialidad IS NULL OR s.IdEspecialidad = @IdEspecialidad)
      AND (@PrecioMin IS NULL OR s.PrecioBase >= @PrecioMin)
      AND (@PrecioMax IS NULL OR s.PrecioBase <= @PrecioMax)
      AND (@Buscar IS NULL OR s.Nombre LIKE '%' + @Buscar + '%' OR s.Descripcion LIKE '%' + @Buscar + '%')
    ORDER BY CASE WHEN @Orden = 'PRECIO_ASC' THEN s.PrecioBase END ASC,
             CASE WHEN @Orden = 'PRECIO_DESC' THEN s.PrecioBase END DESC,
             CASE WHEN @Orden = 'DURACION' THEN s.DuracionMinutos END ASC,
             s.Nombre
    OFFSET (CASE WHEN @Pagina <= 0 THEN 0 ELSE (@Pagina - 1) * @Tam END) ROWS
    FETCH NEXT (CASE WHEN @Pagina <= 0 THEN 2147483647 ELSE @Tam END) ROWS ONLY;
END
GO
-- ============================================================================
-- Materiales
-- ============================================================================
CREATE PROCEDURE dbo.usp_Material_Listar
    @Buscar NVARCHAR(100) = NULL, @IdEspecialidad INT = NULL, @Estado BIT = NULL, @SoloStockBajo BIT = 0,
    @Pagina INT = 1, @Tam INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT m.IdMaterial, m.Codigo, m.IdEspecialidad, e.Nombre AS Especialidad, m.Nombre, m.Descripcion, m.UnidadMedida,
           m.PrecioUnitario, m.Stock, m.StockMinimo, m.Estado,
           CAST(CASE WHEN m.Stock <= m.StockMinimo THEN 1 ELSE 0 END AS BIT) AS StockBajo,
           COUNT(*) OVER () AS TotalRegistros
    FROM dbo.Material m
    JOIN dbo.Especialidad e ON e.IdEspecialidad = m.IdEspecialidad
    WHERE (@IdEspecialidad IS NULL OR m.IdEspecialidad = @IdEspecialidad)
      AND (@Estado IS NULL OR m.Estado = @Estado)
      AND (@SoloStockBajo = 0 OR m.Stock <= m.StockMinimo)
      AND (@Buscar IS NULL OR m.Nombre LIKE '%' + @Buscar + '%' OR m.Codigo LIKE '%' + @Buscar + '%')
    ORDER BY e.Nombre, m.Nombre
    OFFSET (CASE WHEN @Pagina <= 0 THEN 0 ELSE (@Pagina - 1) * @Tam END) ROWS
    FETCH NEXT (CASE WHEN @Pagina <= 0 THEN 2147483647 ELSE @Tam END) ROWS ONLY;
END
GO
CREATE PROCEDURE dbo.usp_Material_Obtener @IdMaterial INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT m.IdMaterial, m.Codigo, m.IdEspecialidad, e.Nombre AS Especialidad, m.Nombre, m.Descripcion, m.UnidadMedida,
           m.PrecioUnitario, m.Stock, m.StockMinimo, m.Estado, e.Estado AS EspecialidadActiva
    FROM dbo.Material m
    JOIN dbo.Especialidad e ON e.IdEspecialidad = m.IdEspecialidad
    WHERE m.IdMaterial = @IdMaterial;
END
GO
CREATE PROCEDURE dbo.usp_Material_Insertar
    @Codigo VARCHAR(20), @IdEspecialidad INT, @Nombre NVARCHAR(100), @Descripcion NVARCHAR(250) = NULL,
    @UnidadMedida VARCHAR(20), @PrecioUnitario DECIMAL(10,2), @Stock INT = 0, @StockMinimo INT = 0,
    @IdMaterial INT OUTPUT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @IdMaterial = 0; SET @Ok = 0;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Especialidad WHERE IdEspecialidad = @IdEspecialidad AND Estado = 1)
            THROW 50092, 'La especialidad no es válida.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Material WHERE Codigo = @Codigo) THROW 50092, 'Ya existe un material con ese código.', 1;
        IF @PrecioUnitario <= 0 THROW 50092, 'El precio debe ser mayor a cero.', 1;
        IF @Stock < 0 OR @StockMinimo < 0 THROW 50092, 'El stock y el stock mínimo no pueden ser negativos.', 1;
        INSERT dbo.Material (Codigo, IdEspecialidad, Nombre, Descripcion, UnidadMedida, PrecioUnitario, Stock, StockMinimo)
        VALUES (@Codigo, @IdEspecialidad, @Nombre, @Descripcion, @UnidadMedida, @PrecioUnitario, @Stock, @StockMinimo);
        SET @IdMaterial = SCOPE_IDENTITY();
        SET @Ok = 1; SET @Mensaje = N'Material registrado correctamente.';
    END TRY
    BEGIN CATCH
        SET @IdMaterial = 0; SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            WHEN ERROR_NUMBER() IN (2601, 2627) THEN N'Ya existe un material con ese código.'
                            ELSE N'No se pudo registrar el material.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Material_Actualizar
    @IdMaterial INT, @Codigo VARCHAR(20), @IdEspecialidad INT, @Nombre NVARCHAR(100), @Descripcion NVARCHAR(250) = NULL,
    @UnidadMedida VARCHAR(20), @PrecioUnitario DECIMAL(10,2), @StockMinimo INT = 0,
    @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @Ok = 0;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Material WHERE IdMaterial = @IdMaterial) THROW 50092, 'El material no existe.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.Especialidad WHERE IdEspecialidad = @IdEspecialidad AND Estado = 1)
            THROW 50092, 'La especialidad no es válida.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Material WHERE Codigo = @Codigo AND IdMaterial <> @IdMaterial)
            THROW 50092, 'Ya existe un material con ese código.', 1;
        IF @PrecioUnitario <= 0 THROW 50092, 'El precio debe ser mayor a cero.', 1;
        IF @StockMinimo < 0 THROW 50092, 'El stock mínimo no puede ser negativo.', 1;
        UPDATE dbo.Material
        SET Codigo = @Codigo, IdEspecialidad = @IdEspecialidad, Nombre = @Nombre, Descripcion = @Descripcion,
            UnidadMedida = @UnidadMedida, PrecioUnitario = @PrecioUnitario, StockMinimo = @StockMinimo
        WHERE IdMaterial = @IdMaterial;
        SET @Ok = 1; SET @Mensaje = N'Material actualizado correctamente.';
    END TRY
    BEGIN CATCH
        SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            WHEN ERROR_NUMBER() IN (2601, 2627) THEN N'Ya existe un material con ese código.'
                            ELSE N'No se pudo actualizar el material.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Material_CambiarEstado
    @IdMaterial INT, @Estado BIT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @Ok = 0;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Material WHERE IdMaterial = @IdMaterial) THROW 50092, 'El material no existe.', 1;
        UPDATE dbo.Material SET Estado = @Estado WHERE IdMaterial = @IdMaterial;
        SET @Ok = 1; SET @Mensaje = CASE WHEN @Estado = 1 THEN N'Material activado.' ELSE N'Material desactivado.' END;
    END TRY
    BEGIN CATCH
        SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo cambiar el estado.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Material_Catalogo
    @Buscar NVARCHAR(100) = NULL, @IdEspecialidad INT = NULL, @PrecioMin DECIMAL(10,2) = NULL, @PrecioMax DECIMAL(10,2) = NULL,
    @Orden VARCHAR(12) = 'NOMBRE', @Pagina INT = 1, @Tam INT = 12
AS
BEGIN
    SET NOCOUNT ON;
    SELECT m.IdMaterial, m.Codigo, m.IdEspecialidad, e.Nombre AS Especialidad, e.Icono, m.Nombre, m.Descripcion,
           m.UnidadMedida, m.PrecioUnitario, m.Stock, CAST(CASE WHEN m.Stock <= 0 THEN 1 ELSE 0 END AS BIT) AS Agotado,
           COUNT(*) OVER () AS TotalRegistros
    FROM dbo.Material m
    JOIN dbo.Especialidad e ON e.IdEspecialidad = m.IdEspecialidad
    WHERE m.Estado = 1 AND e.Estado = 1
      AND (@IdEspecialidad IS NULL OR m.IdEspecialidad = @IdEspecialidad)
      AND (@PrecioMin IS NULL OR m.PrecioUnitario >= @PrecioMin)
      AND (@PrecioMax IS NULL OR m.PrecioUnitario <= @PrecioMax)
      AND (@Buscar IS NULL OR m.Nombre LIKE '%' + @Buscar + '%' OR m.Codigo LIKE '%' + @Buscar + '%')
    ORDER BY CASE WHEN @Orden = 'PRECIO_ASC' THEN m.PrecioUnitario END ASC,
             CASE WHEN @Orden = 'PRECIO_DESC' THEN m.PrecioUnitario END DESC,
             m.Nombre
    OFFSET (CASE WHEN @Pagina <= 0 THEN 0 ELSE (@Pagina - 1) * @Tam END) ROWS
    FETCH NEXT (CASE WHEN @Pagina <= 0 THEN 2147483647 ELSE @Tam END) ROWS ONLY;
END
GO
CREATE PROCEDURE dbo.usp_Material_AjustarStock
    @IdMaterial INT, @Cantidad INT, @Motivo NVARCHAR(200), @IdAdmin INT,
    @StockActual INT OUTPUT, @StockBajo BIT OUTPUT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Stock INT, @Minimo INT;
    SET @StockActual = 0; SET @StockBajo = 0; SET @Ok = 0;
    BEGIN TRY
        BEGIN TRAN;
        IF NULLIF(LTRIM(RTRIM(@Motivo)), '') IS NULL THROW 50093, 'Debe indicar el motivo del ajuste.', 1;
        IF @Cantidad = 0 THROW 50093, 'La cantidad del ajuste no puede ser cero.', 1;
        SELECT @Stock = Stock, @Minimo = StockMinimo FROM dbo.Material WITH (UPDLOCK) WHERE IdMaterial = @IdMaterial;
        IF @Stock IS NULL THROW 50093, 'El material no existe.', 1;
        IF @Stock + @Cantidad < 0 THROW 50093, 'El ajuste dejaría el stock en negativo.', 1;
        UPDATE dbo.Material SET Stock = Stock + @Cantidad WHERE IdMaterial = @IdMaterial;
        COMMIT;
        SET @StockActual = @Stock + @Cantidad;
        SET @StockBajo = CASE WHEN @StockActual <= @Minimo THEN 1 ELSE 0 END;
        SET @Ok = 1;
        SET @Mensaje = CASE WHEN @StockBajo = 1 THEN N'Stock actualizado. Atención: quedó por debajo del mínimo.' ELSE N'Stock actualizado.' END;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SET @StockActual = 0; SET @StockBajo = 0; SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo ajustar el stock.' END;
    END CATCH
END
GO
-- ============================================================================
-- Ubicación (ubigeo) y distritos de cobertura
-- ============================================================================
CREATE PROCEDURE dbo.usp_Departamento_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdDepartamento, Nombre FROM dbo.Departamento ORDER BY Nombre;
END
GO
CREATE PROCEDURE dbo.usp_Provincia_Listar @IdDepartamento CHAR(2) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdProvincia, IdDepartamento, Nombre
    FROM dbo.Provincia
    WHERE @IdDepartamento IS NULL OR IdDepartamento = @IdDepartamento
    ORDER BY Nombre;
END
GO
CREATE PROCEDURE dbo.usp_Distrito_Combo @IdProvincia CHAR(4) = NULL, @SoloCobertura BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdDistrito, Nombre, CargoDesplazamiento, Latitud, Longitud, EsCobertura
    FROM dbo.Distrito
    WHERE Estado = 1
      AND (@IdProvincia IS NULL OR IdProvincia = @IdProvincia)
      AND (@SoloCobertura = 0 OR EsCobertura = 1)
    ORDER BY Nombre;
END
GO
CREATE PROCEDURE dbo.usp_Distrito_Listar
    @Buscar NVARCHAR(100) = NULL, @IdProvincia CHAR(4) = NULL, @EsCobertura BIT = NULL, @Estado BIT = NULL,
    @Pagina INT = 1, @Tam INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.IdDistrito, d.IdProvincia, p.Nombre AS Provincia, p.IdDepartamento, dp.Nombre AS Departamento, d.Nombre,
           d.Latitud, d.Longitud, d.CargoDesplazamiento, d.EsCobertura, d.Estado, COUNT(*) OVER () AS TotalRegistros
    FROM dbo.Distrito d
    JOIN dbo.Provincia p ON p.IdProvincia = d.IdProvincia
    JOIN dbo.Departamento dp ON dp.IdDepartamento = p.IdDepartamento
    WHERE (@IdProvincia IS NULL OR d.IdProvincia = @IdProvincia)
      AND (@EsCobertura IS NULL OR d.EsCobertura = @EsCobertura)
      AND (@Estado IS NULL OR d.Estado = @Estado)
      AND (@Buscar IS NULL OR d.Nombre LIKE '%' + @Buscar + '%' OR d.IdDistrito LIKE '%' + @Buscar + '%')
    ORDER BY dp.Nombre, p.Nombre, d.Nombre
    OFFSET (CASE WHEN @Pagina <= 0 THEN 0 ELSE (@Pagina - 1) * @Tam END) ROWS
    FETCH NEXT (CASE WHEN @Pagina <= 0 THEN 2147483647 ELSE @Tam END) ROWS ONLY;
END
GO
CREATE PROCEDURE dbo.usp_Distrito_Obtener @IdDistrito CHAR(6)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.IdDistrito, d.IdProvincia, p.IdDepartamento, d.Nombre, d.Latitud, d.Longitud, d.CargoDesplazamiento,
           d.EsCobertura, d.Estado
    FROM dbo.Distrito d
    JOIN dbo.Provincia p ON p.IdProvincia = d.IdProvincia
    WHERE d.IdDistrito = @IdDistrito;
END
GO
CREATE PROCEDURE dbo.usp_Distrito_Insertar
    @IdDistrito CHAR(6), @IdProvincia CHAR(4), @Nombre NVARCHAR(60), @Latitud DECIMAL(9,6), @Longitud DECIMAL(9,6),
    @CargoDesplazamiento DECIMAL(8,2), @EsCobertura BIT = 0, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @Ok = 0;
    BEGIN TRY
        IF @IdDistrito NOT LIKE '[0-9][0-9][0-9][0-9][0-9][0-9]' THROW 50095, 'El código de ubigeo debe tener 6 dígitos.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.Provincia WHERE IdProvincia = @IdProvincia) THROW 50095, 'La provincia no existe.', 1;
        IF LEFT(@IdDistrito, 4) <> @IdProvincia THROW 50095, 'El código de ubigeo no corresponde a la provincia.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Distrito WHERE IdDistrito = @IdDistrito) THROW 50095, 'Ya existe un distrito con ese código.', 1;
        IF @Latitud NOT BETWEEN -90 AND 90 OR @Longitud NOT BETWEEN -180 AND 180 THROW 50095, 'Las coordenadas no son válidas.', 1;
        IF @CargoDesplazamiento < 0 THROW 50095, 'El cargo de desplazamiento no puede ser negativo.', 1;
        INSERT dbo.Distrito (IdDistrito, IdProvincia, Nombre, Latitud, Longitud, CargoDesplazamiento, EsCobertura)
        VALUES (@IdDistrito, @IdProvincia, @Nombre, @Latitud, @Longitud, @CargoDesplazamiento, @EsCobertura);
        SET @Ok = 1; SET @Mensaje = N'Distrito registrado correctamente.';
    END TRY
    BEGIN CATCH
        SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo registrar el distrito.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Distrito_Actualizar
    @IdDistrito CHAR(6), @Nombre NVARCHAR(60), @Latitud DECIMAL(9,6), @Longitud DECIMAL(9,6),
    @CargoDesplazamiento DECIMAL(8,2), @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @Ok = 0;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Distrito WHERE IdDistrito = @IdDistrito) THROW 50095, 'El distrito no existe.', 1;
        IF @Latitud NOT BETWEEN -90 AND 90 OR @Longitud NOT BETWEEN -180 AND 180 THROW 50095, 'Las coordenadas no son válidas.', 1;
        IF @CargoDesplazamiento < 0 THROW 50095, 'El cargo de desplazamiento no puede ser negativo.', 1;
        UPDATE dbo.Distrito
        SET Nombre = @Nombre, Latitud = @Latitud, Longitud = @Longitud, CargoDesplazamiento = @CargoDesplazamiento
        WHERE IdDistrito = @IdDistrito;
        SET @Ok = 1; SET @Mensaje = N'Distrito actualizado correctamente.';
    END TRY
    BEGIN CATCH
        SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo actualizar el distrito.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Distrito_CambiarCobertura
    @IdDistrito CHAR(6), @EsCobertura BIT = NULL, @Estado BIT = NULL, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @Ok = 0;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Distrito WHERE IdDistrito = @IdDistrito) THROW 50095, 'El distrito no existe.', 1;
        IF (@EsCobertura = 0 OR @Estado = 0)
           AND EXISTS (SELECT 1 FROM dbo.Reserva WHERE IdDistrito = @IdDistrito AND IdEstado IN (1, 2))
            THROW 50096, 'No se puede desactivar: el distrito tiene reservas pendientes o confirmadas.', 1;
        UPDATE dbo.Distrito
        SET Estado = ISNULL(@Estado, Estado),
            EsCobertura = CASE WHEN @Estado = 0 THEN 0 ELSE ISNULL(@EsCobertura, EsCobertura) END
        WHERE IdDistrito = @IdDistrito;
        SET @Ok = 1; SET @Mensaje = N'Distrito actualizado.';
    END TRY
    BEGIN CATCH
        SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo actualizar el distrito.' END;
    END CATCH
END
GO
-- ============================================================================
-- Agenda del técnico
-- ============================================================================
CREATE PROCEDURE dbo.usp_Disponibilidad_Listar @IdTecnico INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdDisponibilidad, IdTecnico, DiaSemana, HoraInicio, HoraFin
    FROM dbo.Disponibilidad
    WHERE IdTecnico = @IdTecnico AND Estado = 1
    ORDER BY DiaSemana, HoraInicio;
END
GO
CREATE PROCEDURE dbo.usp_Disponibilidad_Guardar
    @IdTecnico INT, @IdDisponibilidad INT = 0, @DiaSemana TINYINT, @HoraInicio TIME(0), @HoraFin TIME(0),
    @IdGuardado INT OUTPUT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Gran INT = CAST((SELECT Valor FROM dbo.Parametro WHERE Clave = 'GRANULARIDAD_MIN') AS INT);
    SET @IdGuardado = 0; SET @Ok = 0;
    BEGIN TRY
        BEGIN TRAN;
        IF NOT EXISTS (SELECT 1 FROM dbo.Tecnico WITH (UPDLOCK) WHERE IdTecnico = @IdTecnico) THROW 50097, 'El técnico no existe.', 1;
        IF @DiaSemana NOT BETWEEN 1 AND 7 THROW 50097, 'El día de la semana no es válido.', 1;
        IF @HoraFin <= @HoraInicio THROW 50097, 'La hora de fin debe ser posterior a la hora de inicio.', 1;
        IF DATEPART(MINUTE, @HoraInicio) % @Gran <> 0 OR DATEPART(MINUTE, @HoraFin) % @Gran <> 0
            THROW 50097, 'Las horas deben ser múltiplos de la granularidad de la agenda (30 minutos).', 1;
        IF @IdDisponibilidad > 0 AND NOT EXISTS (SELECT 1 FROM dbo.Disponibilidad
                                                 WHERE IdDisponibilidad = @IdDisponibilidad AND IdTecnico = @IdTecnico AND Estado = 1)
            THROW 50097, 'La franja no existe.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Disponibilidad
                   WHERE IdTecnico = @IdTecnico AND DiaSemana = @DiaSemana AND Estado = 1 AND IdDisponibilidad <> @IdDisponibilidad
                     AND HoraInicio < @HoraFin AND HoraFin > @HoraInicio)
            THROW 50097, 'La franja se superpone con otra del mismo día.', 1;
        IF @IdDisponibilidad > 0
        BEGIN
            UPDATE dbo.Disponibilidad SET DiaSemana = @DiaSemana, HoraInicio = @HoraInicio, HoraFin = @HoraFin
            WHERE IdDisponibilidad = @IdDisponibilidad AND IdTecnico = @IdTecnico;
            SET @IdGuardado = @IdDisponibilidad;
        END
        ELSE
        BEGIN
            INSERT dbo.Disponibilidad (IdTecnico, DiaSemana, HoraInicio, HoraFin) VALUES (@IdTecnico, @DiaSemana, @HoraInicio, @HoraFin);
            SET @IdGuardado = SCOPE_IDENTITY();
        END
        COMMIT;
        SET @Ok = 1; SET @Mensaje = N'Franja guardada correctamente.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SET @IdGuardado = 0; SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo guardar la franja.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Disponibilidad_Eliminar
    @IdTecnico INT, @IdDisponibilidad INT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Ok = 0;
    UPDATE dbo.Disponibilidad SET Estado = 0 WHERE IdDisponibilidad = @IdDisponibilidad AND IdTecnico = @IdTecnico AND Estado = 1;
    IF @@ROWCOUNT = 0
        SET @Mensaje = N'La franja no existe.';
    ELSE
    BEGIN
        SET @Ok = 1; SET @Mensaje = N'Franja eliminada.';
    END
END
GO
CREATE PROCEDURE dbo.usp_Bloqueo_Listar @IdTecnico INT, @Desde DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdBloqueo, IdTecnico, Fecha, HoraInicio, HoraFin, Motivo
    FROM dbo.BloqueoAgenda
    WHERE IdTecnico = @IdTecnico AND Fecha >= ISNULL(@Desde, CAST(SYSDATETIME() AS DATE))
    ORDER BY Fecha, HoraInicio;
END
GO
CREATE PROCEDURE dbo.usp_Bloqueo_Guardar
    @IdTecnico INT, @Fecha DATE, @HoraInicio TIME(0), @HoraFin TIME(0), @Motivo NVARCHAR(150) = NULL,
    @IdBloqueo INT OUTPUT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @IdBloqueo = 0; SET @Ok = 0;
    BEGIN TRY
        BEGIN TRAN;
        IF NOT EXISTS (SELECT 1 FROM dbo.Tecnico WITH (UPDLOCK) WHERE IdTecnico = @IdTecnico) THROW 50097, 'El técnico no existe.', 1;
        IF @Fecha < CAST(SYSDATETIME() AS DATE) THROW 50097, 'No se pueden registrar bloqueos en fechas pasadas.', 1;
        IF @HoraFin <= @HoraInicio THROW 50097, 'La hora de fin debe ser posterior a la hora de inicio.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Reserva
                   WHERE IdTecnico = @IdTecnico AND Fecha = @Fecha AND IdEstado IN (2, 3)
                     AND HoraInicio < @HoraFin AND HoraFin > @HoraInicio)
            THROW 50098, 'Existe una reserva confirmada o en proceso en ese horario. Cancélala antes de bloquear.', 1;
        INSERT dbo.BloqueoAgenda (IdTecnico, Fecha, HoraInicio, HoraFin, Motivo) VALUES (@IdTecnico, @Fecha, @HoraInicio, @HoraFin, @Motivo);
        SET @IdBloqueo = SCOPE_IDENTITY();
        COMMIT;
        SET @Ok = 1; SET @Mensaje = N'Bloqueo registrado correctamente.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SET @IdBloqueo = 0; SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo registrar el bloqueo.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Bloqueo_Eliminar
    @IdTecnico INT, @IdBloqueo INT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Ok = 0;
    DELETE dbo.BloqueoAgenda WHERE IdBloqueo = @IdBloqueo AND IdTecnico = @IdTecnico;
    IF @@ROWCOUNT = 0
        SET @Mensaje = N'El bloqueo no existe.';
    ELSE
    BEGIN
        SET @Ok = 1; SET @Mensaje = N'Bloqueo eliminado.';
    END
END
GO
CREATE PROCEDURE dbo.usp_Agenda_Listar @IdTecnico INT, @Desde DATE, @Hasta DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 'RESERVA' AS Tipo, r.IdReserva AS Id, CAST(r.NumeroReserva AS NVARCHAR(150)) AS Titulo, r.Fecha, r.HoraInicio, r.HoraFin,
           e.Nombre AS Estado, CONCAT(uc.Nombres, ' ', uc.Apellidos) AS Cliente, uc.Telefono AS TelefonoCliente,
           r.DireccionServicio AS Direccion, d.Nombre AS Distrito, r.Latitud, r.Longitud, r.TotalEstimado
    FROM dbo.Reserva r
    JOIN dbo.EstadoReserva e ON e.IdEstado = r.IdEstado
    JOIN dbo.Cliente c ON c.IdCliente = r.IdCliente
    JOIN dbo.Usuario uc ON uc.IdUsuario = c.IdUsuario
    JOIN dbo.Distrito d ON d.IdDistrito = r.IdDistrito
    WHERE r.IdTecnico = @IdTecnico AND r.Fecha BETWEEN @Desde AND @Hasta AND r.IdEstado IN (2, 3)
    UNION ALL
    SELECT 'BLOQUEO', b.IdBloqueo, ISNULL(b.Motivo, N'Bloqueo'), b.Fecha, b.HoraInicio, b.HoraFin,
           'BLOQUEO', NULL, NULL, NULL, NULL, NULL, NULL, NULL
    FROM dbo.BloqueoAgenda b
    WHERE b.IdTecnico = @IdTecnico AND b.Fecha BETWEEN @Desde AND @Hasta
    ORDER BY Fecha, HoraInicio;
END
GO
-- ============================================================================
-- Cotización y parámetros del negocio
-- ============================================================================
CREATE PROCEDURE dbo.usp_Cotizacion_Calcular
    @IdDistrito CHAR(6) = NULL, @Servicios dbo.TipoItemServicio READONLY, @Materiales dbo.TipoItemMaterial READONLY
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Igv DECIMAL(5,2) = CAST((SELECT Valor FROM dbo.Parametro WHERE Clave = 'IGV_PORC') AS DECIMAL(5,2)),
            @PorcAnt DECIMAL(5,2) = CAST((SELECT Valor FROM dbo.Parametro WHERE Clave = 'ANTICIPO_PORC') AS DECIMAL(5,2)),
            @Gran INT = CAST((SELECT Valor FROM dbo.Parametro WHERE Clave = 'GRANULARIDAD_MIN') AS INT);
    DECLARE @Subtotal DECIMAL(10,2), @Cargo DECIMAL(8,2) = 0, @IgvMonto DECIMAL(10,2), @Total DECIMAL(10,2),
            @Anticipo DECIMAL(10,2), @Dur INT, @Ok BIT = 1, @Mensaje NVARCHAR(300) = N'';
    SELECT @Subtotal = ISNULL(SUM(s.Cantidad * sv.PrecioBase), 0), @Dur = ISNULL(SUM(s.Cantidad * sv.DuracionMinutos), 0)
    FROM @Servicios s JOIN dbo.Servicio sv ON sv.IdServicio = s.IdServicio AND sv.Estado = 1;
    SELECT @Subtotal = @Subtotal + ISNULL(SUM(m.Cantidad * mt.PrecioUnitario), 0)
    FROM @Materiales m JOIN dbo.Material mt ON mt.IdMaterial = m.IdMaterial AND mt.Estado = 1;
    IF @IdDistrito IS NOT NULL
    BEGIN
        SELECT @Cargo = CargoDesplazamiento FROM dbo.Distrito WHERE IdDistrito = @IdDistrito AND EsCobertura = 1 AND Estado = 1;
        IF @@ROWCOUNT = 0
        BEGIN
            SET @Ok = 0; SET @Cargo = 0; SET @Mensaje = N'El distrito seleccionado no tiene cobertura.';
        END
    END
    SET @Dur = CEILING(@Dur * 1.0 / @Gran) * @Gran;
    SET @IgvMonto = ROUND((@Subtotal + @Cargo) * @Igv / 100, 2);
    SET @Total = @Subtotal + @Cargo + @IgvMonto;
    SET @Anticipo = ROUND(@Total * @PorcAnt / 100, 2);
    SELECT @Ok AS Ok, @Mensaje AS Mensaje, @Subtotal AS Subtotal, @Cargo AS CargoDesplazamiento, @IgvMonto AS Igv,
           @Total AS Total, @Anticipo AS Anticipo, @Dur AS DuracionMinutos, @Igv AS IgvPorcentaje, @PorcAnt AS AnticipoPorcentaje;
    SELECT sv.IdServicio, sv.IdEspecialidad, e.Nombre AS Especialidad, sv.Nombre, s.Cantidad, sv.PrecioBase AS PrecioUnitario,
           sv.DuracionMinutos, s.Cantidad * sv.PrecioBase AS Subtotal, CAST(sv.Estado AS BIT) AS Activo
    FROM @Servicios s
    JOIN dbo.Servicio sv ON sv.IdServicio = s.IdServicio
    JOIN dbo.Especialidad e ON e.IdEspecialidad = sv.IdEspecialidad
    ORDER BY sv.Nombre;
    SELECT mt.IdMaterial, mt.Codigo, mt.Nombre, mt.UnidadMedida, m.Cantidad, mt.PrecioUnitario,
           m.Cantidad * mt.PrecioUnitario AS Subtotal, mt.Stock, CAST(mt.Estado AS BIT) AS Activo
    FROM @Materiales m
    JOIN dbo.Material mt ON mt.IdMaterial = m.IdMaterial
    ORDER BY mt.Nombre;
END
GO
CREATE PROCEDURE dbo.usp_Parametro_Obtener @Clave VARCHAR(40)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Valor FROM dbo.Parametro WHERE Clave = @Clave;
END
GO
CREATE PROCEDURE dbo.usp_Parametro_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Clave, Valor, Descripcion FROM dbo.Parametro ORDER BY Clave;
END
GO
CREATE PROCEDURE dbo.usp_Parametro_Actualizar
    @Clave VARCHAR(40), @Valor VARCHAR(100), @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Ok = 0;
    IF NOT EXISTS (SELECT 1 FROM dbo.Parametro WHERE Clave = @Clave)
        SET @Mensaje = N'El parámetro no existe.';
    ELSE IF ISNULL(TRY_CAST(@Valor AS DECIMAL(10,2)), 0) <= 0
        SET @Mensaje = N'El valor debe ser un número mayor a cero.';
    ELSE
    BEGIN
        UPDATE dbo.Parametro SET Valor = @Valor WHERE Clave = @Clave;
        SET @Ok = 1; SET @Mensaje = N'Parámetro actualizado.';
    END
END
GO
-- ============================================================================
-- Reservas: atención del técnico
-- ============================================================================
CREATE PROCEDURE dbo.usp_Reserva_Responder
    @IdReserva INT, @IdTecnico INT, @Acepta BIT, @Motivo NVARCHAR(200) = NULL,
    @NuevoEstado VARCHAR(15) OUTPUT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Estado TINYINT, @Registro DATETIME2(0), @Horas INT, @IdUsuCli INT, @IdUsuTec INT, @Num VARCHAR(20),
            @Fecha DATE, @Ini TIME(0), @Fin TIME(0), @Msg NVARCHAR(300);
    SET @NuevoEstado = NULL; SET @Ok = 0;
    BEGIN TRY
        BEGIN TRAN;
        SELECT @Estado = r.IdEstado, @Registro = r.FechaRegistro, @Num = r.NumeroReserva, @IdUsuCli = c.IdUsuario,
               @IdUsuTec = t.IdUsuario, @Fecha = r.Fecha, @Ini = r.HoraInicio, @Fin = r.HoraFin
        FROM dbo.Reserva r WITH (UPDLOCK)
        JOIN dbo.Cliente c ON c.IdCliente = r.IdCliente
        JOIN dbo.Tecnico t ON t.IdTecnico = r.IdTecnico
        WHERE r.IdReserva = @IdReserva AND r.IdTecnico = @IdTecnico;
        IF @Estado IS NULL THROW 50024, 'La solicitud no existe o no pertenece al técnico.', 1;
        IF @Estado <> 1 THROW 50024, 'La solicitud ya no está pendiente de respuesta.', 1;
        SET @Horas = CAST((SELECT Valor FROM dbo.Parametro WHERE Clave = 'HORAS_VENCIMIENTO') AS INT);
        IF @Registro < DATEADD(HOUR, -@Horas, SYSDATETIME()) THROW 50024, 'La solicitud venció y ya no puede responderse.', 1;
        IF @Acepta = 1
        BEGIN
            IF EXISTS (SELECT 1 FROM dbo.BloqueoAgenda WHERE IdTecnico = @IdTecnico AND Fecha = @Fecha AND HoraInicio < @Fin AND HoraFin > @Ini)
                THROW 50024, 'Tienes un bloqueo en ese horario. Elimínalo antes de aceptar la solicitud.', 1;
            UPDATE dbo.Reserva SET IdEstado = 2, FechaRespuesta = SYSDATETIME() WHERE IdReserva = @IdReserva;
            INSERT dbo.HistorialEstadoReserva (IdReserva, IdEstadoAnterior, IdEstadoNuevo, IdUsuario, Comentario)
            VALUES (@IdReserva, 1, 2, @IdUsuTec, N'Solicitud aceptada por el técnico');
            INSERT dbo.Notificacion (IdUsuario, Tipo, Titulo, Mensaje, Url)
            VALUES (@IdUsuCli, 'RESERVA', N'Reserva confirmada', CONCAT(N'El técnico aceptó la reserva ', @Num, N'.'), CONCAT('/Reserva/Detalle/', @IdReserva));
            SET @NuevoEstado = 'CONFIRMADA';
            SET @Msg = N'Solicitud aceptada.';
        END
        ELSE
        BEGIN
            IF NULLIF(LTRIM(RTRIM(@Motivo)), '') IS NULL THROW 50024, 'Debe indicar el motivo del rechazo.', 1;
            EXEC dbo.usp_Reserva_Cerrar @IdReserva = @IdReserva, @NuevoEstado = 'RECHAZADA', @IdUsuario = @IdUsuTec,
                 @Motivo = @Motivo, @EsCliente = 0, @Mensaje = @Msg OUTPUT;
            SET @NuevoEstado = 'RECHAZADA';
        END
        COMMIT;
        SET @Ok = 1; SET @Mensaje = @Msg;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SET @Ok = 0; SET @NuevoEstado = NULL;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo registrar la respuesta.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Reserva_Iniciar
    @IdReserva INT, @IdTecnico INT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Estado TINYINT, @Programada DATETIME2(0), @IdUsuCli INT, @IdUsuTec INT, @Num VARCHAR(20);
    SET @Ok = 0;
    BEGIN TRY
        BEGIN TRAN;
        SELECT @Estado = r.IdEstado, @Num = r.NumeroReserva, @IdUsuCli = c.IdUsuario, @IdUsuTec = t.IdUsuario,
               @Programada = DATEADD(SECOND, DATEDIFF(SECOND, CAST('00:00:00' AS TIME), r.HoraInicio), CAST(r.Fecha AS DATETIME2(0)))
        FROM dbo.Reserva r WITH (UPDLOCK)
        JOIN dbo.Cliente c ON c.IdCliente = r.IdCliente
        JOIN dbo.Tecnico t ON t.IdTecnico = r.IdTecnico
        WHERE r.IdReserva = @IdReserva AND r.IdTecnico = @IdTecnico;
        IF @Estado IS NULL THROW 50034, 'La reserva no existe o no pertenece al técnico.', 1;
        IF @Estado <> 2 THROW 50034, 'Solo se puede iniciar una reserva CONFIRMADA.', 1;
        IF SYSDATETIME() < DATEADD(MINUTE, -30, @Programada)
            THROW 50034, 'Solo puedes iniciar el servicio desde 30 minutos antes de la hora programada.', 1;
        UPDATE dbo.Reserva SET IdEstado = 3, FechaInicioServicio = SYSDATETIME() WHERE IdReserva = @IdReserva;
        INSERT dbo.HistorialEstadoReserva (IdReserva, IdEstadoAnterior, IdEstadoNuevo, IdUsuario, Comentario)
        VALUES (@IdReserva, 2, 3, @IdUsuTec, N'Servicio iniciado');
        INSERT dbo.Notificacion (IdUsuario, Tipo, Titulo, Mensaje, Url)
        VALUES (@IdUsuCli, 'RESERVA', N'Servicio iniciado', CONCAT(N'El técnico inició el servicio de la reserva ', @Num, N'.'), CONCAT('/Reserva/Detalle/', @IdReserva));
        COMMIT;
        SET @Ok = 1; SET @Mensaje = N'Servicio iniciado.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo iniciar el servicio.' END;
    END CATCH
END
GO
-- ============================================================================
-- Reservas: consultas
-- ============================================================================
CREATE PROCEDURE dbo.usp_Reserva_ListarPorCliente
    @IdCliente INT, @Estados VARCHAR(30) = NULL, @Desde DATE = NULL, @Hasta DATE = NULL, @IdEspecialidad INT = NULL,
    @Pagina INT = 1, @Tam INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT r.IdReserva, r.NumeroReserva, r.Fecha, r.HoraInicio, r.HoraFin, r.IdEstado, e.Nombre AS Estado, r.IdTecnico,
           CONCAT(ut.Nombres, ' ', ut.Apellidos) AS Tecnico, r.TotalEstimado, r.CostoFinal, r.MontoAnticipo,
           CAST(CASE WHEN EXISTS (SELECT 1 FROM dbo.Calificacion k WHERE k.IdReserva = r.IdReserva) THEN 1 ELSE 0 END AS BIT) AS Calificada,
           COUNT(*) OVER () AS TotalRegistros
    FROM dbo.Reserva r
    JOIN dbo.EstadoReserva e ON e.IdEstado = r.IdEstado
    JOIN dbo.Tecnico t ON t.IdTecnico = r.IdTecnico
    JOIN dbo.Usuario ut ON ut.IdUsuario = t.IdUsuario
    WHERE r.IdCliente = @IdCliente
      AND (@Estados IS NULL OR r.IdEstado IN (SELECT TRY_CAST(LTRIM(RTRIM(value)) AS TINYINT) FROM STRING_SPLIT(@Estados, ',')))
      AND (@Desde IS NULL OR r.Fecha >= @Desde) AND (@Hasta IS NULL OR r.Fecha <= @Hasta)
      AND (@IdEspecialidad IS NULL OR EXISTS (SELECT 1 FROM dbo.ReservaServicio rs JOIN dbo.Servicio s ON s.IdServicio = rs.IdServicio
                                              WHERE rs.IdReserva = r.IdReserva AND s.IdEspecialidad = @IdEspecialidad))
    ORDER BY r.Fecha DESC, r.HoraInicio DESC
    OFFSET (CASE WHEN @Pagina <= 0 THEN 0 ELSE (@Pagina - 1) * @Tam END) ROWS
    FETCH NEXT (CASE WHEN @Pagina <= 0 THEN 2147483647 ELSE @Tam END) ROWS ONLY;
END
GO
CREATE PROCEDURE dbo.usp_Reserva_ListarPorTecnico
    @IdTecnico INT, @Estados VARCHAR(30) = NULL, @Desde DATE = NULL, @Hasta DATE = NULL, @IdEspecialidad INT = NULL,
    @Ascendente BIT = 0, @Pagina INT = 1, @Tam INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Horas INT = CAST((SELECT Valor FROM dbo.Parametro WHERE Clave = 'HORAS_VENCIMIENTO') AS INT);
    SELECT r.IdReserva, r.NumeroReserva, r.Fecha, r.HoraInicio, r.HoraFin, r.IdEstado, e.Nombre AS Estado,
           CONCAT(uc.Nombres, ' ', uc.Apellidos) AS Cliente, uc.Telefono AS TelefonoCliente,
           r.DireccionServicio AS Direccion, d.Nombre AS Distrito, r.TotalEstimado, r.CostoFinal, r.MontoAnticipo,
           r.FechaRegistro, DATEADD(HOUR, @Horas, r.FechaRegistro) AS FechaLimite,
           (SELECT k.Puntuacion FROM dbo.Calificacion k WHERE k.IdReserva = r.IdReserva) AS Puntuacion,
           COUNT(*) OVER () AS TotalRegistros,
           SUM(CASE WHEN r.IdEstado = 5 THEN r.CostoFinal END) OVER () AS TotalCobrado
    FROM dbo.Reserva r
    JOIN dbo.EstadoReserva e ON e.IdEstado = r.IdEstado
    JOIN dbo.Cliente c ON c.IdCliente = r.IdCliente
    JOIN dbo.Usuario uc ON uc.IdUsuario = c.IdUsuario
    JOIN dbo.Distrito d ON d.IdDistrito = r.IdDistrito
    WHERE r.IdTecnico = @IdTecnico
      AND (@Estados IS NULL OR r.IdEstado IN (SELECT TRY_CAST(LTRIM(RTRIM(value)) AS TINYINT) FROM STRING_SPLIT(@Estados, ',')))
      AND (@Desde IS NULL OR r.Fecha >= @Desde) AND (@Hasta IS NULL OR r.Fecha <= @Hasta)
      AND (@IdEspecialidad IS NULL OR EXISTS (SELECT 1 FROM dbo.ReservaServicio rs JOIN dbo.Servicio s ON s.IdServicio = rs.IdServicio
                                              WHERE rs.IdReserva = r.IdReserva AND s.IdEspecialidad = @IdEspecialidad))
    ORDER BY CASE WHEN @Ascendente = 1 THEN r.Fecha END ASC, CASE WHEN @Ascendente = 1 THEN r.HoraInicio END ASC,
             r.Fecha DESC, r.HoraInicio DESC
    OFFSET (CASE WHEN @Pagina <= 0 THEN 0 ELSE (@Pagina - 1) * @Tam END) ROWS
    FETCH NEXT (CASE WHEN @Pagina <= 0 THEN 2147483647 ELSE @Tam END) ROWS ONLY;
END
GO
CREATE PROCEDURE dbo.usp_Reserva_Listar
    @Buscar NVARCHAR(100) = NULL, @Estados VARCHAR(30) = NULL, @Desde DATE = NULL, @Hasta DATE = NULL,
    @IdTecnico INT = NULL, @IdCliente INT = NULL, @IdEspecialidad INT = NULL, @IdDistrito CHAR(6) = NULL,
    @Pagina INT = 1, @Tam INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT r.IdReserva, r.NumeroReserva, r.Fecha, r.HoraInicio, r.HoraFin, r.IdEstado, e.Nombre AS Estado,
           CONCAT(uc.Nombres, ' ', uc.Apellidos) AS Cliente, CONCAT(ut.Nombres, ' ', ut.Apellidos) AS Tecnico,
           d.Nombre AS Distrito, r.TotalEstimado, r.CostoFinal, r.MontoAnticipo, r.FechaRegistro,
           COUNT(*) OVER () AS TotalRegistros, SUM(ISNULL(r.CostoFinal, r.TotalEstimado)) OVER () AS MontoTotal
    FROM dbo.Reserva r
    JOIN dbo.EstadoReserva e ON e.IdEstado = r.IdEstado
    JOIN dbo.Cliente c ON c.IdCliente = r.IdCliente
    JOIN dbo.Usuario uc ON uc.IdUsuario = c.IdUsuario
    JOIN dbo.Tecnico t ON t.IdTecnico = r.IdTecnico
    JOIN dbo.Usuario ut ON ut.IdUsuario = t.IdUsuario
    JOIN dbo.Distrito d ON d.IdDistrito = r.IdDistrito
    WHERE (@Estados IS NULL OR r.IdEstado IN (SELECT TRY_CAST(LTRIM(RTRIM(value)) AS TINYINT) FROM STRING_SPLIT(@Estados, ',')))
      AND (@Desde IS NULL OR r.Fecha >= @Desde) AND (@Hasta IS NULL OR r.Fecha <= @Hasta)
      AND (@IdTecnico IS NULL OR r.IdTecnico = @IdTecnico) AND (@IdCliente IS NULL OR r.IdCliente = @IdCliente)
      AND (@IdDistrito IS NULL OR r.IdDistrito = @IdDistrito)
      AND (@IdEspecialidad IS NULL OR EXISTS (SELECT 1 FROM dbo.ReservaServicio rs JOIN dbo.Servicio s ON s.IdServicio = rs.IdServicio
                                              WHERE rs.IdReserva = r.IdReserva AND s.IdEspecialidad = @IdEspecialidad))
      AND (@Buscar IS NULL OR r.NumeroReserva LIKE '%' + @Buscar + '%' OR uc.Nombres LIKE '%' + @Buscar + '%'
           OR uc.Apellidos LIKE '%' + @Buscar + '%' OR ut.Nombres LIKE '%' + @Buscar + '%' OR ut.Apellidos LIKE '%' + @Buscar + '%')
    ORDER BY r.Fecha DESC, r.HoraInicio DESC
    OFFSET (CASE WHEN @Pagina <= 0 THEN 0 ELSE (@Pagina - 1) * @Tam END) ROWS
    FETCH NEXT (CASE WHEN @Pagina <= 0 THEN 2147483647 ELSE @Tam END) ROWS ONLY;
END
GO
CREATE PROCEDURE dbo.usp_Reserva_ObtenerDetalle @IdReserva INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Horas INT = CAST((SELECT Valor FROM dbo.Parametro WHERE Clave = 'HORAS_VENCIMIENTO') AS INT);
    SELECT r.IdReserva, r.NumeroReserva, r.Fecha, r.HoraInicio, r.HoraFin, r.DuracionMinutos, r.DireccionServicio, r.IdDistrito,
           d.Nombre AS Distrito, r.Referencia, r.Latitud, r.Longitud, r.Subtotal, r.CargoDesplazamiento, r.IGV, r.TotalEstimado,
           r.MontoAnticipo, r.CostoFinal, r.DetalleCostoFinal, r.IdEstado, e.Nombre AS Estado, r.Observaciones, r.MotivoCierre,
           r.FechaRegistro, DATEADD(HOUR, @Horas, r.FechaRegistro) AS FechaLimite, r.FechaRespuesta, r.FechaInicioServicio,
           r.FechaFinServicio, c.IdCliente, c.IdUsuario AS IdUsuarioCliente, CONCAT(uc.Nombres, ' ', uc.Apellidos) AS Cliente,
           uc.Telefono AS TelefonoCliente, uc.Correo AS CorreoCliente, t.IdTecnico, t.IdUsuario AS IdUsuarioTecnico,
           CONCAT(ut.Nombres, ' ', ut.Apellidos) AS Tecnico, ut.Telefono AS TelefonoTecnico, x.Neto AS AnticipoNeto,
           CASE WHEN r.IdEstado = 4 THEN CASE WHEN r.CostoFinal > x.Neto THEN r.CostoFinal - x.Neto ELSE 0 END END AS Saldo,
           CAST(CASE WHEN k.IdCalificacion IS NULL THEN 0 ELSE 1 END AS BIT) AS Calificada, k.Puntuacion, k.Comentario AS ComentarioCalificacion
    FROM dbo.Reserva r
    JOIN dbo.EstadoReserva e ON e.IdEstado = r.IdEstado
    JOIN dbo.Distrito d ON d.IdDistrito = r.IdDistrito
    JOIN dbo.Cliente c ON c.IdCliente = r.IdCliente
    JOIN dbo.Usuario uc ON uc.IdUsuario = c.IdUsuario
    JOIN dbo.Tecnico t ON t.IdTecnico = r.IdTecnico
    JOIN dbo.Usuario ut ON ut.IdUsuario = t.IdUsuario
    LEFT JOIN dbo.Calificacion k ON k.IdReserva = r.IdReserva
    CROSS APPLY (SELECT ISNULL(SUM(CASE WHEN p.TipoPago = 'ANTICIPO' THEN p.Monto WHEN p.TipoPago = 'REEMBOLSO' THEN -p.Monto END), 0) AS Neto
                 FROM dbo.Pago p WHERE p.IdReserva = r.IdReserva AND p.Estado = 'APROBADO') x
    WHERE r.IdReserva = @IdReserva;
    SELECT sv.Nombre, e.Nombre AS Especialidad, rs.Cantidad, rs.PrecioUnitario, rs.DuracionMinutos, rs.Subtotal
    FROM dbo.ReservaServicio rs
    JOIN dbo.Servicio sv ON sv.IdServicio = rs.IdServicio
    JOIN dbo.Especialidad e ON e.IdEspecialidad = sv.IdEspecialidad
    WHERE rs.IdReserva = @IdReserva
    ORDER BY sv.Nombre;
    SELECT mt.Codigo, mt.Nombre, mt.UnidadMedida, rm.Cantidad, rm.PrecioUnitario, rm.Subtotal
    FROM dbo.ReservaMaterial rm
    JOIN dbo.Material mt ON mt.IdMaterial = rm.IdMaterial
    WHERE rm.IdReserva = @IdReserva
    ORDER BY mt.Nombre;
    SELECT p.IdPago, p.TipoPago, p.Metodo, p.Monto, p.Estado, p.NumeroOperacion, p.UltimosDigitos, p.FechaPago
    FROM dbo.Pago p
    WHERE p.IdReserva = @IdReserva
    ORDER BY p.IdPago;
    SELECT h.Fecha, ea.Nombre AS EstadoAnterior, en.Nombre AS EstadoNuevo,
           ISNULL(CONCAT(u.Nombres, ' ', u.Apellidos), N'Sistema') AS Usuario, h.Comentario
    FROM dbo.HistorialEstadoReserva h
    LEFT JOIN dbo.EstadoReserva ea ON ea.IdEstado = h.IdEstadoAnterior
    JOIN dbo.EstadoReserva en ON en.IdEstado = h.IdEstadoNuevo
    LEFT JOIN dbo.Usuario u ON u.IdUsuario = h.IdUsuario
    WHERE h.IdReserva = @IdReserva
    ORDER BY h.IdHistorial;
END
GO
CREATE PROCEDURE dbo.usp_Reserva_ObtenerParaRepetir @IdReserva INT, @IdCliente INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT r.IdTecnico,
           CAST(CASE WHEN EXISTS (SELECT 1 FROM dbo.Tecnico t JOIN dbo.Usuario u ON u.IdUsuario = t.IdUsuario
                                  WHERE t.IdTecnico = r.IdTecnico AND t.EstadoVerificacion = 'VERIFICADO' AND u.Estado = 'ACTIVO')
                     THEN 1 ELSE 0 END AS BIT) AS TecnicoVisible
    FROM dbo.Reserva r
    WHERE r.IdReserva = @IdReserva AND r.IdCliente = @IdCliente;
    SELECT rs.IdServicio, sv.Nombre, rs.Cantidad,
           CAST(CASE WHEN sv.Estado = 1 AND e.Estado = 1 THEN 1 ELSE 0 END AS BIT) AS Vigente
    FROM dbo.ReservaServicio rs
    JOIN dbo.Reserva r ON r.IdReserva = rs.IdReserva
    JOIN dbo.Servicio sv ON sv.IdServicio = rs.IdServicio
    JOIN dbo.Especialidad e ON e.IdEspecialidad = sv.IdEspecialidad
    WHERE rs.IdReserva = @IdReserva AND r.IdCliente = @IdCliente;
    SELECT rm.IdMaterial, mt.Nombre, rm.Cantidad, mt.Stock,
           CAST(CASE WHEN mt.Estado = 1 AND mt.Stock > 0 THEN 1 ELSE 0 END AS BIT) AS Vigente
    FROM dbo.ReservaMaterial rm
    JOIN dbo.Reserva r ON r.IdReserva = rm.IdReserva
    JOIN dbo.Material mt ON mt.IdMaterial = rm.IdMaterial
    WHERE rm.IdReserva = @IdReserva AND r.IdCliente = @IdCliente;
END
GO
-- ============================================================================
-- Postventa: calificaciones y reclamos
-- ============================================================================
CREATE PROCEDURE dbo.usp_Calificacion_ListarPorTecnico @IdTecnico INT, @Pagina INT = 1, @Tam INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT k.IdCalificacion, k.Puntuacion, k.Comentario, k.Fecha, r.NumeroReserva,
           CONCAT(u.Nombres, ' ', LEFT(u.Apellidos, 1), '.') AS Cliente, COUNT(*) OVER () AS TotalRegistros
    FROM dbo.Calificacion k
    JOIN dbo.Reserva r ON r.IdReserva = k.IdReserva
    JOIN dbo.Cliente c ON c.IdCliente = k.IdCliente
    JOIN dbo.Usuario u ON u.IdUsuario = c.IdUsuario
    WHERE k.IdTecnico = @IdTecnico AND k.Visible = 1
    ORDER BY k.Fecha DESC, k.IdCalificacion DESC
    OFFSET (CASE WHEN @Pagina <= 0 THEN 0 ELSE (@Pagina - 1) * @Tam END) ROWS
    FETCH NEXT (CASE WHEN @Pagina <= 0 THEN 2147483647 ELSE @Tam END) ROWS ONLY;
END
GO
CREATE PROCEDURE dbo.usp_Reclamo_Registrar
    @IdReserva INT, @IdCliente INT, @Tipo VARCHAR(8), @Detalle NVARCHAR(1000), @PedidoConsumidor NVARCHAR(500),
    @AceptaDatos BIT, @IdReclamo INT OUTPUT, @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @IdTecnico INT, @Num VARCHAR(20);
    SET @IdReclamo = 0; SET @Ok = 0;
    BEGIN TRY
        BEGIN TRAN;
        IF @AceptaDatos <> 1 THROW 50099, 'Debe aceptar el tratamiento de datos personales.', 1;
        IF @Tipo NOT IN ('RECLAMO', 'QUEJA') THROW 50099, 'El tipo debe ser RECLAMO o QUEJA.', 1;
        IF NULLIF(LTRIM(RTRIM(@Detalle)), '') IS NULL OR NULLIF(LTRIM(RTRIM(@PedidoConsumidor)), '') IS NULL
            THROW 50099, 'Complete el detalle y su pedido.', 1;
        SELECT @IdTecnico = IdTecnico, @Num = NumeroReserva FROM dbo.Reserva WHERE IdReserva = @IdReserva AND IdCliente = @IdCliente;
        IF @IdTecnico IS NULL THROW 50099, 'La reserva no existe o no pertenece al cliente.', 1;
        INSERT dbo.Reclamo (Tipo, IdReserva, IdCliente, IdTecnico, Detalle, PedidoConsumidor)
        VALUES (@Tipo, @IdReserva, @IdCliente, @IdTecnico, @Detalle, @PedidoConsumidor);
        SET @IdReclamo = SCOPE_IDENTITY();
        INSERT dbo.Notificacion (IdUsuario, Tipo, Titulo, Mensaje, Url)
        SELECT a.IdUsuario, 'RECLAMO', CASE WHEN @Tipo = 'RECLAMO' THEN N'Nuevo reclamo' ELSE N'Nueva queja' END,
               CONCAT(N'Registro sobre la reserva ', @Num, N' pendiente de atención.'), CONCAT('/ReclamoAdmin/Index?id=', @IdReclamo)
        FROM dbo.Usuario a WHERE a.IdRol = 1 AND a.Estado = 'ACTIVO';
        COMMIT;
        SET @Ok = 1; SET @Mensaje = N'Tu registro fue enviado. Te notificaremos cuando sea atendido.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SET @IdReclamo = 0; SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo registrar el reclamo.' END;
    END CATCH
END
GO
CREATE PROCEDURE dbo.usp_Reclamo_ListarPorCliente @IdCliente INT, @Pagina INT = 1, @Tam INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT rc.IdReclamo, rc.Tipo, rc.IdReserva, r.NumeroReserva, rc.Detalle, rc.PedidoConsumidor, rc.Estado, rc.Respuesta,
           rc.FechaRegistro, rc.FechaRespuesta, COUNT(*) OVER () AS TotalRegistros
    FROM dbo.Reclamo rc
    JOIN dbo.Reserva r ON r.IdReserva = rc.IdReserva
    WHERE rc.IdCliente = @IdCliente
    ORDER BY rc.FechaRegistro DESC, rc.IdReclamo DESC
    OFFSET (CASE WHEN @Pagina <= 0 THEN 0 ELSE (@Pagina - 1) * @Tam END) ROWS
    FETCH NEXT (CASE WHEN @Pagina <= 0 THEN 2147483647 ELSE @Tam END) ROWS ONLY;
END
GO
CREATE PROCEDURE dbo.usp_Reclamo_Listar
    @Estado VARCHAR(12) = NULL, @Tipo VARCHAR(8) = NULL, @Buscar NVARCHAR(100) = NULL,
    @Pagina INT = 1, @Tam INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT rc.IdReclamo, rc.Tipo, rc.Estado, rc.IdReserva, r.NumeroReserva, CONCAT(uc.Nombres, ' ', uc.Apellidos) AS Cliente,
           CONCAT(ut.Nombres, ' ', ut.Apellidos) AS Tecnico, rc.FechaRegistro, rc.FechaRespuesta, COUNT(*) OVER () AS TotalRegistros
    FROM dbo.Reclamo rc
    JOIN dbo.Reserva r ON r.IdReserva = rc.IdReserva
    JOIN dbo.Cliente c ON c.IdCliente = rc.IdCliente
    JOIN dbo.Usuario uc ON uc.IdUsuario = c.IdUsuario
    LEFT JOIN dbo.Tecnico t ON t.IdTecnico = rc.IdTecnico
    LEFT JOIN dbo.Usuario ut ON ut.IdUsuario = t.IdUsuario
    WHERE (@Estado IS NULL OR rc.Estado = @Estado) AND (@Tipo IS NULL OR rc.Tipo = @Tipo)
      AND (@Buscar IS NULL OR r.NumeroReserva LIKE '%' + @Buscar + '%' OR uc.Nombres LIKE '%' + @Buscar + '%'
           OR uc.Apellidos LIKE '%' + @Buscar + '%' OR rc.Detalle LIKE '%' + @Buscar + '%')
    ORDER BY CASE WHEN rc.Estado IN ('ABIERTO', 'EN_REVISION') THEN 0 ELSE 1 END, rc.FechaRegistro DESC
    OFFSET (CASE WHEN @Pagina <= 0 THEN 0 ELSE (@Pagina - 1) * @Tam END) ROWS
    FETCH NEXT (CASE WHEN @Pagina <= 0 THEN 2147483647 ELSE @Tam END) ROWS ONLY;
END
GO
CREATE PROCEDURE dbo.usp_Reclamo_Obtener @IdReclamo INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT rc.IdReclamo, rc.Tipo, rc.Estado, rc.Detalle, rc.PedidoConsumidor, rc.Respuesta, rc.FechaRegistro, rc.FechaRespuesta,
           rc.IdReserva, r.NumeroReserva, e.Nombre AS EstadoReserva, r.Fecha AS FechaReserva, r.TotalEstimado,
           CONCAT(uc.Nombres, ' ', uc.Apellidos) AS Cliente, uc.Correo AS CorreoCliente, uc.Telefono AS TelefonoCliente,
           rc.IdTecnico, CONCAT(ut.Nombres, ' ', ut.Apellidos) AS Tecnico, t.PuntajePromedio, t.TotalCalificaciones,
           (SELECT COUNT(*) FROM dbo.Reclamo x WHERE x.IdTecnico = rc.IdTecnico) AS ReclamosDelTecnico
    FROM dbo.Reclamo rc
    JOIN dbo.Reserva r ON r.IdReserva = rc.IdReserva
    JOIN dbo.EstadoReserva e ON e.IdEstado = r.IdEstado
    JOIN dbo.Cliente c ON c.IdCliente = rc.IdCliente
    JOIN dbo.Usuario uc ON uc.IdUsuario = c.IdUsuario
    LEFT JOIN dbo.Tecnico t ON t.IdTecnico = rc.IdTecnico
    LEFT JOIN dbo.Usuario ut ON ut.IdUsuario = t.IdUsuario
    WHERE rc.IdReclamo = @IdReclamo;
END
GO
CREATE PROCEDURE dbo.usp_Reclamo_Responder
    @IdReclamo INT, @IdAdmin INT, @Estado VARCHAR(12), @Respuesta NVARCHAR(1000) = NULL,
    @Ok BIT OUTPUT, @Mensaje NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Actual VARCHAR(12), @IdUsuCli INT, @Num VARCHAR(20), @Final BIT = 0;
    SET @Ok = 0;
    BEGIN TRY
        BEGIN TRAN;
        SELECT @Actual = rc.Estado, @IdUsuCli = c.IdUsuario, @Num = r.NumeroReserva
        FROM dbo.Reclamo rc WITH (UPDLOCK)
        JOIN dbo.Cliente c ON c.IdCliente = rc.IdCliente
        JOIN dbo.Reserva r ON r.IdReserva = rc.IdReserva
        WHERE rc.IdReclamo = @IdReclamo;
        IF @Actual IS NULL THROW 50099, 'El reclamo no existe.', 1;
        IF @Actual IN ('RESUELTO', 'RECHAZADO') THROW 50099, 'El reclamo ya fue cerrado.', 1;
        IF @Estado NOT IN ('EN_REVISION', 'RESUELTO', 'RECHAZADO') THROW 50099, 'Estado de atención inválido.', 1;
        IF @Estado IN ('RESUELTO', 'RECHAZADO') SET @Final = 1;
        IF @Final = 1 AND NULLIF(LTRIM(RTRIM(@Respuesta)), '') IS NULL THROW 50099, 'Debe escribir la respuesta al cliente.', 1;
        UPDATE dbo.Reclamo
        SET Estado = @Estado, Respuesta = ISNULL(NULLIF(LTRIM(RTRIM(@Respuesta)), ''), Respuesta), IdUsuarioAtiende = @IdAdmin,
            FechaRespuesta = CASE WHEN @Final = 1 THEN SYSDATETIME() ELSE FechaRespuesta END
        WHERE IdReclamo = @IdReclamo;
        INSERT dbo.Notificacion (IdUsuario, Tipo, Titulo, Mensaje, Url)
        VALUES (@IdUsuCli, 'RECLAMO', N'Tu reclamo fue atendido',
                CONCAT(N'El registro sobre la reserva ', @Num, N' cambió a ', @Estado, N'.'), '/Reclamo/Mis');
        COMMIT;
        SET @Ok = 1; SET @Mensaje = CONCAT(N'Reclamo actualizado: ', @Estado, N'.');
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SET @Ok = 0;
        SET @Mensaje = CASE WHEN ERROR_NUMBER() BETWEEN 50000 AND 50099 THEN ERROR_MESSAGE()
                            ELSE N'No se pudo atender el reclamo.' END;
    END CATCH
END
GO
-- ============================================================================
-- Notificaciones internas
-- ============================================================================
CREATE PROCEDURE dbo.usp_Notificacion_Insertar
    @IdUsuario INT, @Tipo VARCHAR(20), @Titulo NVARCHAR(80), @Mensaje NVARCHAR(250), @Url VARCHAR(150) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.Notificacion (IdUsuario, Tipo, Titulo, Mensaje, Url) VALUES (@IdUsuario, @Tipo, @Titulo, @Mensaje, @Url);
END
GO
CREATE PROCEDURE dbo.usp_Notificacion_Contar @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS SinLeer FROM dbo.Notificacion WHERE IdUsuario = @IdUsuario AND Leida = 0;
END
GO
CREATE PROCEDURE dbo.usp_Notificacion_Listar @IdUsuario INT, @SoloNoLeidas BIT = 0, @Pagina INT = 1, @Tam INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdNotificacion, Tipo, Titulo, Mensaje, Url, Fecha, Leida, COUNT(*) OVER () AS TotalRegistros
    FROM dbo.Notificacion
    WHERE IdUsuario = @IdUsuario AND (@SoloNoLeidas = 0 OR Leida = 0)
    ORDER BY Fecha DESC, IdNotificacion DESC
    OFFSET (CASE WHEN @Pagina <= 0 THEN 0 ELSE (@Pagina - 1) * @Tam END) ROWS
    FETCH NEXT (CASE WHEN @Pagina <= 0 THEN 2147483647 ELSE @Tam END) ROWS ONLY;
END
GO
CREATE PROCEDURE dbo.usp_Notificacion_MarcarLeida @IdUsuario INT, @IdNotificacion INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Notificacion SET Leida = 1
    WHERE IdUsuario = @IdUsuario AND Leida = 0 AND (@IdNotificacion IS NULL OR IdNotificacion = @IdNotificacion);
    SELECT @@ROWCOUNT AS Actualizadas;
END
GO
-- ============================================================================
-- Reportes (R2 a R6; R1 es usp_Reporte_Reservas). @Pagina = 0 devuelve todas las filas
-- ============================================================================
CREATE PROCEDURE dbo.usp_Reporte_Ingresos
    @Desde DATE = NULL, @Hasta DATE = NULL, @IdTecnico INT = NULL, @IdEspecialidad INT = NULL,
    @Pagina INT = 1, @Tam INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    ;WITH F AS (
        SELECT CONCAT(u.Nombres, ' ', u.Apellidos) AS Tecnico, e.Nombre AS Especialidad,
               COUNT(DISTINCT r.IdReserva) AS Reservas, SUM(rs.Cantidad) AS Servicios, SUM(rs.Subtotal) AS Ingresos
        FROM dbo.Reserva r
        JOIN dbo.ReservaServicio rs ON rs.IdReserva = r.IdReserva
        JOIN dbo.Servicio sv ON sv.IdServicio = rs.IdServicio
        JOIN dbo.Especialidad e ON e.IdEspecialidad = sv.IdEspecialidad
        JOIN dbo.Tecnico t ON t.IdTecnico = r.IdTecnico
        JOIN dbo.Usuario u ON u.IdUsuario = t.IdUsuario
        WHERE r.IdEstado = 5
          AND (@Desde IS NULL OR r.Fecha >= @Desde) AND (@Hasta IS NULL OR r.Fecha <= @Hasta)
          AND (@IdTecnico IS NULL OR r.IdTecnico = @IdTecnico)
          AND (@IdEspecialidad IS NULL OR e.IdEspecialidad = @IdEspecialidad)
        GROUP BY u.Nombres, u.Apellidos, e.Nombre)
    SELECT F.Tecnico, F.Especialidad, F.Reservas, F.Servicios, F.Ingresos,
           COUNT(*) OVER () AS TotalRegistros, SUM(F.Ingresos) OVER () AS MontoTotal
    FROM F
    ORDER BY F.Tecnico, F.Especialidad
    OFFSET (CASE WHEN @Pagina <= 0 THEN 0 ELSE (@Pagina - 1) * @Tam END) ROWS
    FETCH NEXT (CASE WHEN @Pagina <= 0 THEN 2147483647 ELSE @Tam END) ROWS ONLY;
END
GO
CREATE PROCEDURE dbo.usp_Reporte_ServiciosTop
    @Desde DATE = NULL, @Hasta DATE = NULL, @IdEspecialidad INT = NULL, @Pagina INT = 1, @Tam INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    ;WITH F AS (
        SELECT sv.Nombre AS Servicio, e.Nombre AS Especialidad, COUNT(DISTINCT r.IdReserva) AS Reservas,
               SUM(rs.Cantidad) AS Cantidad, SUM(rs.Subtotal) AS Monto
        FROM dbo.ReservaServicio rs
        JOIN dbo.Reserva r ON r.IdReserva = rs.IdReserva
        JOIN dbo.Servicio sv ON sv.IdServicio = rs.IdServicio
        JOIN dbo.Especialidad e ON e.IdEspecialidad = sv.IdEspecialidad
        WHERE r.IdEstado NOT IN (6, 7, 8)
          AND (@Desde IS NULL OR r.Fecha >= @Desde) AND (@Hasta IS NULL OR r.Fecha <= @Hasta)
          AND (@IdEspecialidad IS NULL OR e.IdEspecialidad = @IdEspecialidad)
        GROUP BY sv.Nombre, e.Nombre)
    SELECT F.Servicio, F.Especialidad, F.Reservas, F.Cantidad, F.Monto,
           COUNT(*) OVER () AS TotalRegistros, SUM(F.Monto) OVER () AS MontoTotal
    FROM F
    ORDER BY F.Cantidad DESC, F.Servicio
    OFFSET (CASE WHEN @Pagina <= 0 THEN 0 ELSE (@Pagina - 1) * @Tam END) ROWS
    FETCH NEXT (CASE WHEN @Pagina <= 0 THEN 2147483647 ELSE @Tam END) ROWS ONLY;
END
GO
CREATE PROCEDURE dbo.usp_Reporte_Ranking @IdEspecialidad INT = NULL, @Pagina INT = 1, @Tam INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CONCAT(u.Nombres, ' ', u.Apellidos) AS Tecnico, t.EstadoVerificacion, t.AniosExperiencia, t.PuntajePromedio,
           t.TotalCalificaciones,
           (SELECT COUNT(*) FROM dbo.Reserva r WHERE r.IdTecnico = t.IdTecnico AND r.IdEstado = 5) AS ServiciosCompletados,
           COUNT(*) OVER () AS TotalRegistros
    FROM dbo.Tecnico t
    JOIN dbo.Usuario u ON u.IdUsuario = t.IdUsuario
    WHERE @IdEspecialidad IS NULL
       OR EXISTS (SELECT 1 FROM dbo.TecnicoEspecialidad te WHERE te.IdTecnico = t.IdTecnico AND te.IdEspecialidad = @IdEspecialidad)
    ORDER BY t.PuntajePromedio DESC, t.TotalCalificaciones DESC, u.Apellidos
    OFFSET (CASE WHEN @Pagina <= 0 THEN 0 ELSE (@Pagina - 1) * @Tam END) ROWS
    FETCH NEXT (CASE WHEN @Pagina <= 0 THEN 2147483647 ELSE @Tam END) ROWS ONLY;
END
GO
CREATE PROCEDURE dbo.usp_Reporte_Reclamos
    @Desde DATE = NULL, @Hasta DATE = NULL, @Estado VARCHAR(12) = NULL, @Tipo VARCHAR(8) = NULL,
    @Pagina INT = 1, @Tam INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT rc.IdReclamo, rc.Tipo, rc.Estado, r.NumeroReserva, CONCAT(uc.Nombres, ' ', uc.Apellidos) AS Cliente,
           ISNULL(CONCAT(ut.Nombres, ' ', ut.Apellidos), '') AS Tecnico, rc.FechaRegistro, rc.FechaRespuesta,
           COUNT(*) OVER () AS TotalRegistros
    FROM dbo.Reclamo rc
    JOIN dbo.Reserva r ON r.IdReserva = rc.IdReserva
    JOIN dbo.Cliente c ON c.IdCliente = rc.IdCliente
    JOIN dbo.Usuario uc ON uc.IdUsuario = c.IdUsuario
    LEFT JOIN dbo.Tecnico t ON t.IdTecnico = rc.IdTecnico
    LEFT JOIN dbo.Usuario ut ON ut.IdUsuario = t.IdUsuario
    WHERE (@Desde IS NULL OR CAST(rc.FechaRegistro AS DATE) >= @Desde) AND (@Hasta IS NULL OR CAST(rc.FechaRegistro AS DATE) <= @Hasta)
      AND (@Estado IS NULL OR rc.Estado = @Estado) AND (@Tipo IS NULL OR rc.Tipo = @Tipo)
    ORDER BY rc.FechaRegistro DESC
    OFFSET (CASE WHEN @Pagina <= 0 THEN 0 ELSE (@Pagina - 1) * @Tam END) ROWS
    FETCH NEXT (CASE WHEN @Pagina <= 0 THEN 2147483647 ELSE @Tam END) ROWS ONLY;
END
GO
CREATE PROCEDURE dbo.usp_Reporte_StockBajo @IdEspecialidad INT = NULL, @Pagina INT = 1, @Tam INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT m.Codigo, m.Nombre AS Material, e.Nombre AS Especialidad, m.UnidadMedida, m.Stock, m.StockMinimo,
           m.StockMinimo - m.Stock AS Faltante, COUNT(*) OVER () AS TotalRegistros
    FROM dbo.Material m
    JOIN dbo.Especialidad e ON e.IdEspecialidad = m.IdEspecialidad
    WHERE m.Estado = 1 AND m.Stock <= m.StockMinimo AND (@IdEspecialidad IS NULL OR m.IdEspecialidad = @IdEspecialidad)
    ORDER BY m.Stock - m.StockMinimo, m.Nombre
    OFFSET (CASE WHEN @Pagina <= 0 THEN 0 ELSE (@Pagina - 1) * @Tam END) ROWS
    FETCH NEXT (CASE WHEN @Pagina <= 0 THEN 2147483647 ELSE @Tam END) ROWS ONLY;
END
GO
-- ============================================================================
-- Indicadores del panel de inicio
-- ============================================================================
CREATE PROCEDURE dbo.usp_Dashboard_Administrador
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Mes DATE = DATEFROMPARTS(YEAR(SYSDATETIME()), MONTH(SYSDATETIME()), 1);
    SELECT (SELECT COUNT(*) FROM dbo.Reserva WHERE Fecha >= @Mes AND Fecha < DATEADD(MONTH, 1, @Mes)) AS ReservasMes,
           (SELECT ISNULL(SUM(CASE WHEN TipoPago IN ('ANTICIPO', 'SALDO') THEN Monto WHEN TipoPago = 'REEMBOLSO' THEN -Monto END), 0)
            FROM dbo.Pago WHERE Estado = 'APROBADO' AND FechaPago >= @Mes AND FechaPago < DATEADD(MONTH, 1, @Mes)) AS IngresosMes,
           (SELECT COUNT(*) FROM dbo.Tecnico WHERE EstadoVerificacion = 'VERIFICADO') AS TecnicosVerificados,
           (SELECT COUNT(*) FROM dbo.Tecnico WHERE EstadoVerificacion IN ('PENDIENTE', 'EN_REVISION', 'OBSERVADO')) AS TecnicosPendientes,
           (SELECT COUNT(*) FROM dbo.Reclamo WHERE Estado IN ('ABIERTO', 'EN_REVISION')) AS ReclamosAbiertos;
    SELECT CAST(r.FechaRegistro AS DATE) AS Fecha, COUNT(*) AS Total
    FROM dbo.Reserva r
    WHERE r.FechaRegistro >= DATEADD(DAY, -29, CAST(SYSDATETIME() AS DATE))
    GROUP BY CAST(r.FechaRegistro AS DATE)
    ORDER BY CAST(r.FechaRegistro AS DATE);
    SELECT e.Nombre AS Estado, COUNT(r.IdReserva) AS Total
    FROM dbo.EstadoReserva e
    LEFT JOIN dbo.Reserva r ON r.IdEstado = e.IdEstado
    GROUP BY e.IdEstado, e.Nombre
    ORDER BY e.IdEstado;
    SELECT TOP (5) sv.Nombre AS Servicio, SUM(rs.Cantidad) AS Total
    FROM dbo.ReservaServicio rs
    JOIN dbo.Reserva r ON r.IdReserva = rs.IdReserva
    JOIN dbo.Servicio sv ON sv.IdServicio = rs.IdServicio
    WHERE r.IdEstado NOT IN (6, 7, 8)
    GROUP BY sv.Nombre
    ORDER BY SUM(rs.Cantidad) DESC, sv.Nombre;
END
GO
CREATE PROCEDURE dbo.usp_Dashboard_Tecnico @IdTecnico INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Mes DATE = DATEFROMPARTS(YEAR(SYSDATETIME()), MONTH(SYSDATETIME()), 1);
    SELECT (SELECT COUNT(*) FROM dbo.Reserva WHERE IdTecnico = @IdTecnico AND IdEstado = 1) AS SolicitudesPendientes,
           (SELECT COUNT(*) FROM dbo.Reserva WHERE IdTecnico = @IdTecnico AND IdEstado = 5
                AND Fecha >= @Mes AND Fecha < DATEADD(MONTH, 1, @Mes)) AS ServiciosMes,
           (SELECT ISNULL(SUM(CostoFinal), 0) FROM dbo.Reserva WHERE IdTecnico = @IdTecnico AND IdEstado = 5
                AND Fecha >= @Mes AND Fecha < DATEADD(MONTH, 1, @Mes)) AS IngresosMes,
           t.PuntajePromedio, t.TotalCalificaciones
    FROM dbo.Tecnico t
    WHERE t.IdTecnico = @IdTecnico;
    SELECT TOP (5) r.IdReserva, r.NumeroReserva, r.Fecha, r.HoraInicio, e.Nombre AS Estado,
           CONCAT(uc.Nombres, ' ', uc.Apellidos) AS Cliente
    FROM dbo.Reserva r
    JOIN dbo.EstadoReserva e ON e.IdEstado = r.IdEstado
    JOIN dbo.Cliente c ON c.IdCliente = r.IdCliente
    JOIN dbo.Usuario uc ON uc.IdUsuario = c.IdUsuario
    WHERE r.IdTecnico = @IdTecnico AND r.IdEstado IN (2, 3) AND r.Fecha >= CAST(SYSDATETIME() AS DATE)
    ORDER BY r.Fecha, r.HoraInicio;
END
GO
CREATE PROCEDURE dbo.usp_Dashboard_Cliente @IdCliente INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT (SELECT COUNT(*) FROM dbo.Reserva WHERE IdCliente = @IdCliente AND IdEstado IN (1, 2, 3, 4)) AS ReservasActivas,
           (SELECT COUNT(*) FROM dbo.Reserva WHERE IdCliente = @IdCliente AND IdEstado = 5) AS ServiciosCompletados,
           (SELECT COUNT(*) FROM dbo.Reserva WHERE IdCliente = @IdCliente AND IdEstado = 4) AS SaldosPendientes;
    SELECT TOP (1) r.IdReserva, r.NumeroReserva, r.Fecha, r.HoraInicio, e.Nombre AS Estado,
           CONCAT(ut.Nombres, ' ', ut.Apellidos) AS Tecnico
    FROM dbo.Reserva r
    JOIN dbo.EstadoReserva e ON e.IdEstado = r.IdEstado
    JOIN dbo.Tecnico t ON t.IdTecnico = r.IdTecnico
    JOIN dbo.Usuario ut ON ut.IdUsuario = t.IdUsuario
    WHERE r.IdCliente = @IdCliente AND r.IdEstado IN (1, 2, 3) AND r.Fecha >= CAST(SYSDATETIME() AS DATE)
    ORDER BY r.Fecha, r.HoraInicio;
END
GO

-- Datos iniciales (catálogos y parámetros)
INSERT dbo.Rol (IdRol, Nombre, Descripcion) VALUES (1, 'ADMINISTRADOR', N'Gestiona la plataforma'), (2, 'CLIENTE', N'Contrata servicios'), (3, 'TECNICO', N'Presta servicios');
INSERT dbo.EstadoReserva (IdEstado, Nombre, Descripcion) VALUES
 (1, 'PENDIENTE', N'Esperando respuesta del técnico'), (2, 'CONFIRMADA', N'Aceptada por el técnico'), (3, 'EN_PROCESO', N'Servicio en ejecución'),
 (4, 'FINALIZADA', N'Costo final registrado; saldo pendiente'), (5, 'COMPLETADA', N'Pagada y cerrada'),
 (6, 'RECHAZADA', N'Rechazada por el técnico'), (7, 'CANCELADA', N'Cancelada'), (8, 'VENCIDA', N'Sin respuesta en el plazo');
INSERT dbo.Parametro (Clave, Valor, Descripcion) VALUES
 ('IGV_PORC', '18', N'Porcentaje de IGV'), ('ANTICIPO_PORC', '20', N'Porcentaje de anticipo'), ('HORAS_VENCIMIENTO', '12', N'Horas para responder'),
 ('GRANULARIDAD_MIN', '30', N'Minutos por bloque de agenda'), ('HORAS_MIN_ANTICIPACION', '2', N'Anticipación mínima para reservar'),
 ('DIAS_MAX_RESERVA', '30', N'Días máximos hacia adelante'), ('HORAS_CANCELACION', '24', N'Horas para cancelar con reembolso total'),
 ('TOPE_COSTO_FINAL_PORC', '150', N'Tope del costo final'), ('MAX_ARCHIVO_MB', '5', N'Tamaño máximo de documentos');
INSERT dbo.Especialidad (Nombre, Descripcion, Icono) VALUES
 (N'Gasfitería', N'Instalaciones y reparaciones de agua y desagüe', 'bi-droplet'), (N'Electricidad', N'Instalaciones y reparaciones eléctricas', 'bi-lightning-charge'),
 (N'Mantenimiento general', N'Reparaciones menores del hogar', 'bi-tools'), (N'Reparación de electrodomésticos', N'Línea blanca y pequeños artefactos', 'bi-plug');
INSERT dbo.Departamento VALUES ('15', N'Lima');
INSERT dbo.Provincia VALUES ('1501', '15', N'Lima');
INSERT dbo.Distrito (IdDistrito, IdProvincia, Nombre, Latitud, Longitud, CargoDesplazamiento, EsCobertura) VALUES   -- coordenadas referenciales
 ('150122', '1501', N'Miraflores', -12.121100, -77.029700, 8.00, 1), ('150131', '1501', N'San Isidro', -12.097700, -77.036500, 8.00, 1),
 ('150140', '1501', N'Santiago de Surco', -12.145000, -76.993000, 10.00, 1), ('150114', '1501', N'La Molina', -12.085000, -76.940000, 12.00, 1),
 ('150130', '1501', N'San Borja', -12.108600, -77.000000, 8.00, 1), ('150113', '1501', N'Jesús María', -12.070000, -77.054000, 8.00, 1);
INSERT dbo.Servicio (IdEspecialidad, Nombre, Descripcion, PrecioBase, DuracionMinutos) VALUES   -- precios de prueba
 (1, N'Reparación de fuga en tubería', N'Ubicación y reparación de fuga visible', 80.00, 60), (1, N'Instalación de grifería', N'Retiro e instalación de grifería', 70.00, 45),
 (1, N'Destape de desagüe', N'Destape de lavadero, ducha o inodoro', 90.00, 60), (2, N'Instalación de punto de luz', N'Punto de luz con cableado', 60.00, 45),
 (2, N'Cambio de interruptor o tomacorriente', N'Reemplazo de un elemento', 40.00, 30), (2, N'Revisión de tablero eléctrico', N'Diagnóstico y ajuste', 120.00, 90),
 (3, N'Mantenimiento de terma eléctrica', N'Limpieza y revisión', 110.00, 90), (4, N'Reparación de lavadora', N'Diagnóstico y reparación', 100.00, 60);
INSERT dbo.Material (Codigo, IdEspecialidad, Nombre, UnidadMedida, PrecioUnitario, Stock, StockMinimo) VALUES   -- precios de prueba
 ('GAS-001', 1, N'Grifería monocomando', 'und', 85.00, 20, 5), ('GAS-002', 1, N'Tubería PVC 1/2 pulgada', 'm', 6.50, 200, 40), ('GAS-003', 1, N'Cinta teflón', 'und', 3.00, 100, 20),
 ('ELE-001', 2, N'Cable eléctrico 2.5 mm²', 'm', 3.50, 300, 50), ('ELE-002', 2, N'Interruptor simple', 'und', 9.00, 80, 15), ('ELE-003', 2, N'Foco LED 9 W', 'und', 7.50, 120, 20);
GO

--Datos demo--
SET NOCOUNT ON;
INSERT dbo.Usuario (IdRol, Correo, ClaveHash, ClaveSalt, Nombres, Apellidos, TipoDocumento, NumeroDocumento, Telefono, Estado) VALUES
(1, 'admin@tecnihogar.pe', 0xA01EF19073489EA6153611A59CC3A67FC5B8C2B0DF969EB3790593EDD0C5CCAFCCE755C9169A99AA8491F9C9F7592CA0DB756A7BEAC5605B80A0F26428B72A53, 0x58ECFE15A0AFAE981A9D30DFE53EC78C40B919A4FE69D19157D34F0C407A3D09, N'Administrador', N'Sistema', 'DNI', '10000001', '999000001', 'ACTIVO'),
(2, 'cliente@tecnihogar.pe', 0x27B12FAD8AA0E85E4E8FEE71F95996084E27512E1A942FE94160855F5B503E1ADE8D7AB119B92F39558595E5C751FC28905A21C55C1DFE36542AF88C22816CE5, 0xC665E3FC7F32337DDC57153E19400D727908D0062FD303980B3B3963285A6BEA, N'María', N'Quispe Rojas', 'DNI', '40000002', '999000002', 'ACTIVO'),
(3, 'tecnico1@tecnihogar.pe', 0x96AA633C861EA06F3749BF95022EABE216A2C95BF2A0917CF48CE2FDEBD2E27D1F8B05A8A80C1D1F344FC85621A980B17BA5DB78BBE7212A47355DC38DC41011, 0xD894109CAD421BC697EA612AA718964B13E11D64BAD9B979F4FEC2D6E3300CF6, N'Luis', N'Paredes Soto', 'DNI', '40000003', '999000003', 'ACTIVO'),
(3, 'tecnico2@tecnihogar.pe', 0xE241011C7DBF4F34ABBEF72BF25642FED4C604CC206703ECD58131B6306CC020A22D94D671B6C04C90DF56B95050F8083517B3A16839DEFF752E6AD145768A37, 0xF06169F594D4BAE5DD464203B72304C7E745C232AFB64E614ACCF76C07DF4968, N'Carlos', N'Mendoza Vega', 'DNI', '40000004', '999000004', 'ACTIVO');

DECLARE @IdTec1 INT, @IdTec2 INT;
INSERT dbo.Cliente (IdUsuario, Direccion, IdDistrito, Referencia, Latitud, Longitud)
SELECT IdUsuario, N'Av. Larco 345, Dpto. 502', '150122', N'Frente al parque Kennedy', -12.121900, -77.030300
FROM dbo.Usuario WHERE Correo = 'cliente@tecnihogar.pe';
INSERT dbo.Tecnico (IdUsuario, AniosExperiencia, Descripcion, EstadoVerificacion, FechaVerificacion, Latitud, Longitud)
SELECT IdUsuario, 8, N'Electricista con 8 años de experiencia en instalaciones domiciliarias, tableros y luminarias.', 'VERIFICADO', SYSDATETIME(), -12.119000, -77.037000
FROM dbo.Usuario WHERE Correo = 'tecnico1@tecnihogar.pe';
INSERT dbo.Tecnico (IdUsuario, AniosExperiencia, Descripcion, EstadoVerificacion, FechaVerificacion, Latitud, Longitud)
SELECT IdUsuario, 5, N'Gasfitero con 5 años de experiencia en reparación de fugas, grifería y termas.', 'VERIFICADO', SYSDATETIME(), -12.103000, -77.019000
FROM dbo.Usuario WHERE Correo = 'tecnico2@tecnihogar.pe';
SELECT @IdTec1 = t.IdTecnico FROM dbo.Tecnico t JOIN dbo.Usuario u ON u.IdUsuario = t.IdUsuario WHERE u.Correo = 'tecnico1@tecnihogar.pe';
SELECT @IdTec2 = t.IdTecnico FROM dbo.Tecnico t JOIN dbo.Usuario u ON u.IdUsuario = t.IdUsuario WHERE u.Correo = 'tecnico2@tecnihogar.pe';
INSERT dbo.TecnicoEspecialidad (IdTecnico, IdEspecialidad) VALUES (@IdTec1, 2), (@IdTec2, 1);
INSERT dbo.TecnicoDistrito (IdTecnico, IdDistrito)
SELECT @IdTec1, IdDistrito FROM dbo.Distrito WHERE EsCobertura = 1;
INSERT dbo.TecnicoDistrito (IdTecnico, IdDistrito)
SELECT @IdTec2, IdDistrito FROM dbo.Distrito WHERE EsCobertura = 1;
INSERT dbo.Disponibilidad (IdTecnico, DiaSemana, HoraInicio, HoraFin)
SELECT t.IdTecnico, d.n, v.ini, v.fin
FROM (VALUES (@IdTec1), (@IdTec2)) t(IdTecnico)
CROSS JOIN (VALUES (1), (2), (3), (4), (5), (6)) d(n)
CROSS JOIN (VALUES (CAST('08:00' AS TIME(0)), CAST('13:00' AS TIME(0))), (CAST('14:00' AS TIME(0)), CAST('18:00' AS TIME(0)))) v(ini, fin);
GO

