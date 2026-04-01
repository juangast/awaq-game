# 📋 Plan de Desarrollo - Sinergia Agrónoma

## 1. Núcleo del dominio (Core Logic)

### 1.1 Modelo de datos
- [ ] Definir clase `Grid`
  - [ ] Estructura matricial de `GridCell`
  - [ ] Método `getCell(x, y)`
  - [ ] Método para iterar celdas

- [ ] Definir clase `GridCell`
  - [ ] Propiedad `waterLevel`
  - [ ] Propiedad `nutrientLevel`
  - [ ] Propiedad `plant: PlantEntity | null`
  - [ ] Validar límites de valores

- [ ] Definir clase `PlantEntity`
  - [ ] Propiedad `health`
  - [ ] Parámetros de consumo (agua/nutrientes)

- [ ] Definir clase `GameState`
  - [ ] Turno actual
  - [ ] Ronda actual
  - [ ] Puntos de acción
  - [ ] Clima actual
  - [ ] Predicción de clima
  - [ ] Estado global del huerto

---

### 1.2 Sistema hídrico
- [ ] Implementar absorción de agua por planta
- [ ] Implementar lógica de desbordamiento entre celdas vecinas
- [ ] Definir umbral de desbordamiento
- [ ] Implementar reglas de reducción de agua (ej. evaporación opcional)

---

### 1.3 Sistema de nutrientes
- [ ] Implementar transporte de nutrientes junto con el agua
- [ ] Implementar absorción de nutrientes por planta
- [ ] Implementar lixiviación (pérdida por exceso de agua)
- [ ] Validar límites (no negativos, no overflow)

---

### 1.4 Sistema de plantas
- [ ] Implementar cálculo de salud por turno
- [ ] Definir estados de planta (saludable, estresada, muriendo, muerta)
- [ ] Implementar transición de estados
- [ ] Implementar eliminación automática de plantas muertas

---

### 1.5 Sistema climático
- [ ] Definir tipos de clima (Sunny, Rainy, DryHot)
- [ ] Implementar efectos del clima sobre celdas
- [ ] Implementar sistema de predicción con probabilidad

---

### 1.6 Loop de simulación
- [ ] Implementar `simulateTurn()`
  - [ ] Aplicar clima
  - [ ] Ejecutar sistema hídrico
  - [ ] Ejecutar sistema de nutrientes
  - [ ] Actualizar plantas

- [ ] Implementar `playerTurn()`
- [ ] Controlar flujo de rondas (5, 10, 15)
- [ ] Resetear puntos de acción por ronda

---

## 2. Sistema de acciones del jugador

### 2.1 Infraestructura de acciones
- [ ] Definir interfaz/base `Action`
  - [ ] Método `execute(gameState)`
  - [ ] Definir costo en puntos

- [ ] Implementar validaciones
  - [ ] Verificar puntos suficientes
  - [ ] Verificar celda válida

---

### 2.2 Acciones específicas
- [ ] Implementar `WaterCellAction`
- [ ] Implementar `FertilizeCellAction`
- [ ] Implementar `DrainCellAction`
- [ ] Implementar `HealPlantAction`
- [ ] Implementar `TransplantAction`
  - [ ] Movimiento simple
  - [ ] Intercambio (doble costo)

- [ ] Implementar `RemovePlantAction`

---

### 2.3 Sistema de puntos de acción
- [ ] Inicializar puntos por ronda
- [ ] Reducir puntos al ejecutar acciones
- [ ] Bloquear acciones sin puntos suficientes

---

## 3. UI / Interacción

### 3.1 Grid visual
- [ ] Renderizar cuadrícula isométrica
- [ ] Implementar selección de celda
- [ ] Resaltar celda seleccionada

---

### 3.2 Panel de celda
- [ ] Mostrar información de celda
  - [ ] Agua
  - [ ] Nutrientes
  - [ ] Estado de planta

- [ ] Mostrar acciones disponibles dinámicamente

---

### 3.3 Mapas de calor
- [ ] Implementar visualización de agua
- [ ] Implementar visualización de nutrientes
- [ ] Definir escala de colores

---

### 3.4 HUD de juego
- [ ] Mostrar turno actual
- [ ] Mostrar ronda actual
- [ ] Mostrar puntos de acción
- [ ] Mostrar clima actual
- [ ] Mostrar predicción de clima

---

### 3.5 Flujo de pantallas
- [ ] Implementar menú principal
- [ ] Implementar selección de rondas (5, 10, 15)
- [ ] Implementar pantalla de resultado (victoria/derrota)
- [ ] Implementar opción de reinicio o volver al menú

---

## 4. Sistema de puntuación

- [ ] Definir cálculo de salud global del huerto
- [ ] Definir umbral de victoria
- [ ] Implementar cálculo de score final
- [ ] Mostrar resultado al jugador

---

## 5. Orden sugerido de implementación

- [ ] Modelo de datos
- [ ] Loop de simulación (sin UI)
- [ ] Sistema hídrico
- [ ] Sistema de nutrientes
- [ ] Sistema de plantas
- [ ] Sistema climático
- [ ] Acciones del jugador
- [ ] UI básica
- [ ] Mapas de calor
- [ ] Sistema de puntuación
