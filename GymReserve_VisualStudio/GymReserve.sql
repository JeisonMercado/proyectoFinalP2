SET QUOTED_IDENTIFIER ON; SET ANSI_NULLS ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON; SET ANSI_PADDING ON; SET CONCAT_NULL_YIELDS_NULL ON; SET NUMERIC_ROUNDABORT OFF;
IF DB_ID('GymReserve') IS NULL EXEC(N'CREATE DATABASE GymReserve');
GO
USE GymReserve;
GO
IF OBJECT_ID('dbo.Usuarios') IS NULL
CREATE TABLE dbo.Usuarios(
 IdUsuario int IDENTITY PRIMARY KEY, Nombre nvarchar(100) NOT NULL,
 Correo nvarchar(120) COLLATE Latin1_General_100_CI_AS NOT NULL UNIQUE,
 [Contraseña] nvarchar(256) NOT NULL,
 Rol nvarchar(20) NOT NULL CHECK(Rol IN ('Administrador','Cliente')), Estado bit NOT NULL);
IF OBJECT_ID('dbo.Servicios') IS NULL
CREATE TABLE dbo.Servicios(
 IdServicio int IDENTITY PRIMARY KEY, Nombre nvarchar(100) NOT NULL UNIQUE,
 Descripcion nvarchar(250) NOT NULL, Precio decimal(10,2) NOT NULL CHECK(Precio>=0),
 Duracion int NOT NULL CHECK(Duracion BETWEEN 1 AND 1440), Estado bit NOT NULL);
IF OBJECT_ID('dbo.Reservas') IS NULL
BEGIN
 CREATE TABLE dbo.Reservas(
 IdReserva int IDENTITY PRIMARY KEY, IdUsuario int NOT NULL REFERENCES dbo.Usuarios,
 IdServicio int NOT NULL REFERENCES dbo.Servicios, FechaHora datetime NOT NULL,
 Duracion int NOT NULL CHECK(Duracion>0), Precio decimal(10,2) NOT NULL CHECK(Precio>=0),
 Fin AS DATEADD(minute,Duracion,FechaHora) PERSISTED,
 Estado nvarchar(20) NOT NULL CHECK(Estado IN ('Confirmada','Completada','Cancelada')));
 CREATE INDEX IX_Agenda ON dbo.Reservas(IdServicio,Estado,FechaHora) INCLUDE(Fin);
 CREATE INDEX IX_Historial ON dbo.Reservas(IdUsuario,FechaHora);
END;
GO
IF OBJECT_ID('dbo.Instalacion') IS NULL
BEGIN
 SET XACT_ABORT ON;
 BEGIN TRAN;
 CREATE TABLE dbo.Instalacion(VersionDatos int PRIMARY KEY);
 INSERT dbo.Usuarios
 SELECT * FROM (VALUES
 (N'Administración','admin@gym.local','kUz6z04pQpUVJXnHuONrSA==.mhNWX6jGZsGUk74E3EKH73VbenK8afbpHqr0siVS8A4=','Administrador',1),
 ('Cliente Demo','cliente@gym.local','Yi4Xx3/Vpn361cWR6iLeog==.lapxOA4zAO2CE/jCoHXea59ynmzU6b0qkbFuXHFXgg8=','Cliente',1)
 ) d(n,c,h,r,e) WHERE NOT EXISTS(SELECT 1 FROM dbo.Usuarios WHERE Correo=d.c);
 INSERT dbo.Servicios
 SELECT *,1 FROM (VALUES
 ('Spinning',N'Ciclismo en sala',500,45),(N'Entrenamiento funcional',N'Fuerza y coordinación',800,60),
 ('Yoga',N'Flexibilidad y respiración',450,50),('Entrenamiento personalizado',N'Sesión individual',1200,60),
 ('Pilates',N'Control y equilibrio',650,45),('Boxeo',N'Clase de acondicionamiento',750,60)
 ) d(n,t,p,m) WHERE NOT EXISTS(SELECT 1 FROM dbo.Servicios WHERE Nombre=d.n);
 INSERT dbo.Instalacion VALUES(1);
 COMMIT;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Login @Correo nvarchar(120)
AS
BEGIN
 SET NOCOUNT ON;
 SELECT * FROM dbo.Usuarios WHERE Correo=@Correo;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_ListarUsuarios @Id int=NULL
