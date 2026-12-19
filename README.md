# RetroJump

> Videojuego de plataformas 2D con cooperativo local en pantalla compartida, estética pixel art de 8 bits y combate con pistola láser.

![Estado](https://img.shields.io/badge/estado-en%20desarrollo-yellow)
![Género](https://img.shields.io/badge/género-plataformas%202D-blue)
![Motor](https://img.shields.io/badge/motor-Unity%202022.3%20LTS-black)
![Lenguaje](https://img.shields.io/badge/lenguaje-C%23-purple)
![Plataforma](https://img.shields.io/badge/plataforma-Windows%20(Standalone%20PC)-lightgrey)

---

## Descripción

**RetroJump** es un videojuego independiente de plataformas en 2D desarrollado por el estudio **PixelCore** con el motor **Unity** y el lenguaje **C#**. El proyecto recupera una dinámica clásica de la era arcade: el **multijugador local en una misma pantalla**, donde dos personas cooperan compartiendo el mismo teclado.

El núcleo jugable se basa en un sistema de **colisiones preciso** entre los personajes y los enemigos, mediante `Polygon Collider 2D` ajustados a la silueta exacta de cada sprite, para que cada salto y cada esquive se sienta justo. La experiencia se completa con una estética retro de 8 bits en pixel art y una banda sonora minimalista de guitarra y piano.

## Características

- Plataformas 2D con colisiones poligonales de precisión milimétrica.
- Modo **Solo** y modo **Multijugador local** (cooperativo en pantalla compartida).
- Esquema de control doble para dos jugadores en un solo teclado, sin bloqueo de señales (input ghosting).
- Selección de avatar previa a la partida.
- Combate a distancia con pistola láser.
- Sistema de puntos de vida (HP) y pantalla de Game Over.
- Carga dinámica de niveles.
- Estética pixel art de 8 bits y música ambiental de guitarra y piano.
- 100% offline: no requiere conexión a internet.
- Rendimiento objetivo de 60 FPS.

## Controles

| Acción | Jugador 1 | Jugador 2 |
|---|---|---|
| Mover izquierda / derecha | `A` / `D` o `←` / `→` | `J` / `L` |
| Saltar | `W` o `↑` | `I` |
| Agacharse / bajar | `S` o `↓` | `K` |
| Disparar láser | `[TECLA]` | `[TECLA]` |

## Requisitos

### Para jugar

- Windows 10 u 11 (64 bits).
- PC o laptop con arquitectura x86-64. No requiere tarjeta gráfica dedicada de gama alta.
- No necesita conexión a internet ni instalar software adicional: el ejecutable es autocontenido.

### Para desarrollar

| Componente | Requerimiento mínimo |
|---|---|
| Sistema operativo | Windows 10 / 11 (64 bits) o macOS 11 o superior |
| Procesador | Intel Core i3 / i5 de 8.ª generación o AMD Ryzen equivalente |
| Memoria RAM | 8 GB |
| Tarjeta gráfica | Compatible con DirectX 10 / 11 (Shader Model 4.0) |
| Almacenamiento | 5 GB libres |
| Motor | Unity Editor 2022.3 LTS o superior |
| IDE sugerido | Visual Studio 2022 o Visual Studio Code con extensiones de C# y Unity |
| Control de versiones | Git |

## Instalación y ejecución

### Opción 1: jugar la versión compilada

1. Descarga el ejecutable desde la sección [Releases](https://github.com/Adrian116-code/Retrojump/releases).
2. Descomprime el archivo.
3. Ejecuta `RetroJump.exe`.

### Opción 2: abrir el proyecto en Unity

```bash
# 1. Clona el repositorio
git clone https://github.com/Adrian116-code/Retrojump.git

# 2. Abre la carpeta del proyecto desde Unity Hub
#    (Unity 2022.3 LTS o superior)

# 3. Abre la escena principal y presiona Play
```

Para generar el ejecutable: `File > Build Settings > PC, Mac & Linux Standalone > Windows > Build`.

## Arquitectura

El proyecto sigue una **arquitectura basada en componentes** (Component-Based Architecture), propia de Unity, dividida en módulos independientes:

| Módulo | Componentes | Función |
|---|---|---|
| Escenas e interfaces | `MainMenuController`, `HUDManager`, `SceneLoader` | Navegación entre menús, selección de avatares, carga de niveles y actualización del HUD |
| Entrada concurrente | `PlayerInputHandler`, `InputPollingService` | Lectura síncrona del teclado en `FixedUpdate` con mapeo independiente por jugador |
| Entidades y físicas | `CharacterController2D`, `PolygonCollider2D`, `Rigidbody2D` | Gravedad, salto, movimiento y hitboxes poligonales |
| Combate y estado | `LaserWeapon`, `ProjectileBehavior`, `Health`, `GameManager` | Proyectiles láser, puntos de vida, Game Over y victoria |
| Audio | `AudioSource`, `AudioManager` | Música de fondo y efectos de sonido (disparos, impactos, saltos) |

## Herramientas utilizadas

- **Unity** (2D, Physics 2D, Tilemaps) y **C#**
- **Visual Studio 2022 / Visual Studio Code**
- **Aseprite / Piskel**: sprites y animaciones en pixel art
- **Audacity**: edición y exportación de audio
- **Git y GitHub**: control de versiones

## Metodología

Se utilizó una metodología ágil adaptada al desarrollo independiente de videojuegos, con ciclos incrementales. Cada ciclo implementa y valida un sistema específico (por ejemplo, configuración de inputs o precisión de hitboxes), con pruebas de jugabilidad y optimización de rendimiento en cada iteración.

## Resultados

- Colisiones precisas con `Polygon Collider 2D`, eliminando impactos injustos sin sobrecarga de rendimiento.
- Control doble (WASD / IJKL) procesado sin pérdida de señales ni retrasos perceptibles.
- Bucle de juego estable a 60 FPS en Windows con compilación nativa (IL2CPP).

## Roadmap

- [x] Movimiento y salto del personaje
- [x] Control dual en un solo teclado
- [x] Colisiones con Polygon Colliders 2D
- [x] Combate con pistola láser y sistema de HP
- [ ] Más niveles y enemigos
- [ ] Pruebas de estrés con más de 50 entidades simultáneas
- [ ] Soporte para mandos (gamepads) con el nuevo Input System Package de Unity
