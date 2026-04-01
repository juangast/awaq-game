# ✅ Task List

## 🧱 1. Core de dominio (Grid + Cell + Plant)

### Grid & GridCell
- [ ] Implementar `Grid` con `matrix: List<List<GridCell>>`
- [ ] Implementar inicialización de grid con tamaño configurable
- [ ] Implementar `GetCell(x, y)`
- [ ] Implementar validación de coordenadas
- [ ] Implementar `tick()` base (sin lógica aún)

### GridCell
- [ ] Implementar propiedades:
  - [ ] `waterLevel`
  - [ ] `nutrientLevel`
- [ ] Implementar referencia opcional a `PlantEntity`
- [ ] Implementar helpers:
  - [ ] `HasPlant()`
  - [ ] `AddWater(int)`
  - [ ] `AddNutrients(int)`

### PlantEntity
- [ ] Implementar atributos:
  - [ ] `health`
  - [ ] `waterLevel`
  - [ ] `nutrientLevel`
  - [ ] `waterAbsorptionCapacity`
  - [ ] `waterNeeded`
  - [ ] `nutrientsNeeded`
- [ ] Implementar:
  - [ ] `absorb(water, nutrients)`
  - [ ] `heal(int)`
- [ ] Implementar degradación por falta de recursos

---

## 🌊 2. Sistemas de simulación

### Sistema hídrico
- [ ] Implementar propagación de agua a vecinos
- [ ] Definir regla de overflow (threshold)
- [ ] Implementar absorción de agua por plantas

### Sistema de nutrienteshttps://accounts.google.com/SignOutOptions?hl=es&continue=https://gemini.google.com/app/fe1bfb56a3c6dc45%3Fhl%3Des&ec=GBRAkgU
- [ ] Implementar transporte de nutrientes con agua
- [ ] Implementar lixiviación (pérdida)
- [ ] Integrar con absorción de planta

---

## 🔁 3. Ciclo de turnos

### SimulationState
- [ ] Implementar `OnEnter()`
  - [ ] Ejecutar `grid.tick()`
  - [ ] Aplicar clima
- [ ] Implementar transición a `DecisionState`

### DecisionState
- [ ] Implementar `actionPoints`
- [ ] Resetear puntos al entrar
- [ ] Reducir puntos por acción
- [ ] Bloquear acciones si no hay puntos

### GameState base
- [ ] Implementar:
  - [ ] `OnEnter()`
  - [ ] `OnExit()`
  - [ ] `handle(Event, data)`

### GameManager
- [ ] Implementar singleton
- [ ] Implementar:
  - [ ] `Dispatch(Event, data)`
  - [ ] `Transition(GameState)`
- [ ] Integrar:
  - [ ] `_grid`
  - [ ] `_panel`
  - [ ] `_sfx`

---

## 🎮 4. Input + interacción con grid

### GridView
- [ ] Implementar `BindGrid(Grid)`
- [ ] Implementar `ResolveCoordinate(Vector3) → Vector2`
- [ ] Implementar `OnPointerClick()`
  - [ ] Convertir a celda
  - [ ] Disparar `Event.CellClicked`

### Eventos
- [ ] Implementar enum `Event`
- [ ] Mapear eventos:
  - [ ] `CellClicked`
  - [ ] `WaterClicked`
  - [ ] `FeedClicked`
  - [ ] `HealClicked`
  - [ ] `MoveClicked`

---

## 🧪 5. Acciones del jugador

### Acciones sobre celda
- [ ] Implementar:
  - [ ] Regar (`+water`)
  - [ ] Abonar (`+nutrients`)
  - [ ] Curar planta
- [ ] Validar costo de acción

### Transplante
- [ ] Implementar selección doble:
  - [ ] celda origen
  - [ ] celda destino
- [ ] Implementar:
  - [ ] mover planta
  - [ ] swap (doble costo)

---

## 🧾 6. UI (Panel system)

### PanelController
- [ ] Implementar `DisplayPage(Page)`
- [ ] Integrar:
  - [ ] ActionPanel
  - [ ] InfoPanel
  - [ ] InspectionPanel

### ActionPanel
- [ ] Implementar triggers:
  - [ ] `TriggerFeedAction`
  - [ ] `TriggerWaterAction`
  - [ ] `TriggerHealAction`
  - [ ] `TriggerMoveAction`
- [ ] Conectar con `GameManager.Dispatch`

### InfoPanel
- [ ] Mostrar:
  - [ ] agua
  - [ ] nutrientes
  - [ ] estado de planta
- [ ] Implementar navegación:
  - [ ] `Next`
  - [ ] `Prev`
  - [ ] `Skip`

---

## 🌦️ 7. Sistema de clima

### Weather
- [ ] Implementar enum:
  - [ ] Cloudy
  - [ ] Rainy
  - [ ] Stormy
  - [ ] Sunny
  - [ ] DryHot

### Integración
- [ ] Aplicar efectos en `SimulationState`
  - [ ] lluvia → +agua
  - [ ] calor → evaporación
  - [ ] tormenta → distribución agresiva

---

## 🎨 8. Visualización (Tilemap)

### GridView visual
- [ ] Implementar:
  - [ ] `DisplayNumericMap()`
  - [ ] `DisplayNutrientMap()`
- [ ] Mapear valores a colores (heatmap)

---

## 🔊 9. SFX

### SFXController
- [ ] Implementar:
  - [ ] `Play()`
  - [ ] `Play(string sound)`
- [ ] Integrar con:
  - [ ] regar
  - [ ] abonar
  - [ ] error (sin puntos)

---

## 🧪 10. Integración final

- [ ] Flujo completo:
  - [ ] click celda → selección
  - [ ] panel muestra info
  - [ ] ejecutar acción
  - [ ] consumir puntos
- [ ] Loop:
  - [ ] Decision → Simulation → Decision
- [ ] Condición básica de fin (turnos)
