/*
    Programa Comunal de Reciclaje
    Script 1: creacion de la base de datos y las tablas

    Orden de ejecucion: 01 -> 02 -> 03
    Motor: SQL Server
*/

IF DB_ID('ProgramaReciclaje') IS NULL
    CREATE DATABASE ProgramaReciclaje;
GO

USE ProgramaReciclaje;
GO

/* Si se vuelve a correr el script se borra todo para no duplicar.
   Las tablas se borran al reves por las llaves foraneas. */
IF OBJECT_ID('Canjes', 'U') IS NOT NULL DROP TABLE Canjes;
IF OBJECT_ID('RegistrosReciclaje', 'U') IS NOT NULL DROP TABLE RegistrosReciclaje;
IF OBJECT_ID('Recompensas', 'U') IS NOT NULL DROP TABLE Recompensas;
IF OBJECT_ID('CentrosAcopio', 'U') IS NOT NULL DROP TABLE CentrosAcopio;
IF OBJECT_ID('Materiales', 'U') IS NOT NULL DROP TABLE Materiales;
IF OBJECT_ID('CategoriasMaterial', 'U') IS NOT NULL DROP TABLE CategoriasMaterial;
IF OBJECT_ID('Administradores', 'U') IS NOT NULL DROP TABLE Administradores;
IF OBJECT_ID('Usuarios', 'U') IS NOT NULL DROP TABLE Usuarios;
IF OBJECT_ID('Personas', 'U') IS NOT NULL DROP TABLE Personas;
IF OBJECT_ID('Distritos', 'U') IS NOT NULL DROP TABLE Distritos;
GO


-- Se saca el distrito a su propia tabla para no repetir el texto en cada
-- vecino y en cada centro de acopio (tercera forma normal).
CREATE TABLE Distritos
(
    DistritoID  INT IDENTITY(1,1) NOT NULL,
    Nombre      VARCHAR(60)       NOT NULL,
    Canton      VARCHAR(60)       NOT NULL,

    CONSTRAINT PK_Distritos PRIMARY KEY (DistritoID),
    CONSTRAINT UQ_Distritos_Nombre UNIQUE (Nombre, Canton)
);
GO


/* Personas es la tabla base, igual que la clase abstracta Persona del programa.
   Los datos que comparten vecino y administrador viven aqui una sola vez, y cada
   especializacion guarda lo suyo en su propia tabla usando la misma llave. */
CREATE TABLE Personas
(
    PersonaID       INT IDENTITY(1,1) NOT NULL,
    Cedula          VARCHAR(15)       NOT NULL,
    Nombre          VARCHAR(100)      NOT NULL,
    Correo          VARCHAR(120)      NOT NULL,
    FechaRegistro   DATETIME2         NOT NULL CONSTRAINT DF_Personas_Fecha DEFAULT SYSDATETIME(),
    Activo          BIT               NOT NULL CONSTRAINT DF_Personas_Activo DEFAULT 1,

    CONSTRAINT PK_Personas PRIMARY KEY (PersonaID),
    CONSTRAINT UQ_Personas_Cedula UNIQUE (Cedula),
    CONSTRAINT CK_Personas_Cedula CHECK (LEN(Cedula) >= 9),
    CONSTRAINT CK_Personas_Correo CHECK (Correo LIKE '%_@_%._%')
);
GO


-- Vecino inscrito. El saldo se guarda para no tener que sumar todo el
-- historial cada vez que consulta; los procedimientos lo mantienen al dia.
CREATE TABLE Usuarios
(
    PersonaID           INT           NOT NULL,
    DistritoID          INT           NOT NULL,
    PuntosDisponibles   INT           NOT NULL CONSTRAINT DF_Usuarios_Disp DEFAULT 0,
    PuntosHistoricos    INT           NOT NULL CONSTRAINT DF_Usuarios_Hist DEFAULT 0,

    CONSTRAINT PK_Usuarios PRIMARY KEY (PersonaID),
    CONSTRAINT FK_Usuarios_Personas FOREIGN KEY (PersonaID) REFERENCES Personas (PersonaID),
    CONSTRAINT FK_Usuarios_Distritos FOREIGN KEY (DistritoID) REFERENCES Distritos (DistritoID),
    CONSTRAINT CK_Usuarios_Disponibles CHECK (PuntosDisponibles >= 0),
    CONSTRAINT CK_Usuarios_Historicos CHECK (PuntosHistoricos >= PuntosDisponibles)
);
GO


CREATE TABLE Administradores
(
    PersonaID   INT          NOT NULL,
    Institucion VARCHAR(100) NOT NULL,

    CONSTRAINT PK_Administradores PRIMARY KEY (PersonaID),
    CONSTRAINT FK_Administradores_Personas FOREIGN KEY (PersonaID) REFERENCES Personas (PersonaID)
);
GO


-- Papel, Plastico, Vidrio, Metal, Electronico. Es la tabla que agrupa las
-- estadisticas, por eso no se deja como texto suelto dentro de Materiales.
CREATE TABLE CategoriasMaterial
(
    CategoriaID INT IDENTITY(1,1) NOT NULL,
    Nombre      VARCHAR(40)       NOT NULL,
    Descripcion VARCHAR(200)      NULL,

    CONSTRAINT PK_CategoriasMaterial PRIMARY KEY (CategoriaID),
    CONSTRAINT UQ_CategoriasMaterial_Nombre UNIQUE (Nombre)
);
GO


