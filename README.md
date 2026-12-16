# Juego de carreras 3D

Área/Categoría: Lenguajes de Programación | Periodo: 2026-2 | Estado: Completado

## Equipo de trabajo

- [Jeremy Llerena](https://github.com/AlexGamerylo)

## Capturas / Demo

![Carrera](docs/screenshots/main.png)

![Práctica inicial](docs/screenshots/practica.png)

## Funcionalidad

- [x] Vehículo controlado con W/S y A/D (`PlayerController`) [Commit](https://github.com/AlexGamerylo/juego-carreras-3d/commit/0db7bc6)
- [x] Cámara de persecución y vista de conductor con la tecla C (`FollowPlayer`) [Commit](https://github.com/AlexGamerylo/juego-carreras-3d/commit/0db7bc6)
- [x] Obstáculos con Rigidbody, límite de carretera y segundo tramo [Commit](https://github.com/AlexGamerylo/juego-carreras-3d/commit/0db7bc6)
- [x] Circuito cerrado con muros, meta y 3 vueltas (`Pista`, `CarreraManager`) [Commit](https://github.com/AlexGamerylo/juego-carreras-3d/commit/184e29e)
- [x] Tres rivales que siguen los puntos de la pista (`Rival`) [Commit](https://github.com/AlexGamerylo/juego-carreras-3d/commit/184e29e)
- [x] Posición, tiempo, mejor vuelta, velocidad y pantalla final con reinicio [Commit](https://github.com/AlexGamerylo/juego-carreras-3d/commit/184e29e)
- [x] Sonidos de motor, choque y cuenta regresiva [Commit](https://github.com/AlexGamerylo/juego-carreras-3d/commit/184e29e)

## Tecnologías

`C#` | `Unity 6.6 (6000.6.8f1)` | `URP`

## Ejecución

```bash
git clone https://github.com/AlexGamerylo/juego-carreras-3d.git
# abrir la carpeta desde Unity Hub con Unity 6000.6.8f1
# abrir Assets/Scenes/Carrera.unity y presionar Play
# la práctica inicial está en Assets/Scenes/Prototype 1.unity
# controles: W/S acelerar y frenar, A/D girar, C cambiar cámara, R volver a la pista, Esc salir
```

## Métricas de Progreso

| Indicador | Valor |
|---|---|
| Commits totales | 12 |
| Issues/PRs fusionados | 3/3 issues · 4/4 PRs |
| Cobertura de pruebas | 0 % |
| Última actualización | 2026-12-16 |

## Retrospectiva y Aprendizajes

- **Habilidades desarrolladas:** mover objetos en 3D con `transform`, seguir al jugador con la cámara, usar física con Rigidbody y armar una carrera con vueltas y posiciones.
- **Qué funcionó bien:** usar `LateUpdate` para la cámara, así no tiembla, y que el jugador y los rivales compartan el mismo script `Auto`.
- **Qué se podría mejorar:** los rivales no detectan obstáculos, solo siguen la pista; faltaría que los esquiven.
- **Conceptos técnicos clave aplicados:** vectores y rotaciones, `Time.deltaTime`, corrutinas y diferencia entre `Update`, `FixedUpdate` y `LateUpdate`.
