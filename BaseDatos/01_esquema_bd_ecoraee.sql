CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261208042029_InicialEcoRAEE') THEN

    ALTER DATABASE CHARACTER SET utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261208042029_InicialEcoRAEE') THEN

    CREATE TABLE `campanas` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `Nombre` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
        `Fecha` date NOT NULL,
        `Lugar` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
        `Responsable` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
        `Descripcion` varchar(2000) CHARACTER SET utf8mb4 NULL,
        `Estado` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
        `MetaKg` decimal(10,2) NOT NULL,
        `FechaRegistro` datetime(6) NOT NULL,
        CONSTRAINT `PK_campanas` PRIMARY KEY (`Id`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261208042029_InicialEcoRAEE') THEN

    CREATE TABLE `materiales_educativos` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `Titulo` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
        `Tipo` varchar(30) CHARACTER SET utf8mb4 NOT NULL,
        `Descripcion` varchar(1000) CHARACTER SET utf8mb4 NULL,
        `Url` varchar(500) CHARACTER SET utf8mb4 NOT NULL,
        `FechaPublicacion` date NOT NULL,
        `Publicado` tinyint(1) NOT NULL,
        CONSTRAINT `PK_materiales_educativos` PRIMARY KEY (`Id`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261208042029_InicialEcoRAEE') THEN

    CREATE TABLE `participantes` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `Nombres` varchar(80) CHARACTER SET utf8mb4 NOT NULL,
        `Apellidos` varchar(80) CHARACTER SET utf8mb4 NOT NULL,
        `Documento` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
        `Tipo` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
        `Correo` varchar(120) CHARACTER SET utf8mb4 NULL,
        `Telefono` varchar(20) CHARACTER SET utf8mb4 NULL,
        `Procedencia` varchar(150) CHARACTER SET utf8mb4 NULL,
        `FechaRegistro` datetime(6) NOT NULL,
        CONSTRAINT `PK_participantes` PRIMARY KEY (`Id`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261208042029_InicialEcoRAEE') THEN

    CREATE TABLE `usuarios` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `NombreCompleto` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
        `Correo` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
        `PasswordHash` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `Rol` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
        `Activo` tinyint(1) NOT NULL,
        `FechaRegistro` datetime(6) NOT NULL,
        CONSTRAINT `PK_usuarios` PRIMARY KEY (`Id`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261208042029_InicialEcoRAEE') THEN

    CREATE TABLE `actividades_sensibilizacion` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `CampanaId` int NOT NULL,
        `Titulo` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
        `Tipo` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
        `Fecha` date NOT NULL,
        `Lugar` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
        `Responsable` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
        `Descripcion` varchar(2000) CHARACTER SET utf8mb4 NULL,
        `NumeroAsistentes` int NOT NULL,
        `EvidenciaUrl` varchar(500) CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_actividades_sensibilizacion` PRIMARY KEY (`Id`),
        CONSTRAINT `FK_actividades_sensibilizacion_campanas_CampanaId` FOREIGN KEY (`CampanaId`) REFERENCES `campanas` (`Id`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261208042029_InicialEcoRAEE') THEN

    CREATE TABLE `recolecciones` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `CampanaId` int NULL,
        `TipoResiduo` varchar(60) CHARACTER SET utf8mb4 NOT NULL,
        `Cantidad` int NOT NULL,
        `PesoKg` decimal(10,2) NOT NULL,
        `Lugar` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
        `Fecha` date NOT NULL,
        `Observaciones` varchar(500) CHARACTER SET utf8mb4 NULL,
        `RegistradoPor` varchar(120) CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_recolecciones` PRIMARY KEY (`Id`),
        CONSTRAINT `FK_recolecciones_campanas_CampanaId` FOREIGN KEY (`CampanaId`) REFERENCES `campanas` (`Id`) ON DELETE SET NULL
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261208042029_InicialEcoRAEE') THEN

    CREATE TABLE `campana_participantes` (
        `CampanaId` int NOT NULL,
        `ParticipanteId` int NOT NULL,
        `Asistio` tinyint(1) NOT NULL,
        `FechaInscripcion` datetime(6) NOT NULL,
        CONSTRAINT `PK_campana_participantes` PRIMARY KEY (`CampanaId`, `ParticipanteId`),
        CONSTRAINT `FK_campana_participantes_campanas_CampanaId` FOREIGN KEY (`CampanaId`) REFERENCES `campanas` (`Id`) ON DELETE CASCADE,
        CONSTRAINT `FK_campana_participantes_participantes_ParticipanteId` FOREIGN KEY (`ParticipanteId`) REFERENCES `participantes` (`Id`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261208042029_InicialEcoRAEE') THEN

    CREATE INDEX `IX_actividades_sensibilizacion_CampanaId` ON `actividades_sensibilizacion` (`CampanaId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261208042029_InicialEcoRAEE') THEN

    CREATE INDEX `IX_campana_participantes_ParticipanteId` ON `campana_participantes` (`ParticipanteId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261208042029_InicialEcoRAEE') THEN

    CREATE UNIQUE INDEX `IX_participantes_Documento` ON `participantes` (`Documento`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261208042029_InicialEcoRAEE') THEN

    CREATE INDEX `IX_recolecciones_CampanaId` ON `recolecciones` (`CampanaId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261208042029_InicialEcoRAEE') THEN

    CREATE UNIQUE INDEX `IX_usuarios_Correo` ON `usuarios` (`Correo`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261208042029_InicialEcoRAEE') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261208042029_InicialEcoRAEE', '8.0.13');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

COMMIT;

