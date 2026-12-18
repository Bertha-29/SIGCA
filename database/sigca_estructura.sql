-- SIGCA - Estructura de la base de datos + usuario administrador
-- Importar con HeidiSQL, phpMyAdmin o: mysql -u root < sigca_estructura.sql

CREATE DATABASE IF NOT EXISTS `sigca` 
USE `sigca`;

CREATE TABLE IF NOT EXISTS `detalles_sanitarios` (
  `id_detalle` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `id_atencion` int(10) unsigned NOT NULL,
  `id_alpaca` int(10) unsigned NOT NULL,
  PRIMARY KEY (`id_detalle`),
  UNIQUE KEY `uq_atencion_alpaca` (`id_atencion`,`id_alpaca`),
  KEY `fk_detalle_alpaca` (`id_alpaca`),
  CONSTRAINT `fk_detalle_alpaca` FOREIGN KEY (`id_alpaca`) REFERENCES `registro_general` (`id_alpaca`) ON UPDATE CASCADE,
  CONSTRAINT `fk_detalle_atencion` FOREIGN KEY (`id_atencion`) REFERENCES `registro_sanidad` (`id_atencion`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `empadre_servicios` (
  `id_servicio` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `id_empadre` int(10) unsigned NOT NULL,
  `numero_servicio` tinyint(3) unsigned NOT NULL,
  `id_macho` int(10) unsigned NOT NULL,
  `fecha_empadre` date NOT NULL,
  `observacion` text DEFAULT NULL,
  PRIMARY KEY (`id_servicio`),
  UNIQUE KEY `uq_empadre_numero_servicio` (`id_empadre`,`numero_servicio`),
  KEY `fk_servicio_macho` (`id_macho`),
  KEY `idx_servicios_fecha` (`fecha_empadre`),
  CONSTRAINT `fk_servicio_empadre` FOREIGN KEY (`id_empadre`) REFERENCES `registro_empadre` (`id_empadre`) ON UPDATE CASCADE,
  CONSTRAINT `fk_servicio_macho` FOREIGN KEY (`id_macho`) REFERENCES `registro_general` (`id_alpaca`) ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `evaluaciones_empadre` (
  `id_evaluacion` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `id_empadre` int(10) unsigned NOT NULL,
  `fecha_evaluacion` date NOT NULL,
  `tipo_evaluacion` enum('15_dias','posterior','general') NOT NULL DEFAULT '15_dias',
  `resultado` enum('Preñada','Vacia','Aborto','Pendiente') NOT NULL DEFAULT 'Pendiente',
  `observacion` text DEFAULT NULL,
  PRIMARY KEY (`id_evaluacion`),
  KEY `idx_evaluacion_fecha` (`fecha_evaluacion`),
  KEY `fk_evaluacion_empadre` (`id_empadre`),
  CONSTRAINT `fk_evaluacion_empadre` FOREIGN KEY (`id_empadre`) REFERENCES `registro_empadre` (`id_empadre`) ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `movimientos_economicos` (
  `id_movimiento` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `fecha` date NOT NULL,
  `tipo` enum('Ingreso','Egreso') NOT NULL,
  `categoria` enum('Medicamento','Compra de alpaca','Venta de alpaca','Venta de fibra','Otros') NOT NULL,
  `monto` decimal(10,2) NOT NULL,
  `descripcion` text DEFAULT NULL,
  `creado_en` timestamp NOT NULL DEFAULT current_timestamp(),
  PRIMARY KEY (`id_movimiento`),
  KEY `idx_movimiento_fecha` (`fecha`),
  KEY `idx_movimiento_tipo` (`tipo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `recordatorios` (
  `id_recordatorio` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `titulo` varchar(120) NOT NULL,
  `descripcion` text DEFAULT NULL,
  `fecha_programada` date NOT NULL,
  `estado` enum('Pendiente','Realizado','Cancelado') NOT NULL DEFAULT 'Pendiente',
  `id_alpaca` int(10) unsigned DEFAULT NULL,
  `creado_en` timestamp NOT NULL DEFAULT current_timestamp(),
  PRIMARY KEY (`id_recordatorio`),
  KEY `fk_recordatorio_alpaca` (`id_alpaca`),
  KEY `idx_recordatorio_fecha_estado` (`fecha_programada`,`estado`),
  CONSTRAINT `fk_recordatorio_alpaca` FOREIGN KEY (`id_alpaca`) REFERENCES `registro_general` (`id_alpaca`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `registro_empadre` (
  `id_empadre` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `nro_orden` int(10) unsigned DEFAULT NULL,
  `id_hembra` int(10) unsigned NOT NULL,
  `temporada_anio` year(4) NOT NULL,
  `observacion` text DEFAULT NULL,
  `creado_en` timestamp NOT NULL DEFAULT current_timestamp(),
  PRIMARY KEY (`id_empadre`),
  UNIQUE KEY `uq_empadre_hembra_temporada` (`id_hembra`,`temporada_anio`) USING BTREE,
  KEY `idx_empadres_temporada` (`temporada_anio`) USING BTREE,
  CONSTRAINT `fk_empadre_hembra` FOREIGN KEY (`id_hembra`) REFERENCES `registro_general` (`id_alpaca`) ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `registro_esquila` (
  `id_esquila` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `id_alpaca` int(10) unsigned NOT NULL,
  `fecha_esquila` date NOT NULL,
  `peso_kg` decimal(8,2) NOT NULL,
  `calidad` enum('Fino','Regular','Malo','Por ver') NOT NULL DEFAULT 'Por ver',
  `observacion` text DEFAULT NULL,
  PRIMARY KEY (`id_esquila`),
  KEY `fk_esquila_alpaca` (`id_alpaca`),
  KEY `idx_esquila_fecha` (`fecha_esquila`),
  CONSTRAINT `fk_esquila_alpaca` FOREIGN KEY (`id_alpaca`) REFERENCES `registro_general` (`id_alpaca`) ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `registro_general` (
  `id_alpaca` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `arete` varchar(30) DEFAULT NULL,
  `nombre` varchar(100) DEFAULT NULL,
  `sexo` enum('Hembra','Macho') DEFAULT NULL,
  `raza` enum('Huacayo','Suri') DEFAULT NULL,
  `color` varchar(60) DEFAULT NULL,
  `fecha_nacimiento` date DEFAULT NULL,
  `madre_id` int(10) unsigned DEFAULT NULL,
  `padre_id` int(10) unsigned DEFAULT NULL,
  `estado` enum('Activa','Vendida','Fallecida','Perdida') NOT NULL DEFAULT 'Activa',
  `observacion` text DEFAULT NULL,
  `creado_en` timestamp NOT NULL DEFAULT current_timestamp(),
  `actualizado_en` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`id_alpaca`),
  UNIQUE KEY `arete` (`arete`),
  KEY `idx_registro_general_nombre` (`nombre`),
  KEY `idx_registro_general_sexo_estado` (`sexo`,`estado`),
  KEY `fk_alpaca_madre` (`madre_id`),
  KEY `fk_alpaca_padre` (`padre_id`),
  CONSTRAINT `fk_alpaca_madre` FOREIGN KEY (`madre_id`) REFERENCES `registro_general` (`id_alpaca`) ON UPDATE CASCADE,
  CONSTRAINT `fk_alpaca_padre` FOREIGN KEY (`padre_id`) REFERENCES `registro_general` (`id_alpaca`) ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `registro_paricion` (
  `id_paricion` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `nro_orden` int(10) unsigned DEFAULT NULL,
  `id_cria` int(10) unsigned NOT NULL,
  `id_madre` int(10) unsigned NOT NULL,
  `id_padre` int(10) unsigned NOT NULL,
  `fecha_paricion` date NOT NULL,
  `collar_temporal` smallint(5) unsigned DEFAULT NULL,
  `peso_kg` decimal(6,3) DEFAULT NULL,
  `observacion_cria` text DEFAULT NULL,
  `creado_en` timestamp NOT NULL DEFAULT current_timestamp(),
  PRIMARY KEY (`id_paricion`),
  UNIQUE KEY `id_cria` (`id_cria`),
  KEY `idx_pariciones_fecha` (`fecha_paricion`),
  KEY `idx_pariciones_madre` (`id_madre`),
  KEY `fk_paricion_padre` (`id_padre`),
  CONSTRAINT `fk_paricion_cria` FOREIGN KEY (`id_cria`) REFERENCES `registro_general` (`id_alpaca`) ON UPDATE CASCADE,
  CONSTRAINT `fk_paricion_madre` FOREIGN KEY (`id_madre`) REFERENCES `registro_general` (`id_alpaca`) ON UPDATE CASCADE,
  CONSTRAINT `fk_paricion_padre` FOREIGN KEY (`id_padre`) REFERENCES `registro_general` (`id_alpaca`) ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `registro_sanidad` (
  `id_atencion` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `fecha` date NOT NULL,
  `tipo_atencion` enum('Grupal','Individual') NOT NULL,
  `motivo` varchar(150) NOT NULL,
  `producto_medicamento` varchar(150) DEFAULT NULL,
  `responsable` varchar(100) DEFAULT NULL,
  `observacion` text DEFAULT NULL,
  `creado_en` timestamp NOT NULL DEFAULT current_timestamp(),
  PRIMARY KEY (`id_atencion`),
  KEY `idx_atenciones_fecha` (`fecha`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `usuarios` (
  `id_usuario` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `usuario` varchar(50) NOT NULL,
  `clave_hash` varchar(255) NOT NULL,
  `rol` enum('Administrador','Usuario') NOT NULL DEFAULT 'Usuario',
  `activo` tinyint(1) NOT NULL DEFAULT 1,
  `creado_en` timestamp NOT NULL DEFAULT current_timestamp(),
  PRIMARY KEY (`id_usuario`),
  UNIQUE KEY `usuario` (`usuario`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `ventas_alpacas` (
  `id_venta` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `id_movimiento` int(10) unsigned NOT NULL,
  `id_alpaca` int(10) unsigned NOT NULL,
  `modalidad` enum('Parado','Para carne') NOT NULL,
  `peso_kg` decimal(8,2) DEFAULT NULL,
  `observacion` text DEFAULT NULL,
  PRIMARY KEY (`id_venta`),
  UNIQUE KEY `id_movimiento` (`id_movimiento`),
  KEY `fk_venta_alpaca_animal` (`id_alpaca`),
  CONSTRAINT `fk_venta_alpaca_animal` FOREIGN KEY (`id_alpaca`) REFERENCES `registro_general` (`id_alpaca`) ON UPDATE CASCADE,
  CONSTRAINT `fk_venta_alpaca_movimiento` FOREIGN KEY (`id_movimiento`) REFERENCES `movimientos_economicos` (`id_movimiento`) ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `ventas_fibra` (
  `id_venta_fibra` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `id_movimiento` int(10) unsigned NOT NULL,
  `cantidad_kg` decimal(10,2) NOT NULL,
  `cantidad_libras` decimal(10,2) NOT NULL,
  `observacion` text DEFAULT NULL,
  PRIMARY KEY (`id_venta_fibra`),
  UNIQUE KEY `id_movimiento` (`id_movimiento`),
  CONSTRAINT `fk_venta_fibra_movimiento` FOREIGN KEY (`id_movimiento`) REFERENCES `movimientos_economicos` (`id_movimiento`) ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS informacion_fondo (
    id_fondo INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    nombre_fondo VARCHAR(120) NOT NULL,
    campo VARCHAR(120) NULL,
    comunidad VARCHAR(120) NULL,
    distrito VARCHAR(120) NULL,
    nombre_dueno VARCHAR(120) NOT NULL,
    actualizado_en TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS alertas (
    id_alerta INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    tipo ENUM('Recordatorio','Gestación','Posparto','Manual') NOT NULL DEFAULT 'Manual',
    titulo VARCHAR(150) NOT NULL,
    descripcion TEXT NULL,
    fecha_alerta DATE NOT NULL,
    estado ENUM('Pendiente','Atendida','Descartada') NOT NULL DEFAULT 'Pendiente',
    id_alpaca INT UNSIGNED NULL,
    id_empadre INT UNSIGNED NULL,
    id_paricion INT UNSIGNED NULL,
    id_recordatorio INT UNSIGNED NULL,
    fecha_base DATE NULL,
    origen_clave VARCHAR(60) NULL,
    creado_en TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    actualizado_en TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    UNIQUE KEY uq_alerta_origen (origen_clave),
    INDEX idx_alerta_estado_fecha (estado, fecha_alerta),
    CONSTRAINT fk_alerta_alpaca FOREIGN KEY (id_alpaca) REFERENCES registro_general(id_alpaca)
        ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT fk_alerta_empadre FOREIGN KEY (id_empadre) REFERENCES registro_empadre(id_empadre)
        ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT fk_alerta_paricion FOREIGN KEY (id_paricion) REFERENCES registro_paricion(id_paricion)
        ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT fk_alerta_recordatorio FOREIGN KEY (id_recordatorio) REFERENCES recordatorios(id_recordatorio)
        ON UPDATE CASCADE ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Usuario administrador inicial (usuario: admin / contraseña: admin123)
-- La contraseña está guardada como hash BCrypt. Cámbiala después del primer inicio de sesión.
INSERT IGNORE INTO `usuarios` (`usuario`, `clave_hash`, `rol`, `activo`)
VALUES ('admin', '$2a$10$09UzI7g6lLfVGzDGNt/IOeay.ZfyakUUmHMz9.2Y2/EDJ45y9DSSG', 'Administrador', 1);

/*!40103 SET TIME_ZONE=IFNULL(@OLD_TIME_ZONE, 'system') */;
/*!40101 SET SQL_MODE=IFNULL(@OLD_SQL_MODE, '') */;
/*!40014 SET FOREIGN_KEY_CHECKS=IFNULL(@OLD_FOREIGN_KEY_CHECKS, 1) */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40111 SET SQL_NOTES=IFNULL(@OLD_SQL_NOTES, 1) */;
