-- OBSOLETO: este esquema histórico no coincide con el modelo actual.
-- Use database/schema.sql generado desde las migraciones EF revisadas.

ALTER DATABASE CHARACTER SET utf8mb4;


CREATE TABLE `Categorias` (
    `Id` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Nombre` longtext CHARACTER SET utf8mb4 NOT NULL,
    `IsDeleted` tinyint(1) NOT NULL,
    `CreatedAt` datetime(6) NULL,
    `UpdatedAt` datetime(6) NULL,
    CONSTRAINT `PK_Categorias` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;


CREATE TABLE `Perfiles` (
    `Id` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Nombre` longtext CHARACTER SET utf8mb4 NOT NULL,
    `CreatedAt` datetime(6) NULL,
    `UpdatedAt` datetime(6) NULL,
    CONSTRAINT `PK_Perfiles` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;


CREATE TABLE `Usuarios` (
    `Id` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Nombre` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Email` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Password` longtext CHARACTER SET utf8mb4 NOT NULL,
    `IdPerfil` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Activo` tinyint(1) NOT NULL,
    `IsLike` tinyint(1) NOT NULL,
    `GiveLike` tinyint(1) NOT NULL,
    `PerfilId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `CreatedAt` datetime(6) NULL,
    `UpdatedAt` datetime(6) NULL,
    CONSTRAINT `PK_Usuarios` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Usuarios_Perfiles_PerfilId` FOREIGN KEY (`PerfilId`) REFERENCES `Perfiles` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;


CREATE TABLE `Eventos` (
    `Id` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Title` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Description` longtext CHARACTER SET utf8mb4 NULL,
    `CreatedBy` longtext CHARACTER SET utf8mb4 NOT NULL,
    `CategoryId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Latitude` double NOT NULL,
    `Longitude` double NOT NULL,
    `Address` longtext CHARACTER SET utf8mb4 NULL,
    `Likes` int NOT NULL,
    `Dislikes` int NOT NULL,
    `DateFrom` datetime(6) NOT NULL,
    `DateTo` datetime(6) NOT NULL,
    `IsDeleted` tinyint(1) NOT NULL,
    `CreatorId` varchar(255) CHARACTER SET utf8mb4 NULL,
    `CreatedAt` datetime(6) NULL,
    `UpdatedAt` datetime(6) NULL,
    CONSTRAINT `PK_Eventos` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Eventos_Categorias_CategoryId` FOREIGN KEY (`CategoryId`) REFERENCES `Categorias` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_Eventos_Usuarios_CreatorId` FOREIGN KEY (`CreatorId`) REFERENCES `Usuarios` (`Id`)
) CHARACTER SET=utf8mb4;


CREATE TABLE `EventoImages` (
    `Id` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `EventoId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Url` longtext CHARACTER SET utf8mb4 NOT NULL,
    `CreatedAt` datetime(6) NULL,
    `UpdatedAt` datetime(6) NULL,
    CONSTRAINT `PK_EventoImages` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_EventoImages_Eventos_EventoId` FOREIGN KEY (`EventoId`) REFERENCES `Eventos` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;


CREATE TABLE `EventoVotes` (
    `Id` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `EventoId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `UsuarioId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Type` int NOT NULL,
    `CreatedAt` datetime(6) NULL,
    `UpdatedAt` datetime(6) NULL,
    CONSTRAINT `PK_EventoVotes` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_EventoVotes_Eventos_EventoId` FOREIGN KEY (`EventoId`) REFERENCES `Eventos` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_EventoVotes_Usuarios_UsuarioId` FOREIGN KEY (`UsuarioId`) REFERENCES `Usuarios` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;


CREATE INDEX `IX_EventoImages_EventoId` ON `EventoImages` (`EventoId`);


CREATE INDEX `IX_Eventos_CategoryId` ON `Eventos` (`CategoryId`);


CREATE INDEX `IX_Eventos_CreatorId` ON `Eventos` (`CreatorId`);


CREATE INDEX `IX_EventoVotes_EventoId` ON `EventoVotes` (`EventoId`);


CREATE INDEX `IX_EventoVotes_UsuarioId` ON `EventoVotes` (`UsuarioId`);


CREATE INDEX `IX_Usuarios_PerfilId` ON `Usuarios` (`PerfilId`);

