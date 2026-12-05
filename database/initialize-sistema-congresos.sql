-- Reconstruct the SQL Server schema from src/ConferenceManagement/ModeloCongreso.edmx.
-- Run the entire script in SSMS. Sample records are fictional.
USE [master];
GO

IF DB_ID(N'SistemaCongresos') IS NULL
    CREATE DATABASE [SistemaCongresos];
GO

USE [SistemaCongresos];
GO

SET XACT_ABORT ON;

IF EXISTS (SELECT 1 FROM sys.tables)
    THROW 50001, 'SistemaCongresos already contains tables. Use an empty database.', 1;

BEGIN TRANSACTION;

CREATE TABLE [dbo].[Artículo] (
    [idArt] smallint NOT NULL,
    [nombre] char(40) NULL,
    [área] char(30) NULL,
    CONSTRAINT [PK_Artículo] PRIMARY KEY ([idArt])
);

CREATE TABLE [dbo].[Autor] (
    [idAut] smallint NOT NULL,
    [nombre] char(30) NULL,
    [email] char(30) NULL,
    [numArt] smallint NULL,
    CONSTRAINT [PK_Autor] PRIMARY KEY ([idAut])
);

CREATE TABLE [dbo].[Beca] (
    [idBeca] smallint NOT NULL,
    [idInst] smallint NULL,
    [idAut] smallint NULL,
    [fechaIni] date NULL,
    [fechaFin] date NULL,
    CONSTRAINT [PK_Beca] PRIMARY KEY ([idBeca])
);

CREATE TABLE [dbo].[Congreso] (
    [idCon] smallint NOT NULL,
    [nomCon] char(30) NULL,
    [fechaIni] date NULL,
    [fechaFin] date NULL,
    CONSTRAINT [PK_Congreso] PRIMARY KEY ([idCon])
);

CREATE TABLE [dbo].[Escribe] (
    [idAut] smallint NOT NULL,
    [idArt] smallint NOT NULL,
    CONSTRAINT [PK_Escribe] PRIMARY KEY ([idAut], [idArt])
);

CREATE TABLE [dbo].[Institución] (
    [idInst] smallint NOT NULL,
    [nombre] char(30) NULL,
    [domicilio] char(50) NULL,
    [país] char(20) NULL,
    CONSTRAINT [PK_Institución] PRIMARY KEY ([idInst])
);

CREATE TABLE [dbo].[Patrocina] (
    [idInst] smallint NOT NULL,
    [idCon] smallint NOT NULL,
    [monto] float NULL,
    CONSTRAINT [PK_Patrocina] PRIMARY KEY ([idInst], [idCon])
);

CREATE TABLE [dbo].[Presenta] (
    [idArt] smallint NOT NULL,
    [idCon] smallint NOT NULL,
    [nombreExpositor] char(40) NULL,
    [fecha] date NULL,
    [horario] char(30) NULL,
    CONSTRAINT [PK_Presenta] PRIMARY KEY ([idArt], [idCon])
);

CREATE TABLE [dbo].[Responsable] (
    [idCon] smallint NOT NULL,
    [idInst] smallint NOT NULL,
    CONSTRAINT [PK_Responsable] PRIMARY KEY ([idCon], [idInst])
);

CREATE TABLE [dbo].[Trabaja] (
    [idAut] smallint NOT NULL,
    [idInst] smallint NOT NULL,
    CONSTRAINT [PK_Trabaja] PRIMARY KEY ([idAut], [idInst])
);

ALTER TABLE [dbo].[Beca] ADD CONSTRAINT [FK__Beca__idAut__25869641]
    FOREIGN KEY ([idAut]) REFERENCES [dbo].[Autor] ([idAut]);
ALTER TABLE [dbo].[Beca] ADD CONSTRAINT [FK__Beca__idInst__24927208]
    FOREIGN KEY ([idInst]) REFERENCES [dbo].[Institución] ([idInst]);
