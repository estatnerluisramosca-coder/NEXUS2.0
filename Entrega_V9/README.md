# NEXUS V9 — Operación Memoria (RC1)

Release candidate `v1.0.0-rc.1` del videojuego NEXUS **El Amanecer de los Gigantes**. Es una aplicación de escritorio Windows Forms en C#/.NET Framework 4.7.2. La partida se guarda en una base Microsoft SQL Server local.

## Funcionalidades disponibles

- Crear y seleccionar perfiles de jugador.
- Iniciar una expedición en las murallas María, Rose o Sina.
- Explorar, combatir, recoger recursos y administrar el inventario.
- Guardar automáticamente el progreso durante el juego y al salir.
- Consultar y continuar partidas activas de un perfil, o eliminar partidas guardadas.
- Recuperar salud, energía, ataque, experiencia, escudos, recursos, inventario, muralla, nivel, posición y casillas exploradas.

## Requisitos

- Windows 10/11.
- Visual Studio 2022 con el soporte de desarrollo de escritorio .NET y el paquete de desarrollo/targeting de .NET Framework 4.7.2.
- SQL Server Express o una instancia compatible en el mismo equipo. Se recomienda SQL Server Express con autenticación de Windows.
- SSMS o Azure Data Studio para crear la base de datos.

## Instalación y configuración

1. Descarga o clona el repositorio y extrae el contenido si recibiste un ZIP.
2. Inicia el servicio de SQL Server.
3. Abre `BaseDatos/01_Crear_NexusMemoria.sql` en SSMS o Azure Data Studio y ejecútalo con una cuenta que pueda crear la base `NexusMemoria`.
4. Verifica la cadena `NexusDb` en `nexus el amanecer de los gigantes/App.config`. El valor incluido apunta a `localhost`, usa autenticación integrada de Windows y no contiene contraseñas. Si tu instancia tiene otro nombre, cambia `Data Source` por el nombre local correcto (por ejemplo, `localhost\\SQLEXPRESS`).
5. Mantén el equipo de ejecución autorizado para conectarse a esa instancia. En el primer inicio, la aplicación consulta la base y muestra un mensaje de conexión si no está disponible.

La base se crea con tablas vacías. No hay usuarios ni contraseñas de prueba preconfigurados: crea un perfil desde el botón **CREAR PERFIL**. Para QA, usa un nombre ficticio y único, por ejemplo `QA_RC1_01`.

## Compilar y ejecutar

1. Abre `nexus el amanecer de los gigantes.slnx` en Visual Studio 2022. Si tu versión de Visual Studio no abre `.slnx`, abre directamente `nexus el amanecer de los gigantes/nexus el amanecer de los gigantes.csproj`.
2. Selecciona `Release` y la plataforma `Any CPU`.
3. Usa **Compilar > Compilar solución** y luego ejecuta con `F5` o `Ctrl+F5`.
4. Visual Studio genera el ejecutable en `nexus el amanecer de los gigantes/bin/Release/`. Ejecútalo desde esa carpeta para conservar junto al programa los recursos que el proyecto copia al compilar.

El repositorio contiene un paquete ejecutable de la versión anterior `v1.0.0`; no hay un binario específico adjunto a RC1. Para esta RC1, compila desde el código con el procedimiento anterior.

## Recorrido recomendado de QA

1. Ejecuta el script SQL y abre el juego.
2. Crea y selecciona un perfil de prueba.
3. Inicia una partida y juega hasta recoger algún objeto o recurso; cambia de zona si está disponible.
4. Sal al menú o cierra el juego para guardar.
5. Abre NEXUS otra vez, selecciona el mismo perfil y pulsa **CONTINUAR PARTIDA**.
6. Comprueba que la partida, sus estadísticas, ubicación e inventario se hayan recuperado.
7. Prueba **ELIMINAR PARTIDA GUARDADA** con una partida de prueba y confirma la acción.

## Limitaciones conocidas de esta RC1

- Requiere Windows, SQL Server local y una configuración de conexión válida; no ofrece modo sin conexión ni servidor de red configurado.
- La base debe prepararse manualmente con el script incluido.
- Los enemigos temporales del combate se regeneran al continuar; el estado de combate activo no se persiste.
- No se incluye instalador. La compilación requiere Visual Studio y .NET Framework 4.7.2.
- La creación y consulta de perfiles está disponible. Editar o eliminar perfiles todavía no está implementado; registra esa mejora como Issue pendiente en GitHub.

## Privacidad y reportes

La configuración usa autenticación integrada de Windows y no guarda credenciales en el repositorio. No subas contraseñas, cadenas con secretos ni datos personales. Registra en GitHub Issues los errores que sigan pendientes, con pasos para reproducirlos y el resultado observado.

Consulta [BaseDatos/README.md](BaseDatos/README.md) para el modelo de datos y [Evidencias/README.md](Evidencias/README.md) para las capturas disponibles.
