-- MySQL dump 10.13  Distrib 8.0.44, for Linux (x86_64)
--
-- Host: localhost    Database: bd_ecoraee
-- ------------------------------------------------------
-- Server version	8.0.44

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Current Database: `bd_ecoraee`
--

CREATE DATABASE /*!32312 IF NOT EXISTS*/ `bd_ecoraee` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;

USE `bd_ecoraee`;

--
-- Table structure for table `__EFMigrationsHistory`
--

DROP TABLE IF EXISTS `__EFMigrationsHistory`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `__EFMigrationsHistory` (
  `MigrationId` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `ProductVersion` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  PRIMARY KEY (`MigrationId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `__EFMigrationsHistory`
--

LOCK TABLES `__EFMigrationsHistory` WRITE;
/*!40000 ALTER TABLE `__EFMigrationsHistory` DISABLE KEYS */;
INSERT INTO `__EFMigrationsHistory` VALUES ('20261208042029_InicialEcoRAEE','8.0.13');
/*!40000 ALTER TABLE `__EFMigrationsHistory` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `actividades_sensibilizacion`
--

DROP TABLE IF EXISTS `actividades_sensibilizacion`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `actividades_sensibilizacion` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `CampanaId` int NOT NULL,
  `Titulo` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `Tipo` varchar(40) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `Fecha` date NOT NULL,
  `Lugar` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `Responsable` varchar(120) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `Descripcion` varchar(2000) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci DEFAULT NULL,
  `NumeroAsistentes` int NOT NULL,
  `EvidenciaUrl` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `IX_actividades_sensibilizacion_CampanaId` (`CampanaId`),
  CONSTRAINT `FK_actividades_sensibilizacion_campanas_CampanaId` FOREIGN KEY (`CampanaId`) REFERENCES `campanas` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `actividades_sensibilizacion`
--

LOCK TABLES `actividades_sensibilizacion` WRITE;
/*!40000 ALTER TABLE `actividades_sensibilizacion` DISABLE KEYS */;
INSERT INTO `actividades_sensibilizacion` VALUES (1,1,'Charla: ¿Qué son los RAEE y por qué no van a la basura?','Charla','2026-10-08','Auditorio Larapa','Luis Quispe Huamán','Charla introductoria sobre los riesgos de los RAEE para la salud y el ambiente.',85,'https://drive.google.com/'),(2,1,'Difusión de la campaña en redes sociales','Difusión en redes','2026-10-05','Redes sociales UAC','María Condori Mamani',NULL,1200,'https://drive.google.com/'),(3,2,'Taller de clasificación de residuos electrónicos','Taller','2026-11-14','I.E. de San Jerónimo','José Ccahuana Sutta',NULL,60,'https://drive.google.com/'),(4,2,'Visita guiada y charla a padres de familia','Visita a colegio','2026-11-15','I.E. de San Jerónimo','Rosa Huillca Ttito',NULL,40,NULL);
/*!40000 ALTER TABLE `actividades_sensibilizacion` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `campana_participantes`
--

DROP TABLE IF EXISTS `campana_participantes`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `campana_participantes` (
  `CampanaId` int NOT NULL,
  `ParticipanteId` int NOT NULL,
  `Asistio` tinyint(1) NOT NULL,
  `FechaInscripcion` datetime(6) NOT NULL,
  PRIMARY KEY (`CampanaId`,`ParticipanteId`),
  KEY `IX_campana_participantes_ParticipanteId` (`ParticipanteId`),
  CONSTRAINT `FK_campana_participantes_campanas_CampanaId` FOREIGN KEY (`CampanaId`) REFERENCES `campanas` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_campana_participantes_participantes_ParticipanteId` FOREIGN KEY (`ParticipanteId`) REFERENCES `participantes` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `campana_participantes`
--

LOCK TABLES `campana_participantes` WRITE;
/*!40000 ALTER TABLE `campana_participantes` DISABLE KEYS */;
INSERT INTO `campana_participantes` VALUES (1,1,1,'2026-10-01 00:00:00.000000'),(1,2,1,'2026-10-01 00:00:00.000000'),(1,3,1,'2026-10-01 00:00:00.000000'),(1,4,1,'2026-10-01 00:00:00.000000'),(1,5,1,'2026-10-01 00:00:00.000000'),(1,6,1,'2026-10-01 00:00:00.000000'),(2,2,1,'2026-11-05 00:00:00.000000'),(2,3,1,'2026-11-05 00:00:00.000000'),(2,4,1,'2026-11-05 00:00:00.000000'),(2,6,1,'2026-11-05 00:00:00.000000'),(2,7,1,'2026-11-05 00:00:00.000000'),(2,8,1,'2026-11-05 00:00:00.000000'),(3,1,0,'2026-12-07 00:00:00.000000'),(3,5,0,'2026-12-07 00:00:00.000000');
/*!40000 ALTER TABLE `campana_participantes` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `campanas`
--

DROP TABLE IF EXISTS `campanas`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `campanas` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Nombre` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `Fecha` date NOT NULL,
  `Lugar` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `Responsable` varchar(120) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `Descripcion` varchar(2000) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci DEFAULT NULL,
  `Estado` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `MetaKg` decimal(10,2) NOT NULL,
  `FechaRegistro` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `campanas`
--

LOCK TABLES `campanas` WRITE;
/*!40000 ALTER TABLE `campanas` DISABLE KEYS */;
INSERT INTO `campanas` VALUES (1,'Reciclatón RAEE UAC 2026-II','2026-10-10','Campus Larapa - Explanada principal','Docente Responsable RSU','Campaña de acopio de residuos de aparatos eléctricos y electrónicos dirigida a la comunidad universitaria.','Finalizada',300.00,'2026-12-07 23:28:34.193178'),(2,'Sensibilización RAEE en colegios de San Jerónimo','2026-11-14','I.E. de San Jerónimo - Cusco','Docente Responsable RSU','Charlas y talleres sobre el manejo responsable de RAEE para estudiantes de secundaria y padres de familia.','Finalizada',150.00,'2026-12-07 23:28:34.193247'),(3,'Punto Verde Electrónico - Plaza de Armas','2026-12-12','Plaza de Armas del Cusco','Comisión RSU','Instalación de un punto de acopio temporal de RAEE abierto a la ciudadanía.','Programada',400.00,'2026-12-07 23:28:34.193248');
/*!40000 ALTER TABLE `campanas` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `materiales_educativos`
--

DROP TABLE IF EXISTS `materiales_educativos`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `materiales_educativos` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Titulo` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `Tipo` varchar(30) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `Descripcion` varchar(1000) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci DEFAULT NULL,
  `Url` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `FechaPublicacion` date NOT NULL,
  `Publicado` tinyint(1) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `materiales_educativos`
--

LOCK TABLES `materiales_educativos` WRITE;
/*!40000 ALTER TABLE `materiales_educativos` DISABLE KEYS */;
INSERT INTO `materiales_educativos` VALUES (1,'¿Qué son los RAEE?','Video','Video introductorio sobre los residuos de aparatos eléctricos y electrónicos (enlace de ejemplo).','https://www.youtube.com/results?search_query=residuos+de+aparatos+electricos+y+electronicos','2026-09-20',1),(2,'Infografía: separa tus RAEE en casa','Infografía','Pasos para separar y almacenar los RAEE antes de entregarlos (enlace de ejemplo).','https://drive.google.com/','2026-09-25',1),(3,'Guía de manejo responsable de RAEE','Documento PDF','Documento con recomendaciones para la entrega de RAEE a operadores autorizados (enlace de ejemplo).','https://drive.google.com/','2026-10-01',1),(4,'UAC recolectó más de 250 kg de RAEE','Noticia','Resultados de la Reciclatón RAEE UAC 2026-II (enlace de ejemplo).','https://www.uandina.edu.pe/','2026-10-15',1);
/*!40000 ALTER TABLE `materiales_educativos` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `participantes`
--

DROP TABLE IF EXISTS `participantes`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `participantes` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Nombres` varchar(80) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `Apellidos` varchar(80) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `Documento` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `Tipo` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `Correo` varchar(120) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci DEFAULT NULL,
  `Telefono` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci DEFAULT NULL,
  `Procedencia` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci DEFAULT NULL,
  `FechaRegistro` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `IX_participantes_Documento` (`Documento`)
) ENGINE=InnoDB AUTO_INCREMENT=9 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `participantes`
--

LOCK TABLES `participantes` WRITE;
/*!40000 ALTER TABLE `participantes` DISABLE KEYS */;
INSERT INTO `participantes` VALUES (1,'Luis','Quispe Huamán','74125896','Estudiante','lquispe@uandina.edu.pe',NULL,'Ingeniería de Sistemas','2026-12-07 23:28:34.209765'),(2,'María','Condori Mamani','73214569','Estudiante','mcondori@uandina.edu.pe',NULL,'Ingeniería de Sistemas','2026-12-07 23:28:34.209848'),(3,'José','Ccahuana Sutta','72589631','Estudiante',NULL,NULL,'Ingeniería Ambiental','2026-12-07 23:28:34.209853'),(4,'Rosa','Huillca Ttito','71478523','Estudiante',NULL,NULL,'Ingeniería de Sistemas','2026-12-07 23:28:34.209853'),(5,'Carlos','Pumacahua Rojas','41256398','Docente',NULL,NULL,'Escuela Profesional de Ingeniería de Sistemas','2026-12-07 23:28:34.209853'),(6,'Ana','Villafuerte Cusi','23987456','Beneficiario',NULL,'984123456','San Jerónimo','2026-12-07 23:28:34.209854'),(7,'Pedro','Choque Apaza','24785123','Beneficiario',NULL,NULL,'Wanchaq','2026-12-07 23:28:34.209860'),(8,'Lucía','Ayma Tupa','45896321','Beneficiario',NULL,NULL,'San Sebastián','2026-12-07 23:28:34.209860');
/*!40000 ALTER TABLE `participantes` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `recolecciones`
--

DROP TABLE IF EXISTS `recolecciones`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `recolecciones` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `CampanaId` int DEFAULT NULL,
  `TipoResiduo` varchar(60) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `Cantidad` int NOT NULL,
  `PesoKg` decimal(10,2) NOT NULL,
  `Lugar` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `Fecha` date NOT NULL,
  `Observaciones` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci DEFAULT NULL,
  `RegistradoPor` varchar(120) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `IX_recolecciones_CampanaId` (`CampanaId`),
  CONSTRAINT `FK_recolecciones_campanas_CampanaId` FOREIGN KEY (`CampanaId`) REFERENCES `campanas` (`Id`) ON DELETE SET NULL
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `recolecciones`
--

LOCK TABLES `recolecciones` WRITE;
/*!40000 ALTER TABLE `recolecciones` DISABLE KEYS */;
INSERT INTO `recolecciones` VALUES (1,1,'Computadoras y laptops',12,96.50,'Campus Larapa','2026-10-10',NULL,'Estudiante Voluntario'),(2,1,'Monitores y televisores',7,84.00,'Campus Larapa','2026-10-10',NULL,'Estudiante Voluntario'),(3,1,'Celulares y tablets',45,9.20,'Campus Larapa','2026-10-10',NULL,'Estudiante Voluntario'),(4,1,'Cables y cargadores',80,18.40,'Campus Larapa','2026-10-10',NULL,'Estudiante Voluntario'),(5,1,'Impresoras y periféricos',9,41.30,'Campus Larapa','2026-10-10',NULL,'Estudiante Voluntario'),(6,2,'Pilas y baterías',320,14.80,'I.E. de San Jerónimo','2026-11-14',NULL,'Docente Responsable RSU'),(7,2,'Pequeños electrodomésticos',18,52.60,'I.E. de San Jerónimo','2026-11-14',NULL,'Docente Responsable RSU'),(8,2,'Celulares y tablets',22,4.10,'I.E. de San Jerónimo','2026-11-14',NULL,'Docente Responsable RSU');
/*!40000 ALTER TABLE `recolecciones` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `usuarios`
--

DROP TABLE IF EXISTS `usuarios`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `usuarios` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `NombreCompleto` varchar(120) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `Correo` varchar(120) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `PasswordHash` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `Rol` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `Activo` tinyint(1) NOT NULL,
  `FechaRegistro` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `IX_usuarios_Correo` (`Correo`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `usuarios`
--

LOCK TABLES `usuarios` WRITE;
/*!40000 ALTER TABLE `usuarios` DISABLE KEYS */;
INSERT INTO `usuarios` VALUES (1,'Comisión RSU - Administrador','admin@uandina.edu.pe','$2a$11$1ApJqtTFoiq39AQ0I0XLIeHdmStKitNXJjx4RKkPH28/pPUe/jXNm','Administrador',1,'2026-12-07 23:28:33.526184'),(2,'Docente Responsable RSU','docente@uandina.edu.pe','$2a$11$FjHhWtAkr2HUEdPw3JurXudGhY2yaaRYbYCRREG6grGd.vYhb83Wm','Docente',1,'2026-12-07 23:28:33.757273'),(3,'Estudiante Voluntario','estudiante@uandina.edu.pe','$2a$11$FKYbiqy9R36rnSJ0oaAhCuqQCLRW7ENfMgV5GddnQjOtafd4WEWJ2','Estudiante',1,'2026-12-07 23:28:33.938187');
/*!40000 ALTER TABLE `usuarios` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping routines for database 'bd_ecoraee'
--
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-07 23:30:15
