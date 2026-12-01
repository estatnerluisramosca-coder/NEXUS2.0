# NEXUS V9 — El Amanecer de los Gigantes

## Release Candidate 1 — `v1.0.0-rc.1`

Videojuego de escritorio Windows Forms desarrollado en C# y .NET Framework 4.7.2. La versión de evaluación incluye perfiles de jugador y partidas persistidas en Microsoft SQL Server.

- **Código, base de datos y evidencias:** [Entrega_V9/](Entrega_V9/)
- **Guía de instalación, ejecución y QA:** [Entrega_V9/README.md](Entrega_V9/README.md)
- **Script de la base de datos:** [Entrega_V9/BaseDatos/01_Crear_NexusMemoria.sql](Entrega_V9/BaseDatos/01_Crear_NexusMemoria.sql)
- **Evidencias de guardado y recuperación:** [Entrega_V9/Evidencias/](Entrega_V9/Evidencias/)

## Funcionalidades

Crear y seleccionar perfiles, iniciar expediciones en las murallas María/Rose/Sina, explorar, combatir, gestionar inventario, guardar y continuar partidas y eliminar partidas guardadas.

## Inicio rápido

1. Instala e inicia SQL Server Express o una instancia compatible en Windows.
2. Ejecuta `Entrega_V9/BaseDatos/01_Crear_NexusMemoria.sql` desde SSMS o Azure Data Studio.
3. Abre `Entrega_V9/nexus el amanecer de los gigantes.slnx` en Visual Studio 2022 con .NET Framework 4.7.2.
4. Revisa la cadena `NexusDb` en `App.config` si SQL Server no está en `localhost`.
5. Compila en Release y ejecuta el programa desde `bin/Release`.

Las instrucciones completas y un recorrido para probar guardado/continuación están en [Entrega_V9/README.md](Entrega_V9/README.md). La base inicia vacía; crea un perfil de prueba desde la aplicación. La RC1 no tiene un ejecutable específico adjunto: se distribuye con instrucciones para compilar desde el código.

## Mejoras y limitaciones conocidas

La guía de QA y configuración se amplió para esta RC1. El progreso guardado recupera estadísticas, muralla, nivel, posición, casillas exploradas e inventario. Los enemigos transitorios se regeneran al continuar. Se requiere Windows y SQL Server local; la base se prepara manualmente, no hay modo sin conexión ni instalador. Editar y eliminar perfiles sigue pendiente en [Issue #2](https://github.com/estatnerluisramosca-coder/NEXUS2.0/issues/2).

La publicación ejecutable anterior es [NEXUS v1.0.0](https://github.com/estatnerluisramosca-coder/NEXUS2.0/releases/tag/v1.0.0). Usa la guía de la RC1 para compilar el código de evaluación actual.
