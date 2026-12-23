-- ============================================================
-- Event Management API — Esquema de Base de Datos MySQL
-- Actualizado: 2026-05-25
-- Motor: InnoDB | Charset: utf8mb4 | Collation: utf8mb4_unicode_ci
-- OBSOLETO: use database/schema.sql generado desde las migraciones EF revisadas.
-- Este archivo conserva el esquema histórico y no debe aplicarse a bases nuevas.
-- ============================================================

-- Crear la base de datos si no existe
CREATE DATABASE IF NOT EXISTS event_management_db
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE event_management_db;

-- ============================================================
-- 1. PERFILES
-- ============================================================
CREATE TABLE Perfiles (
    Id          INT             NOT NULL AUTO_INCREMENT,
    Nombre      LONGTEXT        NOT NULL,
    CreatedAt   DATETIME(6)     NULL,
    UpdatedAt   DATETIME(6)     NULL,

    PRIMARY KEY (Id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;


-- ============================================================
-- 2. CATEGORIAS
-- ============================================================
CREATE TABLE Categorias (
    Id          INT             NOT NULL AUTO_INCREMENT,
    Nombre      LONGTEXT        NOT NULL,
    IsDeleted   TINYINT(1)      NOT NULL,
    CreatedAt   DATETIME(6)     NULL,
    UpdatedAt   DATETIME(6)     NULL,

    PRIMARY KEY (Id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;


-- ============================================================
-- 3. USUARIOS
-- ============================================================
CREATE TABLE Usuarios (
    Id          INT             NOT NULL AUTO_INCREMENT,
    Nombre      LONGTEXT        NOT NULL,
    Email       LONGTEXT        NOT NULL,
    Password    LONGTEXT        NOT NULL,
    IdPerfil    INT             NOT NULL,
    Activo      TINYINT(1)      NOT NULL,
    IsLike      TINYINT(1)      NOT NULL,
    GiveLike    TINYINT(1)      NOT NULL,
    PerfilId    INT             NOT NULL,
    CreatedAt   DATETIME(6)     NULL,
    UpdatedAt   DATETIME(6)     NULL,

    PRIMARY KEY (Id),

    CONSTRAINT FK_Usuarios_Perfiles_PerfilId
        FOREIGN KEY (PerfilId) REFERENCES Perfiles (Id)
        ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE INDEX IX_Usuarios_PerfilId ON Usuarios (PerfilId);


-- ============================================================
-- 4. EVENTOS
-- ============================================================
CREATE TABLE Eventos (
    Id          INT             NOT NULL AUTO_INCREMENT,
    Title       LONGTEXT        NOT NULL,
    Description LONGTEXT        NULL,
    CreatedBy   INT             NOT NULL,
    CategoryId  INT             NOT NULL,
    Latitude    DOUBLE          NOT NULL,
    Longitude   DOUBLE          NOT NULL,
    Address     LONGTEXT        NULL,
    Likes       INT             NOT NULL,
    Dislikes    INT             NOT NULL,
    DateFrom    DATETIME(6)     NOT NULL,
    DateTo      DATETIME(6)     NOT NULL,
    IsDeleted   TINYINT(1)      NOT NULL,
    CreatorId   INT             NULL,
    CreatedAt   DATETIME(6)     NULL,
    UpdatedAt   DATETIME(6)     NULL,

    PRIMARY KEY (Id),

    CONSTRAINT FK_Eventos_Categorias_CategoryId
        FOREIGN KEY (CategoryId) REFERENCES Categorias (Id)
        ON DELETE CASCADE,

    CONSTRAINT FK_Eventos_Usuarios_CreatorId
        FOREIGN KEY (CreatorId) REFERENCES Usuarios (Id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE INDEX IX_Eventos_CategoryId ON Eventos (CategoryId);
CREATE INDEX IX_Eventos_CreatorId ON Eventos (CreatorId);


-- ============================================================
-- 5. EVENTO_IMAGES (tabla separada para imágenes del evento)
-- ============================================================
CREATE TABLE EventoImages (
    Id          INT             NOT NULL AUTO_INCREMENT,
    EventoId    INT             NOT NULL,
    Url         LONGTEXT        NOT NULL,
    CreatedAt   DATETIME(6)     NULL,
    UpdatedAt   DATETIME(6)     NULL,

    PRIMARY KEY (Id),

    CONSTRAINT FK_EventoImages_Eventos_EventoId
        FOREIGN KEY (EventoId) REFERENCES Eventos (Id)
        ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE INDEX IX_EventoImages_EventoId ON EventoImages (EventoId);


-- ============================================================
-- 6. EVENTO_VOTES (votos de usuarios a eventos)
-- ============================================================
CREATE TABLE EventoVotes (
    Id          INT             NOT NULL AUTO_INCREMENT,
    EventoId    INT             NOT NULL,
    UsuarioId   INT             NOT NULL,
    Type        INT             NOT NULL,
    CreatedAt   DATETIME(6)     NULL,
    UpdatedAt   DATETIME(6)     NULL,

    PRIMARY KEY (Id),

    CONSTRAINT FK_EventoVotes_Eventos_EventoId
        FOREIGN KEY (EventoId) REFERENCES Eventos (Id)
        ON DELETE CASCADE,

    CONSTRAINT FK_EventoVotes_Usuarios_UsuarioId
        FOREIGN KEY (UsuarioId) REFERENCES Usuarios (Id)
        ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE INDEX IX_EventoVotes_EventoId ON EventoVotes (EventoId);
CREATE INDEX IX_EventoVotes_UsuarioId ON EventoVotes (UsuarioId);
