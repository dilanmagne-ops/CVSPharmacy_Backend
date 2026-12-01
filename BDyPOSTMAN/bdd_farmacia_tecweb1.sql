-- MySQL dump 10.13  Distrib 8.0.44, for Win64 (x86_64)
--
-- Host: localhost    Database: bdd_farmacia_tecweb1
-- ------------------------------------------------------
-- Server version	8.0.44

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `detalle_orden_compra`
--

DROP TABLE IF EXISTS `detalle_orden_compra`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `detalle_orden_compra` (
  `id` int NOT NULL AUTO_INCREMENT,
  `orden_id` int NOT NULL,
  `producto_id` int NOT NULL,
  `cantidad_solicitada` int NOT NULL,
  `precio_unitario` decimal(10,2) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_detalle_orden_compra_orden_producto` (`orden_id`,`producto_id`),
  KEY `ix_detalle_orden_compra_producto_id` (`producto_id`),
  CONSTRAINT `fk_detalle_orden_compra_orden` FOREIGN KEY (`orden_id`) REFERENCES `ordenes_compra` (`id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_detalle_orden_compra_producto` FOREIGN KEY (`producto_id`) REFERENCES `productos` (`id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `chk_detalle_orden_compra_cantidad` CHECK ((`cantidad_solicitada` > 0)),
  CONSTRAINT `chk_detalle_orden_compra_precio` CHECK ((`precio_unitario` >= 0))
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `detalle_orden_compra`
--

LOCK TABLES `detalle_orden_compra` WRITE;
/*!40000 ALTER TABLE `detalle_orden_compra` DISABLE KEYS */;
INSERT INTO `detalle_orden_compra` VALUES (1,1,1,30,10.00),(2,2,1,50,12.50),(3,3,1,12,1.60);
/*!40000 ALTER TABLE `detalle_orden_compra` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `detalle_salida`
--

DROP TABLE IF EXISTS `detalle_salida`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `detalle_salida` (
  `id` int NOT NULL AUTO_INCREMENT,
  `salida_id` int NOT NULL,
  `lote_id` int NOT NULL,
  `cantidad` int NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_detalle_salida_salida_lote` (`salida_id`,`lote_id`),
  KEY `ix_detalle_salida_lote_id` (`lote_id`),
  CONSTRAINT `fk_detalle_salida_lotes` FOREIGN KEY (`lote_id`) REFERENCES `lotes` (`id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_detalle_salida_salidas_inventario` FOREIGN KEY (`salida_id`) REFERENCES `salidas_inventario` (`id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `chk_detalle_salida_cantidad` CHECK ((`cantidad` > 0))
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `detalle_salida`
--

LOCK TABLES `detalle_salida` WRITE;
/*!40000 ALTER TABLE `detalle_salida` DISABLE KEYS */;
INSERT INTO `detalle_salida` VALUES (1,5,1,3);
/*!40000 ALTER TABLE `detalle_salida` ENABLE KEYS */;
UNLOCK TABLES;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'NO_AUTO_VALUE_ON_ZERO' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `trg_detalle_salida_bi` BEFORE INSERT ON `detalle_salida` FOR EACH ROW BEGIN
  DECLARE v_disponible INT;

  SELECT `cantidad_disponible` INTO v_disponible
    FROM `lotes`
   WHERE `id` = NEW.`lote_id`
   FOR UPDATE;

  IF v_disponible IS NULL THEN
    SIGNAL SQLSTATE '45000'
      SET MESSAGE_TEXT = 'lote_id no existe';
  END IF;

  IF NEW.`cantidad` > v_disponible THEN
    SIGNAL SQLSTATE '45000'
      SET MESSAGE_TEXT = 'La cantidad supera el stock disponible del lote';
  END IF;

  UPDATE `lotes`
     SET `cantidad_disponible` = `cantidad_disponible` - NEW.`cantidad`
   WHERE `id` = NEW.`lote_id`;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'NO_AUTO_VALUE_ON_ZERO' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `trg_detalle_salida_ad` AFTER DELETE ON `detalle_salida` FOR EACH ROW BEGIN
  UPDATE `lotes`
     SET `cantidad_disponible` = LEAST(`cantidad_recibida`, `cantidad_disponible` + OLD.`cantidad`)
   WHERE `id` = OLD.`lote_id`;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;

--
-- Table structure for table `lotes`
--

DROP TABLE IF EXISTS `lotes`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `lotes` (
  `id` int NOT NULL AUTO_INCREMENT,
  `recepcion_id` int NOT NULL,
  `detalle_orden_id` int NOT NULL,
  `producto_id` int NOT NULL,
  `numero_lote` varchar(40) NOT NULL,
  `fecha_vencimiento` date NOT NULL,
  `cantidad_recibida` int NOT NULL,
  `cantidad_disponible` int NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_lotes_producto_numero` (`producto_id`,`numero_lote`),
  KEY `ix_lotes_recepcion_id` (`recepcion_id`),
  KEY `ix_lotes_detalle_orden_id` (`detalle_orden_id`),
  KEY `ix_lotes_producto_vencimiento` (`producto_id`,`fecha_vencimiento`),
  CONSTRAINT `fk_lotes_detalle_orden` FOREIGN KEY (`detalle_orden_id`) REFERENCES `detalle_orden_compra` (`id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_lotes_productos` FOREIGN KEY (`producto_id`) REFERENCES `productos` (`id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_lotes_recepciones` FOREIGN KEY (`recepcion_id`) REFERENCES `recepciones` (`id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `chk_lotes_cantidad_disponible` CHECK (((`cantidad_disponible` >= 0) and (`cantidad_disponible` <= `cantidad_recibida`))),
  CONSTRAINT `chk_lotes_cantidad_recibida` CHECK ((`cantidad_recibida` > 0))
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `lotes`
--

LOCK TABLES `lotes` WRITE;
/*!40000 ALTER TABLE `lotes` DISABLE KEYS */;
INSERT INTO `lotes` VALUES (1,1,3,1,'ANEXO-A','2028-06-30',5,2),(2,2,3,1,'ANEXO-B','2028-06-30',7,7);
/*!40000 ALTER TABLE `lotes` ENABLE KEYS */;
UNLOCK TABLES;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'NO_AUTO_VALUE_ON_ZERO' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `trg_lotes_bi` BEFORE INSERT ON `lotes` FOR EACH ROW BEGIN
  DECLARE v_producto_detalle INT;
  DECLARE v_orden_detalle INT;
  DECLARE v_orden_recepcion INT;

  SELECT `producto_id`, `orden_id`
    INTO v_producto_detalle, v_orden_detalle
    FROM `detalle_orden_compra`
   WHERE `id` = NEW.`detalle_orden_id`;

  IF v_producto_detalle IS NULL THEN
    SIGNAL SQLSTATE '45000'
      SET MESSAGE_TEXT = 'detalle_orden_id no existe';
  END IF;

  IF NEW.`producto_id` <> v_producto_detalle THEN
    SIGNAL SQLSTATE '45000'
      SET MESSAGE_TEXT = 'producto_id debe coincidir con la línea de orden';
  END IF;

  SELECT `orden_id` INTO v_orden_recepcion
    FROM `recepciones`
   WHERE `id` = NEW.`recepcion_id`;

  IF v_orden_recepcion IS NULL THEN
    SIGNAL SQLSTATE '45000'
      SET MESSAGE_TEXT = 'recepcion_id no existe';
  END IF;

  IF v_orden_recepcion <> v_orden_detalle THEN
    SIGNAL SQLSTATE '45000'
      SET MESSAGE_TEXT = 'La recepción no pertenece a la orden de la línea indicada';
  END IF;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'NO_AUTO_VALUE_ON_ZERO' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `trg_lotes_bu` BEFORE UPDATE ON `lotes` FOR EACH ROW BEGIN
  DECLARE v_producto_detalle INT;
  DECLARE v_orden_detalle INT;
  DECLARE v_orden_recepcion INT;

  SELECT `producto_id`, `orden_id`
    INTO v_producto_detalle, v_orden_detalle
    FROM `detalle_orden_compra`
   WHERE `id` = NEW.`detalle_orden_id`;

  IF v_producto_detalle IS NULL THEN
    SIGNAL SQLSTATE '45000'
      SET MESSAGE_TEXT = 'detalle_orden_id no existe';
  END IF;

  IF NEW.`producto_id` <> v_producto_detalle THEN
    SIGNAL SQLSTATE '45000'
      SET MESSAGE_TEXT = 'producto_id debe coincidir con la línea de orden';
  END IF;

  SELECT `orden_id` INTO v_orden_recepcion
    FROM `recepciones`
   WHERE `id` = NEW.`recepcion_id`;

  IF v_orden_recepcion <> v_orden_detalle THEN
    SIGNAL SQLSTATE '45000'
      SET MESSAGE_TEXT = 'La recepción no pertenece a la orden de la línea indicada';
  END IF;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;

--
-- Table structure for table `ordenes_compra`
--

DROP TABLE IF EXISTS `ordenes_compra`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `ordenes_compra` (
  `id` int NOT NULL AUTO_INCREMENT,
  `numero` varchar(20) NOT NULL,
  `proveedor_id` int NOT NULL,
  `creado_por` int NOT NULL,
  `estado` varchar(20) NOT NULL DEFAULT 'Borrador',
  `fecha_creacion` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `fecha_emision` datetime DEFAULT NULL,
  `observaciones` varchar(255) DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_ordenes_compra_numero` (`numero`),
  KEY `ix_ordenes_compra_proveedor_id` (`proveedor_id`),
  KEY `ix_ordenes_compra_creado_por` (`creado_por`),
  CONSTRAINT `fk_ordenes_compra_proveedores` FOREIGN KEY (`proveedor_id`) REFERENCES `proveedores` (`id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_ordenes_compra_usuarios` FOREIGN KEY (`creado_por`) REFERENCES `usuarios` (`id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `chk_ordenes_compra_estado` CHECK ((`estado` in (_utf8mb4'Borrador',_utf8mb4'Emitida',_utf8mb4'Recibida parcial',_utf8mb4'Recibida',_utf8mb4'Cancelada')))
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `ordenes_compra`
--

LOCK TABLES `ordenes_compra` WRITE;
/*!40000 ALTER TABLE `ordenes_compra` DISABLE KEYS */;
INSERT INTO `ordenes_compra` VALUES (1,'OC-2026-0001',1,1,'Cancelada','2026-10-30 17:58:40','2026-10-30 23:40:50','Actualizacion de cantidades y precio de compra.'),(2,'OC-2026-0002',1,1,'Borrador','2026-10-30 23:22:48',NULL,'Compra inicial para reabastecimiento.'),(3,'OC-2026-0003',1,1,'Recibida','2026-11-30 16:33:33','2026-11-30 16:38:21','Actualizacion de cantidades y precio de compra.');
/*!40000 ALTER TABLE `ordenes_compra` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `productos`
--

DROP TABLE IF EXISTS `productos`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `productos` (
  `id` int NOT NULL AUTO_INCREMENT,
  `codigo` varchar(30) NOT NULL,
  `nombre` varchar(150) NOT NULL,
  `principio_activo` varchar(150) DEFAULT NULL,
  `presentacion` varchar(100) NOT NULL,
  `unidad_medida` varchar(20) NOT NULL,
  `precio_venta` decimal(10,2) NOT NULL,
  `stock_minimo` int NOT NULL DEFAULT '0',
  `activo` tinyint(1) NOT NULL DEFAULT '1',
  `creado_en` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_productos_codigo` (`codigo`),
  CONSTRAINT `chk_productos_precio_venta` CHECK ((`precio_venta` >= 0)),
  CONSTRAINT `chk_productos_stock_minimo` CHECK ((`stock_minimo` >= 0))
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `productos`
--

LOCK TABLES `productos` WRITE;
/*!40000 ALTER TABLE `productos` DISABLE KEYS */;
INSERT INTO `productos` VALUES (1,'MED-0005','Paracetamol 250 mg','Paracetamol','Caja x 50','Tabletas',15.50,30,1,'2026-10-20 15:56:13'),(2,'MED-0006','Paracetamol 1000 mg','Paracetamol','Caja x 100','Tabletas',52.50,20,1,'2026-10-20 23:27:18'),(3,'MED-00012','Paracetamol 1500 mg','Paracetamol','Caja x 100','Tabletas',40.00,20,1,'2026-10-21 12:43:58'),(4,'MED-00013','Paracetamol 2000 mg','Paracetamol','Caja x 100','Tabletas',40.00,20,1,'2026-10-23 15:21:06'),(5,'MED-00016','Paracetamol 2000 mg','Paracetamol','Caja x 100','Tabletas',0.00,0,1,'2026-10-29 21:21:19'),(6,'MED-000489','Paracetamol 250 mg','Paracetamol','Caja x 50','Tabletas',15.50,30,1,'2026-10-29 23:02:46'),(7,'MED-00029','Paracetamol 2000 mg','Paracetamol','Caja x 100','Tabletas',0.00,20,1,'2026-10-29 23:06:03'),(8,'MED-000324','Paracetamol 250 mg','Paracetamol','Caja x 50','Tabletas',15.88,30,1,'2026-11-26 23:21:28'),(9,'MED-00100','Paracetamol 5000 mg','Paracetamol','Caja x 30','Tabletas',0.00,40,1,'2026-11-30 15:17:07');
/*!40000 ALTER TABLE `productos` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `proveedores`
--

DROP TABLE IF EXISTS `proveedores`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `proveedores` (
  `id` int NOT NULL AUTO_INCREMENT,
  `nit` varchar(20) NOT NULL,
  `razon_social` varchar(150) NOT NULL,
  `contacto` varchar(100) DEFAULT NULL,
  `telefono` varchar(30) DEFAULT NULL,
  `email` varchar(255) DEFAULT NULL,
  `direccion` varchar(200) DEFAULT NULL,
  `activo` tinyint(1) NOT NULL DEFAULT '1',
  `creado_en` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_proveedores_nit` (`nit`)
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `proveedores`
--

LOCK TABLES `proveedores` WRITE;
/*!40000 ALTER TABLE `proveedores` DISABLE KEYS */;
INSERT INTO `proveedores` VALUES (1,'9876543210','Distribuidora Farmaceutica Andina CKT','Ana Rojas','77999888','administracion@andina.test','Av. Blanco Galindo, Cochabamba',1,'2026-10-21 00:11:51'),(2,'3604423015','Distribuidora Farmaceutica SantaCruz SRL','Carlos Magne','70712345','ventas@SCZ.test','Av. Scz, Cochabamba',1,'2026-10-21 12:47:46'),(3,'360324','asfdsdaffasL','asfsadffsdaafs','70712345','ventas@SCZ.test','Av. Scz, Cochabamba',1,'2026-10-30 22:28:44'),(4,'123456701','Distribuidora Andina','Ana López','70012345','pedidos@andina.example','Av. América 450, Cochabamba',1,'2026-11-26 23:53:53'),(5,'123456702','Distribuidora del Valle','Ana López','70012345','pedidos@andina.example','Av. América 450, Cochabamba',1,'2026-11-26 23:54:22'),(6,'123456708','Distribuidora del Valle2','Ana2 López','70012347','pedidos@andina.example','Av. América 450, Cochabamba',1,'2026-11-30 15:19:10'),(7,'123456788','Distribuidora del Valle2','Ana2 López','70012347','pedidos@andina.example','Av. América 450, Cochabamba',1,'2026-11-30 16:23:41');
/*!40000 ALTER TABLE `proveedores` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `recepciones`
--

DROP TABLE IF EXISTS `recepciones`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `recepciones` (
  `id` int NOT NULL AUTO_INCREMENT,
  `orden_id` int NOT NULL,
  `recibido_por` int NOT NULL,
  `fecha_recepcion` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `nro_remision` varchar(40) DEFAULT NULL,
  `observaciones` varchar(255) DEFAULT NULL,
  PRIMARY KEY (`id`),
  KEY `ix_recepciones_orden_id` (`orden_id`),
  KEY `ix_recepciones_recibido_por` (`recibido_por`),
  CONSTRAINT `fk_recepciones_ordenes_compra` FOREIGN KEY (`orden_id`) REFERENCES `ordenes_compra` (`id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_recepciones_usuarios` FOREIGN KEY (`recibido_por`) REFERENCES `usuarios` (`id`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `recepciones`
--

LOCK TABLES `recepciones` WRITE;
/*!40000 ALTER TABLE `recepciones` DISABLE KEYS */;
INSERT INTO `recepciones` VALUES (1,3,1,'2026-11-30 16:38:31','REM-ANEXO-001','Primera entrega de 5 unidades'),(2,3,1,'2026-11-30 16:43:19','REM-ANEXO-001','Primera entrega de 5 unidades');
/*!40000 ALTER TABLE `recepciones` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `roles`
--

DROP TABLE IF EXISTS `roles`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `roles` (
  `id` int NOT NULL AUTO_INCREMENT,
  `nombre` varchar(30) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_roles_nombre` (`nombre`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `roles`
--

LOCK TABLES `roles` WRITE;
/*!40000 ALTER TABLE `roles` DISABLE KEYS */;
INSERT INTO `roles` VALUES (1,'Administrador'),(2,'Operador');
/*!40000 ALTER TABLE `roles` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `salidas_inventario`
--

DROP TABLE IF EXISTS `salidas_inventario`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `salidas_inventario` (
  `id` int NOT NULL AUTO_INCREMENT,
  `fecha_salida` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `motivo` varchar(30) NOT NULL,
  `usuario_id` int NOT NULL,
  `observaciones` varchar(255) DEFAULT NULL,
  PRIMARY KEY (`id`),
  KEY `ix_salidas_inventario_usuario_id` (`usuario_id`),
  CONSTRAINT `fk_salidas_inventario_usuarios` FOREIGN KEY (`usuario_id`) REFERENCES `usuarios` (`id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `chk_salidas_inventario_motivo` CHECK ((`motivo` in (_utf8mb4'Venta',_utf8mb4'Consumo interno',_utf8mb4'Merma',_utf8mb4'Baja por vencimiento')))
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `salidas_inventario`
--

LOCK TABLES `salidas_inventario` WRITE;
/*!40000 ALTER TABLE `salidas_inventario` DISABLE KEYS */;
INSERT INTO `salidas_inventario` VALUES (5,'2026-11-30 21:04:17','Venta',1,'Prueba FEFO del Anexo D');
/*!40000 ALTER TABLE `salidas_inventario` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `solicitudes_baja`
--

DROP TABLE IF EXISTS `solicitudes_baja`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `solicitudes_baja` (
  `id` int NOT NULL AUTO_INCREMENT,
  `lote_id` int NOT NULL,
  `cantidad` int NOT NULL,
  `estado` varchar(20) NOT NULL DEFAULT 'Pendiente',
  `solicitado_por` int NOT NULL,
  `fecha_solicitud` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `observacion` varchar(255) DEFAULT NULL,
  `resuelto_por` int DEFAULT NULL,
  `fecha_resolucion` datetime DEFAULT NULL,
  `motivo_resolucion` varchar(255) DEFAULT NULL,
  `salida_id` int DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_solicitudes_baja_salida_id` (`salida_id`),
  KEY `ix_solicitudes_baja_lote_estado` (`lote_id`,`estado`),
  KEY `ix_solicitudes_baja_solicitado_por` (`solicitado_por`),
  KEY `ix_solicitudes_baja_resuelto_por` (`resuelto_por`),
  CONSTRAINT `fk_solicitudes_baja_lotes` FOREIGN KEY (`lote_id`) REFERENCES `lotes` (`id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_solicitudes_baja_resolutor` FOREIGN KEY (`resuelto_por`) REFERENCES `usuarios` (`id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_solicitudes_baja_salida` FOREIGN KEY (`salida_id`) REFERENCES `salidas_inventario` (`id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_solicitudes_baja_solicitante` FOREIGN KEY (`solicitado_por`) REFERENCES `usuarios` (`id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `chk_solicitudes_baja_cantidad` CHECK ((`cantidad` > 0)),
  CONSTRAINT `chk_solicitudes_baja_estado` CHECK ((`estado` in (_utf8mb4'Pendiente',_utf8mb4'Aprobada',_utf8mb4'Rechazada',_utf8mb4'Cancelada'))),
  CONSTRAINT `chk_solicitudes_baja_motivo_rechazo` CHECK (((`estado` <> _utf8mb4'Rechazada') or ((`motivo_resolucion` is not null) and (char_length(trim(`motivo_resolucion`)) > 0)))),
  CONSTRAINT `chk_solicitudes_baja_resolucion` CHECK ((((`estado` = _utf8mb4'Pendiente') and (`resuelto_por` is null) and (`fecha_resolucion` is null) and (`salida_id` is null)) or ((`estado` = _utf8mb4'Aprobada') and (`resuelto_por` is not null) and (`fecha_resolucion` is not null) and (`salida_id` is not null)) or ((`estado` in (_utf8mb4'Rechazada',_utf8mb4'Cancelada')) and (`resuelto_por` is not null) and (`fecha_resolucion` is not null) and (`salida_id` is null))))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `solicitudes_baja`
--

LOCK TABLES `solicitudes_baja` WRITE;
/*!40000 ALTER TABLE `solicitudes_baja` DISABLE KEYS */;
/*!40000 ALTER TABLE `solicitudes_baja` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `usuarios`
--

DROP TABLE IF EXISTS `usuarios`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `usuarios` (
  `id` int NOT NULL AUTO_INCREMENT,
  `nombre_completo` varchar(120) NOT NULL,
  `email` varchar(255) NOT NULL,
  `password_hash` varchar(255) NOT NULL,
  `rol_id` int NOT NULL,
  `activo` tinyint(1) NOT NULL DEFAULT '1',
  `ultimo_acceso` datetime DEFAULT NULL,
  `creado_en` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_usuarios_email` (`email`),
  KEY `ix_usuarios_rol_id` (`rol_id`),
  CONSTRAINT `fk_usuarios_roles` FOREIGN KEY (`rol_id`) REFERENCES `roles` (`id`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `usuarios`
--

LOCK TABLES `usuarios` WRITE;
/*!40000 ALTER TABLE `usuarios` DISABLE KEYS */;
INSERT INTO `usuarios` VALUES (1,'Administrador de pruebas 0','pruebas@farmacia.test','$2a$11$IsceUYr4moLkxX3HNKdEGe22f8j0maH1tVlY4DtJCNMG/DXvBixJm',1,1,'2026-11-30 21:03:42','2026-10-30 17:50:04'),(2,'Operador de prueba','operador6a@farmacia.test','$2a$11$ITc9yML.ERAthGB8SWDIj.YX8EapWgvnVG0oSrIf.zugJitlon2Qa',2,1,'2026-11-30 18:29:53','2026-11-27 16:56:47'),(3,'Operador Prueba','operador7a@farmacia.test','$2a$11$x5qVFtzX2MBndihGzdXVauCrDRamRJtXyk65qWMy.WtJefzWebmOK',2,0,NULL,'2026-11-30 14:41:27');
/*!40000 ALTER TABLE `usuarios` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping routines for database 'bdd_farmacia_tecweb1'
--
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-11-30 19:13:03