AS
BEGIN
 SET NOCOUNT ON;
 SELECT IdUsuario,Nombre,Correo,Rol,Estado FROM dbo.Usuarios WHERE @Id IS NULL OR IdUsuario=@Id ORDER BY Nombre;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_RegistrarUsuario @Nombre nvarchar(100), @Correo nvarchar(120), @Hash nvarchar(256), @Rol nvarchar(20), @Estado bit
AS
BEGIN
 SET NOCOUNT ON;
 INSERT dbo.Usuarios VALUES(@Nombre,@Correo,@Hash,@Rol,@Estado);
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_ActualizarUsuario @Id int, @Nombre nvarchar(100), @Correo nvarchar(120), @Hash nvarchar(256), @Rol nvarchar(20), @Estado bit
AS
BEGIN
 SET NOCOUNT ON;
 UPDATE dbo.Usuarios SET Nombre=@Nombre,Correo=@Correo,[Contraseña]=COALESCE(@Hash,[Contraseña]),Rol=@Rol,Estado=@Estado WHERE IdUsuario=@Id;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_CambiarEstadoUsuario @Id int, @Estado bit
AS
BEGIN
 SET NOCOUNT ON;
 UPDATE dbo.Usuarios SET Estado=@Estado WHERE IdUsuario=@Id;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_ListarServicios 
AS
BEGIN
 SET NOCOUNT ON;
 SELECT * FROM dbo.Servicios ORDER BY Nombre;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_RegistrarServicio @Nombre nvarchar(100), @Descripcion nvarchar(250), @Precio decimal(10,2), @Duracion int, @Estado bit
AS
BEGIN
 SET NOCOUNT ON;
 INSERT dbo.Servicios VALUES(@Nombre,@Descripcion,@Precio,@Duracion,@Estado);
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_ActualizarServicio @Id int, @Nombre nvarchar(100), @Descripcion nvarchar(250), @Precio decimal(10,2), @Duracion int, @Estado bit
AS
BEGIN
 SET NOCOUNT ON;
 UPDATE dbo.Servicios SET Nombre=@Nombre,Descripcion=@Descripcion,Precio=@Precio,Duracion=@Duracion,Estado=@Estado WHERE IdServicio=@Id;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_CambiarEstadoServicio @Id int, @Estado bit
AS
BEGIN
 SET NOCOUNT ON;
 UPDATE dbo.Servicios SET Estado=@Estado WHERE IdServicio=@Id;
END;
GO
CREATE OR ALTER VIEW dbo.Agenda AS
 SELECT r.*,u.Nombre Cliente,u.Correo,s.Nombre Servicio FROM dbo.Reservas r
 JOIN dbo.Usuarios u ON u.IdUsuario=r.IdUsuario JOIN dbo.Servicios s ON s.IdServicio=r.IdServicio;
GO
CREATE OR ALTER PROCEDURE dbo.sp_ReporteReservas @Propietario int=NULL,@Servicio int=NULL,@Desde date=NULL,@Hasta date=NULL,@Estado nvarchar(20)=NULL
AS
BEGIN
 SET NOCOUNT ON;
 SELECT * FROM dbo.Agenda WHERE (@Propietario IS NULL OR IdUsuario=@Propietario)
 AND (@Servicio IS NULL OR IdServicio=@Servicio) AND (@Desde IS NULL OR FechaHora>=@Desde)
 AND (@Hasta IS NULL OR CAST(FechaHora AS date)<=@Hasta) AND (@Estado IS NULL OR Estado=@Estado)
 ORDER BY FechaHora DESC;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_ListarReservas @Propietario int=NULL
AS
BEGIN
 SET NOCOUNT ON;
 EXEC dbo.sp_ReporteReservas @Propietario;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_EstadisticasDashboard @Propietario int=NULL
