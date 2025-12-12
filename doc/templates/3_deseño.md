# Deseño
El videojuego está diseñado siguiendo una estructura orientada a componentes dentro de Unity.
El objetivo principal es regalar una experiencia divertida y gratuita.
Se utilizan tecnologías como Unity, PHP y Xampp.
Las decisiones de diseño se tomaron para crear una experiencia sencilla e intuitiva para aquel que lo juegue.

## Diagrama da arquitectura
El juego se compone de los siguientes módulos principales:

Sistema de entrada: Input Manager
Sistema de audio: AudioManager
Persistencia/guardado: Base de datos Mysql

## Diagrama de Base de Datos
El juego guarda información de jugadores, progresos, personajes y logros.
Entidades principales:
Usuarios(id (PK), nombre, email, contraseña)

Clasificación(id (PK), id_usuario (FK → Usuarios.id), resultado, fecha_obtencion, record)

Logros(id_logro (PK), nombre, descripcion, activo)

Usuarios_Logros(id (PK), id_usuario (FK → Usuarios.id), id_logro (FK → Logros.id))

Personajes(id (PK), nombre, descripcion, tipo)

Personajes_Unlocked(id (PK), id_usuario (FK → Usuarios.id), id_personaje (FK → Personajes.id), unlocked)


Relaciones principales:
Un usuario puede tener muchas entradas en Clasificación → relación 1:N
Un usuario puede tener muchos logros y un logro puede ser de muchos usuarios → relación N:M (mediada por Usuarios_Logros)
Un usuario puede desbloquear muchos personajes y un personaje puede ser desbloqueado por muchos usuarios → relación N:M (mediada por Personajes_Unlocked)

Método de almacenamiento:
Servidor externo usando PHP + MySQL para guardar puntuaciones y progreso.


## Deseño de interface de usuarios
Las pantallas principales son:
StartScene<->MenuScene
MenuScene<->CharacterSelect
CharacterSelect->GameScene
GameScene<->FinalScene
FinalScene->CharacterSelect
FinalScene->MenuScene
CharacterSelect<->ArenaScene
ArenaScene->VictoryArena
ArenaScene->GameOverScene
MenuScene<->ScoreScene
MenuScene<->AchievementsScene
MenuScene<->OptionsScene
OptionsScene<->ControlsScene
MenuScene<->LoginScene
LoginScene<->RegisterScene