ALTER TABLE [dbo].[Escribe] ADD CONSTRAINT [FK__Escribe__idArt__3B75D760]
    FOREIGN KEY ([idArt]) REFERENCES [dbo].[Artículo] ([idArt]);
ALTER TABLE [dbo].[Escribe] ADD CONSTRAINT [FK__Escribe__idAut__3A81B327]
    FOREIGN KEY ([idAut]) REFERENCES [dbo].[Autor] ([idAut]);
ALTER TABLE [dbo].[Patrocina] ADD CONSTRAINT [FK__Patrocina__idCon__1DE57479]
    FOREIGN KEY ([idCon]) REFERENCES [dbo].[Congreso] ([idCon]);
ALTER TABLE [dbo].[Patrocina] ADD CONSTRAINT [FK__Patrocina__idIns__1CF15040]
    FOREIGN KEY ([idInst]) REFERENCES [dbo].[Institución] ([idInst]);
ALTER TABLE [dbo].[Presenta] ADD CONSTRAINT [FK__Presenta__idArt__20C1E124]
    FOREIGN KEY ([idArt]) REFERENCES [dbo].[Artículo] ([idArt]);
ALTER TABLE [dbo].[Presenta] ADD CONSTRAINT [FK__Presenta__idCon__21B6055D]
    FOREIGN KEY ([idCon]) REFERENCES [dbo].[Congreso] ([idCon]);
ALTER TABLE [dbo].[Responsable] ADD CONSTRAINT [FK__Responsab__idCon__1920BF5C]
    FOREIGN KEY ([idCon]) REFERENCES [dbo].[Congreso] ([idCon]);
ALTER TABLE [dbo].[Responsable] ADD CONSTRAINT [FK__Responsab__idIns__1A14E395]
    FOREIGN KEY ([idInst]) REFERENCES [dbo].[Institución] ([idInst]);
ALTER TABLE [dbo].[Trabaja] ADD CONSTRAINT [FK__Trabaja__idAut__36B12243]
    FOREIGN KEY ([idAut]) REFERENCES [dbo].[Autor] ([idAut]);
ALTER TABLE [dbo].[Trabaja] ADD CONSTRAINT [FK__Trabaja__idInst__37A5467C]
    FOREIGN KEY ([idInst]) REFERENCES [dbo].[Institución] ([idInst]);

-- A small dataset for the author, article, and conference screens.
INSERT INTO [dbo].[Autor] ([idAut], [nombre], [email], [numArt])
VALUES (1, 'Ana Demo', 'ana@example.com', 1), (2, 'Luis Demo', 'luis@example.com', 1);

INSERT INTO [dbo].[Artículo] ([idArt], [nombre], [área])
VALUES (1, 'Database Design', 'Computer Science'), (2, 'Query Optimization', 'Computer Science');

INSERT INTO [dbo].[Congreso] ([idCon], [nomCon], [fechaIni], [fechaFin])
VALUES (1, 'Demo Data Conference', '20261112', '20261113');

INSERT INTO [dbo].[Institución] ([idInst], [nombre], [domicilio], [país])
VALUES (1, 'Demo Institute', '100 Sample Street', 'Mexico');

INSERT INTO [dbo].[Escribe] ([idAut], [idArt]) VALUES (1, 1), (2, 1);
INSERT INTO [dbo].[Trabaja] ([idAut], [idInst]) VALUES (1, 1), (2, 1);
INSERT INTO [dbo].[Presenta] ([idArt], [idCon], [nombreExpositor], [fecha], [horario])
VALUES (1, 1, 'Ana Demo', '20261112', '10:00');
INSERT INTO [dbo].[Responsable] ([idCon], [idInst]) VALUES (1, 1);
INSERT INTO [dbo].[Patrocina] ([idInst], [idCon], [monto]) VALUES (1, 1, 1000);
INSERT INTO [dbo].[Beca] ([idBeca], [idInst], [idAut], [fechaIni], [fechaFin])
VALUES (1, 1, 1, '20261101', '20261130');

COMMIT TRANSACTION;
GO
