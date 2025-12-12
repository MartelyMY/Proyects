-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Servidor: 127.0.0.1
-- Tiempo de generación: 12-12-2025 a las 13:00:30
-- Versión del servidor: 10.4.32-MariaDB
-- Versión de PHP: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Base de datos: `ut`
--

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `clasificacion`
--

CREATE TABLE `clasificacion` (
  `id` int(11) NOT NULL,
  `id_usuario` int(11) NOT NULL,
  `resultado` int(11) NOT NULL,
  `fecha_obtencion` date NOT NULL,
  `record` enum('S','N') NOT NULL DEFAULT 'N'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Volcado de datos para la tabla `clasificacion`
--

INSERT INTO `clasificacion` (`id`, `id_usuario`, `resultado`, `fecha_obtencion`, `record`) VALUES
(1, 1, 123123, '2025-11-02', 'S'),
(19, 1, 380, '2025-12-09', 'N'),
(20, 1, 380, '2025-12-09', 'N'),
(21, 1, 380, '2025-12-10', 'N'),
(22, 1, 210, '2025-12-10', 'N'),
(23, 1, 380, '2025-12-10', 'N'),
(24, 1, 58, '2025-12-11', 'N'),
(25, 1, 92, '2025-12-11', 'N'),
(26, 1, 312, '2025-12-11', 'N'),
(27, 1, 728, '2025-12-11', 'N'),
(28, 1, 232, '2025-12-11', 'N'),
(29, 1, 0, '2025-12-11', 'N');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `logros`
--

CREATE TABLE `logros` (
  `id_logro` int(11) NOT NULL,
  `nombre` varchar(100) NOT NULL,
  `descripcion` varchar(100) DEFAULT NULL,
  `activo` enum('S','N') NOT NULL DEFAULT 'N'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Volcado de datos para la tabla `logros`
--

INSERT INTO `logros` (`id_logro`, `nombre`, `descripcion`, `activo`) VALUES
(1, 'Welcome Underdog!', 'Inicia un combate por primera vez', 'S'),
(2, 'V.I.P.', 'Inicia sesión por primera vez', 'S'),
(3, 'The new UT king', 'Gana el torneo por primera vez', 'S'),
(4, 'You\'re missing out dad', 'Gana el torneo con [ciberman]', 'S'),
(5, 'The king of the farm', 'Gana el torneo con Bastionily', 'S'),
(6, 'Enough information', 'Gana el torneo con Rena', 'S'),
(7, 'I defended the throne', 'Gana el torneo con [La princesa]', 'S'),
(8, 'Let\'s do a party to celebrate', 'Gana el torneo con PacTwo', 'S'),
(9, 'Finally... My soul is in peace', 'Gana el torneo con [Jotaro]', 'S'),
(10, 'See? My technique is the best!', 'Gana el torneo con Shovolat', 'S'),
(11, 'That was funny, i needed that', 'Gana el torneo con Nub', 'S'),
(12, 'Am I worthy now?', 'Gana el torneo con Construct', 'S'),
(13, 'My destiny was... fulfilled?', 'Gana el torneo con Ryan', 'S'),
(14, 'Guess who\'s back', 'Gana el torneo con Moon', 'S'),
(15, 'Let\'s see if this is what it was', 'Desbloquea al jefe secreto Moon', 'S'),
(16, 'That was epic', 'Vence a Moon', 'S'),
(17, 'The fists of the city', 'Desbloquea a Moon', 'S'),
(18, 'Rock Bottom', 'Remonta un combate estando a 1 HP', 'S'),
(19, 'PIZZA TOWER!?!?!', 'Consigue un combo de 100', 'S'),
(20, 'The legitimate UT king', 'Gana el torneo con todos los personajes', 'S');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `personajes`
--

CREATE TABLE `personajes` (
  `id` int(11) NOT NULL,
  `nombre` varchar(100) NOT NULL,
  `descripcion` varchar(100) DEFAULT NULL,
  `tipo` enum('MELEE','RANGED','WEAPON','SPIRIT','MIXED') NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Volcado de datos para la tabla `personajes`
--

INSERT INTO `personajes` (`id`, `nombre`, `descripcion`, `tipo`) VALUES
(1, 'Ciberman', NULL, 'RANGED'),
(2, 'Bastionily', NULL, 'MIXED'),
(3, 'Rena', NULL, 'RANGED'),
(4, '[La princesa]', NULL, 'MIXED'),
(5, 'PacTwo', NULL, 'SPIRIT'),
(6, '[Jotaro]', NULL, 'SPIRIT'),
(7, 'Shovolat', NULL, 'MELEE'),
(8, 'Nub', NULL, 'MELEE'),
(9, 'Ryan', NULL, 'WEAPON'),
(10, 'Construct', NULL, 'WEAPON'),
(11, 'Moon', NULL, 'MELEE');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `personajes_unlocked`
--

CREATE TABLE `personajes_unlocked` (
  `id` int(11) NOT NULL,
  `id_usuario` int(11) NOT NULL,
  `id_personaje` int(11) NOT NULL,
  `unlocked` enum('S','N') NOT NULL DEFAULT 'S'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Volcado de datos para la tabla `personajes_unlocked`
--

INSERT INTO `personajes_unlocked` (`id`, `id_usuario`, `id_personaje`, `unlocked`) VALUES
(1, 1, 1, 'S'),
(2, 1, 2, 'S'),
(39, 1, 11, 'S');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `usuarios`
--

CREATE TABLE `usuarios` (
  `id` int(11) NOT NULL,
  `nombre` varchar(100) NOT NULL,
  `email` varchar(100) DEFAULT NULL,
  `contraseña` varchar(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Volcado de datos para la tabla `usuarios`
--

INSERT INTO `usuarios` (`id`, `nombre`, `email`, `contraseña`) VALUES
(1, 'Martely', NULL, 'bba2d1bec283dd3b90add09797a9235b08069064'),
(2, 'Pepe', 'holamigo@gmail.com', '7e240de74fb1ed08fa08d38063f6a6a91462a815');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `usuarios_logros`
--

CREATE TABLE `usuarios_logros` (
  `id` int(11) NOT NULL,
  `id_usuario` int(11) NOT NULL,
  `id_logro` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Índices para tablas volcadas
--

--
-- Indices de la tabla `clasificacion`
--
ALTER TABLE `clasificacion`
  ADD PRIMARY KEY (`id`),
  ADD KEY `id_usuario_idx` (`id_usuario`) USING BTREE;

--
-- Indices de la tabla `logros`
--
ALTER TABLE `logros`
  ADD PRIMARY KEY (`id_logro`);

--
-- Indices de la tabla `personajes`
--
ALTER TABLE `personajes`
  ADD PRIMARY KEY (`id`);

--
-- Indices de la tabla `personajes_unlocked`
--
ALTER TABLE `personajes_unlocked`
  ADD PRIMARY KEY (`id`),
  ADD KEY `id_usuario_idx` (`id_usuario`) USING BTREE,
  ADD KEY `id_personaje_idx` (`id_personaje`) USING BTREE;

--
-- Indices de la tabla `usuarios`
--
ALTER TABLE `usuarios`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `id_2` (`id`),
  ADD UNIQUE KEY `id` (`id`,`email`);

--
-- Indices de la tabla `usuarios_logros`
--
ALTER TABLE `usuarios_logros`
  ADD PRIMARY KEY (`id`),
  ADD KEY `id_usuario_idx` (`id_usuario`) USING BTREE,
  ADD KEY `id_logro_idx` (`id_logro`) USING BTREE;

--
-- AUTO_INCREMENT de las tablas volcadas
--

--
-- AUTO_INCREMENT de la tabla `clasificacion`
--
ALTER TABLE `clasificacion`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=30;

--
-- AUTO_INCREMENT de la tabla `logros`
--
ALTER TABLE `logros`
  MODIFY `id_logro` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=21;

--
-- AUTO_INCREMENT de la tabla `personajes`
--
ALTER TABLE `personajes`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=12;

--
-- AUTO_INCREMENT de la tabla `personajes_unlocked`
--
ALTER TABLE `personajes_unlocked`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=40;

--
-- AUTO_INCREMENT de la tabla `usuarios`
--
ALTER TABLE `usuarios`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT de la tabla `usuarios_logros`
--
ALTER TABLE `usuarios_logros`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=61;

--
-- Restricciones para tablas volcadas
--

--
-- Filtros para la tabla `clasificacion`
--
ALTER TABLE `clasificacion`
  ADD CONSTRAINT `usuarios_ibfk_clasificacion` FOREIGN KEY (`id_usuario`) REFERENCES `usuarios` (`id`) ON UPDATE CASCADE;

--
-- Filtros para la tabla `personajes_unlocked`
--
ALTER TABLE `personajes_unlocked`
  ADD CONSTRAINT `personajes_ibfk_usuarios` FOREIGN KEY (`id_personaje`) REFERENCES `personajes` (`id`) ON UPDATE CASCADE,
  ADD CONSTRAINT `usuarios_ibfk_personajes` FOREIGN KEY (`id_usuario`) REFERENCES `usuarios` (`id`) ON UPDATE CASCADE;

--
-- Filtros para la tabla `usuarios_logros`
--
ALTER TABLE `usuarios_logros`
  ADD CONSTRAINT `logros_ibfk_usuarios` FOREIGN KEY (`id_logro`) REFERENCES `logros` (`id_logro`) ON UPDATE CASCADE,
  ADD CONSTRAINT `usuarios_ibfk_logros` FOREIGN KEY (`id_usuario`) REFERENCES `usuarios` (`id`) ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
