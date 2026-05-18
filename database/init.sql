-- ============================================================
-- Event Management API — Esquema de Base de Datos MySQL
-- Generado: 2026-05-18
-- Motor: InnoDB | Charset: utf8mb4 | Collation: utf8mb4_unicode_ci
-- ============================================================

-- Crear la base de datos si no existe
CREATE DATABASE IF NOT EXISTS event_management_db
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE event_management_db;

-- ============================================================
-- 1. PERFILES
-- ============================================================
CREATE TABLE perfiles (
    id          VARCHAR(36)     NOT NULL,
    nombre      VARCHAR(255)    NOT NULL,
    created_at  DATETIME        NULL,
    updated_at  DATETIME        NULL,

    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Índice para búsquedas por nombre de perfil
CREATE INDEX idx_perfiles_nombre ON perfiles (nombre);


-- ============================================================
-- 2. USUARIOS
-- ============================================================
CREATE TABLE usuarios (
    id          VARCHAR(36)     NOT NULL,
    nombre      VARCHAR(255)    NOT NULL,
    email       VARCHAR(255)    NOT NULL,
    password    VARCHAR(255)    NOT NULL,
    id_perfil   VARCHAR(36)     NOT NULL,
    activo      TINYINT(1)      NOT NULL DEFAULT 1,
    is_like     TINYINT(1)      NOT NULL DEFAULT 0,
    give_like   TINYINT(1)      NOT NULL DEFAULT 0,
    created_at  DATETIME        NULL,
    updated_at  DATETIME        NULL,

    PRIMARY KEY (id),
    UNIQUE KEY uq_usuarios_email (email),

    CONSTRAINT fk_usuarios_perfil
        FOREIGN KEY (id_perfil) REFERENCES perfiles (id)
        ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Índices para búsquedas frecuentes
CREATE INDEX idx_usuarios_email    ON usuarios (email);
CREATE INDEX idx_usuarios_perfil   ON usuarios (id_perfil);
CREATE INDEX idx_usuarios_activo   ON usuarios (activo);


-- ============================================================
-- 3. CATEGORIAS
-- ============================================================
CREATE TABLE categorias (
    id          VARCHAR(36)     NOT NULL,
    nombre      VARCHAR(255)    NOT NULL,
    is_deleted  TINYINT(1)      NOT NULL DEFAULT 0,
    created_at  DATETIME        NULL,
    updated_at  DATETIME        NULL,

    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Índices
CREATE INDEX idx_categorias_nombre     ON categorias (nombre);
CREATE INDEX idx_categorias_is_deleted ON categorias (is_deleted);


-- ============================================================
-- 4. EVENTOS
-- ============================================================
CREATE TABLE eventos (
    id          VARCHAR(36)     NOT NULL,
    title       VARCHAR(255)    NOT NULL,
    description TEXT            NULL,
    created_by  VARCHAR(36)     NOT NULL,
    category_id VARCHAR(36)     NOT NULL,
    latitude    DOUBLE          NOT NULL,
    longitude   DOUBLE          NOT NULL,
    address     TEXT            NULL,
    likes       INT             NOT NULL DEFAULT 0,
    dislikes    INT             NOT NULL DEFAULT 0,
    date_from   DATETIME        NOT NULL,
    date_to     DATETIME        NOT NULL,
    is_deleted  TINYINT(1)      NOT NULL DEFAULT 0,
    created_at  DATETIME        NULL,
    updated_at  DATETIME        NULL,

    PRIMARY KEY (id),

    CONSTRAINT fk_eventos_created_by
        FOREIGN KEY (created_by) REFERENCES usuarios (id)
        ON DELETE RESTRICT ON UPDATE CASCADE,

    CONSTRAINT fk_eventos_category
        FOREIGN KEY (category_id) REFERENCES categorias (id)
        ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Índices para búsquedas y JOINs frecuentes
CREATE INDEX idx_eventos_created_by  ON eventos (created_by);
CREATE INDEX idx_eventos_category_id ON eventos (category_id);
CREATE INDEX idx_eventos_date_from   ON eventos (date_from);
CREATE INDEX idx_eventos_date_to     ON eventos (date_to);
CREATE INDEX idx_eventos_is_deleted  ON eventos (is_deleted);
CREATE INDEX idx_eventos_location    ON eventos (latitude, longitude);


-- ============================================================
-- 5. EVENTO_IMAGES (tabla separada para imágenes del evento)
-- ============================================================
CREATE TABLE evento_images (
    id          VARCHAR(36)     NOT NULL,
    evento_id   VARCHAR(36)     NOT NULL,
    url         TEXT            NOT NULL,
    created_at  DATETIME        NULL,

    PRIMARY KEY (id),

    CONSTRAINT fk_evento_images_evento
        FOREIGN KEY (evento_id) REFERENCES eventos (id)
        ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Índice para JOINs por evento
CREATE INDEX idx_evento_images_evento_id ON evento_images (evento_id);


-- ============================================================
-- 6. EVENTO_VOTES (votos de usuarios a eventos)
-- ============================================================
CREATE TABLE evento_votes (
    id          VARCHAR(100)    NOT NULL COMMENT 'Compuesto: {eventoId}_{usuarioId}',
    evento_id   VARCHAR(36)     NOT NULL,
    usuario_id  VARCHAR(36)     NOT NULL,
    type        ENUM('like','dislike') NOT NULL,
    created_at  DATETIME        NULL,
    updated_at  DATETIME        NULL,

    PRIMARY KEY (id),
    UNIQUE KEY uq_voto (evento_id, usuario_id),

    CONSTRAINT fk_evento_votes_evento
        FOREIGN KEY (evento_id) REFERENCES eventos (id)
        ON DELETE RESTRICT ON UPDATE CASCADE,

    CONSTRAINT fk_evento_votes_usuario
        FOREIGN KEY (usuario_id) REFERENCES usuarios (id)
        ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Índices para JOINs y búsquedas frecuentes
CREATE INDEX idx_evento_votes_evento_id  ON evento_votes (evento_id);
CREATE INDEX idx_evento_votes_usuario_id ON evento_votes (usuario_id);
CREATE INDEX idx_evento_votes_type       ON evento_votes (type);
