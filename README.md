# Videojuego RPG para AWAQ

Videojuego RPG basado en fases, donde cada fase representa un minijuego independiente.  
El juego integra cinco minijuegos distintos dentro de una experiencia principal que gestiona progresión, transición entre fases y estado global del jugador.

---

## Descripción General

El proyecto está desarrollado en Unity.

Cada minijuego funciona como un módulo independiente (escena + lógica propia), pero todos están integrados en el juego principal a través de un sistema central que gestiona:

- Transiciones entre fases  
- Estado del jugador  
- Sistema de puntuación  
- UI global  
- Flujo general del juego  

---

## Estructura del Proyecto

La carpeta `Assets/` contiene todo el contenido relevante del juego:

### `World/`
Contiene:
- Escena principal
- GameManager
- Sistema de navegación entre minijuegos
- UI global

### `Game<X>/`
Cada carpeta contiene:
- Escena del minijuego
- Scripts específicos
- Assets propios
- Prefabs necesarios


---

## Flujo de Trabajo (Git)

El proyecto usa ramas separadas para cada minijuego.

### Ramas disponibles

- `main` → Rama estable del proyecto completo  
- `integration`  →  Rama de integración previo a fusionar en main
- `world`
- `game1`
- `game2`
- `game3`
- `game4`
- `game5`

---

## 👥 ¿Cómo contribuir?

Cada integrante debe trabajar únicamente en su rama correspondiente.

### 1.  Traer cambios del repositorio

```bash
git fetch
```
```bash
git checkout gameX
```
```bash
git pull origin gameX
```
```bash
git add .
git commit -m "Descripción clara del cambio"
git push origin gameX
```

## Integración al juego principal

Cuando el minijuego esté listo:

- Crear Pull Request hacia main
- Verificar que:
    - No rompa el proyecto
    - No tenga conflictos
    - No incluya archivos innecesarios (Library, Temp, etc.)

- Aprobar y hacer merge.
