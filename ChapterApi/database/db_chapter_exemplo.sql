IF DB_ID('Chapter') IS NULL CREATE DATABASE Chapter;
GO
USE Chapter;
GO
IF OBJECT_ID('dbo.Livros', 'U') IS NULL
CREATE TABLE dbo.Livros (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Titulo NVARCHAR(200) NOT NULL,
    QuantidadePaginas INT NOT NULL,
    Disponivel BIT NOT NULL DEFAULT 1
);
GO
IF OBJECT_ID('dbo.Usuarios', 'U') IS NULL
CREATE TABLE dbo.Usuarios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Email NVARCHAR(200) NOT NULL,
    SenhaHash NVARCHAR(500) NOT NULL,
    Perfil NVARCHAR(20) NOT NULL DEFAULT 'Leitor',
    CONSTRAINT UQ_Usuarios_Email UNIQUE (Email)
);
GO
