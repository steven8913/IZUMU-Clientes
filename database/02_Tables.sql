

CREATE TABLE TipoIdentificacion (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL
);

CREATE TABLE [Plan] (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Descripcion VARCHAR(250) NULL
);

CREATE TABLE Cliente (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    
    TipoIdentificacionId INT NOT NULL,
    NumeroIdentificacion VARCHAR(20) NOT NULL,
    FechaNacimiento DATE NOT NULL,
    
    PrimerNombre VARCHAR(50) NOT NULL,
    SegundoNombre VARCHAR(50) NULL,
    PrimerApellido VARCHAR(50) NOT NULL,
    SegundoApellido VARCHAR(50) NULL,
    
    Direccion VARCHAR(150) NOT NULL,
    Celular VARCHAR(15) NOT NULL,
    Email VARCHAR(100) NOT NULL,
    
    PlanId INT NOT NULL,
    
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE(),
    FechaActualizacion DATETIME NULL,

    CONSTRAINT FK_Cliente_TipoIdentificacion
        FOREIGN KEY (TipoIdentificacionId)
        REFERENCES TipoIdentificacion(Id),

    CONSTRAINT FK_Cliente_Plan
        FOREIGN KEY (PlanId)
        REFERENCES [Plan](Id)
);

ALTER TABLE Cliente
ADD CONSTRAINT UQ_Cliente_Identificacion
UNIQUE (TipoIdentificacionId, NumeroIdentificacion);

CREATE INDEX IX_Cliente_NumeroIdentificacion
ON Cliente (NumeroIdentificacion);

INSERT INTO TipoIdentificacion (Nombre)
VALUES 
('Cédula de Ciudadanía'),
('Tarjeta de Identidad'),
('Cédula de Extranjería'),
('Pasaporte');

INSERT INTO [Plan] (Nombre, Descripcion)
VALUES 
('Plan Básico', 'Cobertura esencial'),
('Plan Intermedio', 'Cobertura ampliada'),
('Plan Premium', 'Cobertura completa');
