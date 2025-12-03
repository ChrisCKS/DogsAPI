

-- Criar banco de dados
CREATE DATABASE Dogs;
GO

USE Dogs;
GO

-- Criar tabela de Breeds
CREATE TABLE Breeds
(
    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    Tipo VARCHAR(50) NOT NULL,

    Name VARCHAR(200) NOT NULL,

    LifeMin INT NOT NULL,
    LifeMax INT NOT NULL,

    MaleWeightMin INT NOT NULL,
    MaleWeightMax INT NOT NULL,

    FemaleWeightMin INT NOT NULL,
    FemaleWeightMax INT NOT NULL
);
GO