AS
BEGIN
 SET NOCOUNT ON;
 SELECT COUNT(*) Total,COUNT(CASE WHEN Estado='Confirmada' THEN 1 END) Confirmadas,
 COUNT(CASE WHEN Estado='Cancelada' THEN 1 END) Canceladas,
 COALESCE(SUM(CASE WHEN Estado<>'Cancelada' THEN Precio END),0) Ingresos,
 (SELECT COUNT(*) FROM dbo.Servicios WHERE Estado=1) Disponibles FROM dbo.Reservas WHERE (@Propietario IS NULL OR IdUsuario=@Propietario);
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_VerificarDisponibilidad @Cliente int,@Servicio int,@Inicio datetime,@Id int=0,@Guardar bit=0
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 BEGIN TRY
  BEGIN TRAN;
  DECLARE @Precio decimal(10,2),@Min int,@Fin datetime;
  -- La fila del servicio serializa todas las solicitudes del mismo recurso.
  SELECT @Precio=Precio,@Min=Duracion FROM dbo.Servicios WITH(UPDLOCK,HOLDLOCK)
   WHERE IdServicio=@Servicio AND Estado=1;
  IF @Min IS NULL THROW 50001,N'Servicio inactivo o inexistente.',1;
  IF NOT EXISTS(SELECT 1 FROM dbo.Usuarios WITH(HOLDLOCK) WHERE IdUsuario=@Cliente AND Estado=1 AND Rol='Cliente')
   THROW 50002,N'Seleccione un cliente activo.',1;
  IF @Id<>0
  BEGIN
   SET @Min=NULL;
   SELECT @Min=Duracion FROM dbo.Reservas WITH(UPDLOCK,HOLDLOCK)
    WHERE IdReserva=@Id AND IdUsuario=@Cliente AND IdServicio=@Servicio AND Estado='Confirmada';
   IF @Min IS NULL THROW 50003,N'La reserva no permite este cambio.',1;
  END;
  IF @Inicio<=GETDATE() OR @Inicio IS NULL THROW 50004,N'El horario debe ser futuro.',1;
  SET @Fin=DATEADD(minute,@Min,@Inicio);
  IF EXISTS(SELECT 1 FROM dbo.Reservas WITH(UPDLOCK,HOLDLOCK)
    WHERE IdServicio=@Servicio AND Estado='Confirmada' AND IdReserva<>@Id
     AND FechaHora<@Fin AND Fin>@Inicio)
   THROW 50005,N'El horario ya está ocupado.',1;
  IF @Guardar=1
  BEGIN
   IF @Id=0
   BEGIN
    INSERT dbo.Reservas(IdUsuario,IdServicio,FechaHora,Duracion,Precio,Estado)
     VALUES(@Cliente,@Servicio,@Inicio,@Min,@Precio,'Confirmada');
    SET @Id=SCOPE_IDENTITY();
   END
   ELSE UPDATE dbo.Reservas SET FechaHora=@Inicio WHERE IdReserva=@Id;
   SELECT * FROM dbo.Agenda WHERE IdReserva=@Id;
  END;
  COMMIT;
 END TRY
 BEGIN CATCH
  IF XACT_STATE()<>0 ROLLBACK;
  THROW;
 END CATCH
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_RegistrarReserva @Cliente int,@Servicio int,@Inicio datetime
AS
BEGIN
 SET NOCOUNT ON;
 EXEC dbo.sp_VerificarDisponibilidad @Cliente,@Servicio,@Inicio,0,1;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_ModificarReserva @Cliente int,@Servicio int,@Inicio datetime,@Id int
AS
BEGIN
 SET NOCOUNT ON;
 IF @Id<=0 THROW 50003,N'Reserva inválida.',1;
 EXEC dbo.sp_VerificarDisponibilidad @Cliente,@Servicio,@Inicio,@Id,1;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_EstadoReserva @Id int,@Propietario int,@Estado nvarchar(20)
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 BEGIN TRY
  BEGIN TRAN;
  IF @Estado NOT IN ('Cancelada','Completada') OR (@Propietario IS NOT NULL AND @Estado='Completada')
   THROW 50006,N'Acceso denegado.',1;
  UPDATE dbo.Reservas SET Estado=@Estado WHERE IdReserva=@Id AND (@Propietario IS NULL OR IdUsuario=@Propietario) AND Estado='Confirmada';
  IF @@ROWCOUNT=0 THROW 50007,N'Reserva ajena, inexistente o finalizada.',1;
  SELECT * FROM dbo.Agenda WHERE IdReserva=@Id;
  COMMIT;
 END TRY
 BEGIN CATCH
  IF XACT_STATE()<>0 ROLLBACK;
  THROW;
 END CATCH
END;
GO



