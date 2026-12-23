CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) NOT NULL,
    `ProductVersion` varchar(32) NOT NULL,
    PRIMARY KEY (`MigrationId`)
);

START TRANSACTION;
CREATE TABLE `Categorias` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Nombre` varchar(150) NOT NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `CreatedAt` datetime(6) NULL,
    `UpdatedAt` datetime(6) NULL,
    PRIMARY KEY (`Id`)
);

CREATE TABLE `Perfiles` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Nombre` varchar(150) NOT NULL,
    `CreatedAt` datetime(6) NULL,
    `UpdatedAt` datetime(6) NULL,
    PRIMARY KEY (`Id`)
);

CREATE TABLE `Usuarios` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Nombre` varchar(200) NOT NULL,
    `Email` varchar(320) NOT NULL,
    `Password` varchar(500) NOT NULL,
    `IdPerfil` int NOT NULL,
    `Activo` tinyint(1) NOT NULL DEFAULT TRUE,
    `IsLike` tinyint(1) NOT NULL DEFAULT TRUE,
    `GiveLike` tinyint(1) NOT NULL DEFAULT TRUE,
    `CreatedAt` datetime(6) NULL,
    `UpdatedAt` datetime(6) NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Usuarios_Perfiles_IdPerfil` FOREIGN KEY (`IdPerfil`) REFERENCES `Perfiles` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `Eventos` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Title` varchar(200) NOT NULL,
    `Description` varchar(4000) NULL,
    `CreatedBy` int NOT NULL,
    `CategoryId` int NOT NULL,
    `Latitude` double NOT NULL,
    `Longitude` double NOT NULL,
    `Address` varchar(500) NULL,
    `Likes` int NOT NULL DEFAULT 0,
    `Dislikes` int NOT NULL DEFAULT 0,
    `DateFrom` datetime(6) NOT NULL,
    `DateTo` datetime(6) NOT NULL,
    `IsDeleted` tinyint(1) NOT NULL DEFAULT FALSE,
    `CreatedAt` datetime(6) NULL,
    `UpdatedAt` datetime(6) NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Eventos_Categorias_CategoryId` FOREIGN KEY (`CategoryId`) REFERENCES `Categorias` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Eventos_Usuarios_CreatedBy` FOREIGN KEY (`CreatedBy`) REFERENCES `Usuarios` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `EventoImages` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `EventoId` int NOT NULL,
    `Url` varchar(1024) NOT NULL,
    `MediaKind` varchar(16) NOT NULL DEFAULT 'image',
    `CreatedAt` datetime(6) NULL,
    `UpdatedAt` datetime(6) NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_EventoImages_Eventos_EventoId` FOREIGN KEY (`EventoId`) REFERENCES `Eventos` (`Id`) ON DELETE CASCADE
);

CREATE TABLE `EventoVotes` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `EventoId` int NOT NULL,
    `UsuarioId` int NOT NULL,
    `Type` int NOT NULL,
    `CreatedAt` datetime(6) NULL,
    `UpdatedAt` datetime(6) NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_EventoVotes_Eventos_EventoId` FOREIGN KEY (`EventoId`) REFERENCES `Eventos` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_EventoVotes_Usuarios_UsuarioId` FOREIGN KEY (`UsuarioId`) REFERENCES `Usuarios` (`Id`) ON DELETE RESTRICT
);

INSERT INTO `Perfiles` (`Id`, `CreatedAt`, `Nombre`, `UpdatedAt`)
VALUES (1, NULL, 'Usuario', NULL);
SELECT ROW_COUNT();

INSERT INTO `Perfiles` (`Id`, `CreatedAt`, `Nombre`, `UpdatedAt`)
VALUES (2, NULL, 'Admin', NULL);
SELECT ROW_COUNT();


CREATE UNIQUE INDEX `IX_Categorias_Nombre` ON `Categorias` (`Nombre`);

CREATE INDEX `IX_EventoImages_EventoId` ON `EventoImages` (`EventoId`);

CREATE INDEX `IX_Eventos_CategoryId` ON `Eventos` (`CategoryId`);

CREATE INDEX `IX_Eventos_CreatedBy` ON `Eventos` (`CreatedBy`);

CREATE UNIQUE INDEX `IX_EventoVotes_EventoId_UsuarioId` ON `EventoVotes` (`EventoId`, `UsuarioId`);

CREATE INDEX `IX_EventoVotes_UsuarioId` ON `EventoVotes` (`UsuarioId`);

CREATE UNIQUE INDEX `IX_Perfiles_Nombre` ON `Perfiles` (`Nombre`);

CREATE UNIQUE INDEX `IX_Usuarios_Email` ON `Usuarios` (`Email`);

CREATE INDEX `IX_Usuarios_IdPerfil` ON `Usuarios` (`IdPerfil`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261221190819_InitialCreate', '10.0.12');

COMMIT;