CREATE TABLE Materiales
(
    MaterialID          INT IDENTITY(1,1) NOT NULL,
    CategoriaID         INT               NOT NULL,
    Nombre              VARCHAR(80)       NOT NULL,
    PuntosPorKilo       DECIMAL(6,2)      NOT NULL,
    Co2EvitadoPorKilo   DECIMAL(6,2)      NOT NULL,
    Preparacion         VARCHAR(200)      NULL,
    Activo              BIT               NOT NULL CONSTRAINT DF_Materiales_Activo DEFAULT 1,

    CONSTRAINT PK_Materiales PRIMARY KEY (MaterialID),
    CONSTRAINT FK_Materiales_Categorias FOREIGN KEY (CategoriaID) REFERENCES CategoriasMaterial (CategoriaID),
    CONSTRAINT UQ_Materiales_Nombre UNIQUE (Nombre),
    CONSTRAINT CK_Materiales_Puntos CHECK (PuntosPorKilo > 0),
    CONSTRAINT CK_Materiales_Co2 CHECK (Co2EvitadoPorKilo >= 0)
);
GO


CREATE TABLE CentrosAcopio
(
    CentroID    INT IDENTITY(1,1) NOT NULL,
    Nombre      VARCHAR(100)      NOT NULL,
    DistritoID  INT               NOT NULL,
    Horario     VARCHAR(80)       NOT NULL,
    Activo      BIT               NOT NULL CONSTRAINT DF_Centros_Activo DEFAULT 1,

    CONSTRAINT PK_CentrosAcopio PRIMARY KEY (CentroID),
    CONSTRAINT FK_Centros_Distritos FOREIGN KEY (DistritoID) REFERENCES Distritos (DistritoID)
);
GO


/* Cada entrega. PuntosGenerados y Co2Evitado quedan guardados en la fila
   en vez de calcularse al consultar: si manana cambia la tarifa de un material
   no se le puede alterar el historial a quien ya reciclo. */
CREATE TABLE RegistrosReciclaje
(
    RegistroID      INT IDENTITY(1,1) NOT NULL,
    UsuarioID       INT               NOT NULL,
    MaterialID      INT               NOT NULL,
    CentroID        INT               NOT NULL,
    RegistradoPor   INT               NULL,
    Kilos           DECIMAL(8,2)      NOT NULL,
    PuntosGenerados INT               NOT NULL,
    Co2Evitado      DECIMAL(8,2)      NOT NULL,
    Fecha           DATETIME2         NOT NULL CONSTRAINT DF_Registros_Fecha DEFAULT SYSDATETIME(),

    CONSTRAINT PK_RegistrosReciclaje PRIMARY KEY (RegistroID),
    CONSTRAINT FK_Registros_Usuarios FOREIGN KEY (UsuarioID) REFERENCES Usuarios (PersonaID),
    CONSTRAINT FK_Registros_Materiales FOREIGN KEY (MaterialID) REFERENCES Materiales (MaterialID),
    CONSTRAINT FK_Registros_Centros FOREIGN KEY (CentroID) REFERENCES CentrosAcopio (CentroID),
    CONSTRAINT FK_Registros_Admin FOREIGN KEY (RegistradoPor) REFERENCES Administradores (PersonaID),
    CONSTRAINT CK_Registros_Kilos CHECK (Kilos > 0 AND Kilos <= 500),
    CONSTRAINT CK_Registros_Puntos CHECK (PuntosGenerados >= 0)
);
GO


CREATE TABLE Recompensas
(
    RecompensaID INT IDENTITY(1,1) NOT NULL,
    Nombre       VARCHAR(100)      NOT NULL,
    Patrocinador VARCHAR(100)      NOT NULL,
    CostoPuntos  INT               NOT NULL,
    Stock        INT               NOT NULL,
    Activa       BIT               NOT NULL CONSTRAINT DF_Recompensas_Activa DEFAULT 1,

    CONSTRAINT PK_Recompensas PRIMARY KEY (RecompensaID),
    CONSTRAINT CK_Recompensas_Costo CHECK (CostoPuntos > 0),
    CONSTRAINT CK_Recompensas_Stock CHECK (Stock >= 0)
);
GO


CREATE TABLE Canjes
(
    CanjeID         INT IDENTITY(1,1) NOT NULL,
    UsuarioID       INT               NOT NULL,
    RecompensaID    INT               NOT NULL,
    PuntosDebitados INT               NOT NULL,
    Codigo          VARCHAR(30)       NOT NULL,
    Estado          VARCHAR(15)       NOT NULL CONSTRAINT DF_Canjes_Estado DEFAULT 'Pendiente',
    Fecha           DATETIME2         NOT NULL CONSTRAINT DF_Canjes_Fecha DEFAULT SYSDATETIME(),

    CONSTRAINT PK_Canjes PRIMARY KEY (CanjeID),
    CONSTRAINT FK_Canjes_Usuarios FOREIGN KEY (UsuarioID) REFERENCES Usuarios (PersonaID),
    CONSTRAINT FK_Canjes_Recompensas FOREIGN KEY (RecompensaID) REFERENCES Recompensas (RecompensaID),
    CONSTRAINT UQ_Canjes_Codigo UNIQUE (Codigo),
    CONSTRAINT CK_Canjes_Puntos CHECK (PuntosDebitados > 0),
    CONSTRAINT CK_Canjes_Estado CHECK (Estado IN ('Pendiente', 'Entregado', 'Vencido'))
);
GO


/* Indices sobre las columnas por las que mas se filtra en los reportes.
   Sin estos, cada consulta de estadisticas recorre la tabla completa. */
CREATE INDEX IX_Registros_Usuario ON RegistrosReciclaje (UsuarioID);
CREATE INDEX IX_Registros_Fecha ON RegistrosReciclaje (Fecha);
CREATE INDEX IX_Registros_Material ON RegistrosReciclaje (MaterialID);
CREATE INDEX IX_Canjes_Usuario ON Canjes (UsuarioID);
GO
