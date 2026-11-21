# JumpingObstacles

Juego de plataformas infinito en 2D/3D hecho en Unity (mayo de 2023), con Unity 2020.3.47f1. Un personaje corre sobre un fondo que se repite y salta con la barra espaciadora para esquivar obstáculos que llegan por la derecha. Cada obstáculo superado suma un punto y al chocar termina la partida, con botón de reinicio. La escena se llama `Prototype 3`, así que parte de un ejercicio de los cursos de Unity Learn.

## Qué hay

- `PlayerController.cs`: salto con la barra espaciadora, animaciones, partículas, sonidos y muerte al chocar con un obstáculo.
- `SpawnManager.cs`: genera obstáculos al azar cada 1 a 3 segundos mientras el jugador siga vivo.
- `MoveLeft.cs`: mueve fondo y obstáculos hacia la izquierda, destruye los que salen y suma puntos.
- `RepeatBackground.cs`: repite el fondo.
- `GameManager.cs`: marcador de puntos, texto de fin de partida y reinicio.
- `Assets/Scenes/Prototype 3.unity`, prefabs de obstáculos, partículas y sonidos, `Course Library` y TextMesh Pro.

No lo he ejecutado desde aquí: Unity no está disponible en mi entorno de revisión, así que no he comprobado que abra y funcione.

## Cómo abrirlo

Abre la carpeta con Unity Hub usando la versión 2020.3.47f1 (u otra 2020.3 compatible) y carga la escena `Assets/Scenes/Prototype 3.unity`.

## Licencia

Mis scripts de `Assets/Scripts` son MIT, ver [LICENSE](LICENSE). La `Course Library`, TextMesh Pro, la música y los efectos de sonido son de sus autores y se rigen por sus propias condiciones.

---

# JumpingObstacles (English)

An endless runner made in Unity (May 2023), with Unity 2020.3.47f1. A character runs over a repeating background and jumps with the space bar to dodge obstacles coming from the right. Each obstacle passed gives a point and a collision ends the game, with a restart button. The scene is called `Prototype 3`, so it starts from an exercise of the Unity Learn courses.

## What's inside

- `PlayerController.cs`: jumping with the space bar, animations, particles, sounds and death on hitting an obstacle.
- `SpawnManager.cs`: spawns random obstacles every 1 to 3 seconds while the player is alive.
- `MoveLeft.cs`: moves the background and obstacles to the left, destroys those that leave the screen and adds points.
- `RepeatBackground.cs`: repeats the background.
- `GameManager.cs`: score counter, game over text and restart.
- `Assets/Scenes/Prototype 3.unity`, obstacle prefabs, particles and sounds, `Course Library` and TextMesh Pro.

I have not run it from here: Unity is not available in my review environment, so I have not checked that it opens and works.

## Opening it

Open the folder with Unity Hub using version 2020.3.47f1 (or another compatible 2020.3) and load the scene `Assets/Scenes/Prototype 3.unity`.

## License

My scripts in `Assets/Scripts` are MIT, see [LICENSE](LICENSE). The `Course Library`, TextMesh Pro, the music and the sound effects belong to their authors and are governed by their own terms.
