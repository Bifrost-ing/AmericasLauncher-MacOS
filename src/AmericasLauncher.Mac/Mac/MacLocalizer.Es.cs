// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Mac;

// English text ||| Spanish text. {0}, {1}: any text; {n0}: a number; \n: a line break. Lines starting with # are comments.
public static partial class MacLocalizer
{
    private const string EsData = """
# ---- sidebar and window
Github Page ||| Página de GitHub
Home ||| Inicio
Launch ||| Lanzar
Save ||| Partidas
Mods ||| Mods
Soon ||| Pronto
Coming soon: no Apple Silicon runner loads mods yet ||| Próximamente: ningún runner para Apple Silicon carga mods todavía
Port Status ||| Estado del port
Runners ||| Runners
Settings ||| Ajustes
Language ||| Idioma
A new launcher update is available ||| Hay una actualización del launcher disponible
Questions & Requests?\nClick here ||| ¿Preguntas y sugerencias?\nHaz clic aquí
# ---- home
Welcome to Americas Launcher ||| Bienvenido a Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Instala un runner, elige tus ajustes y lanza tu propia copia del juego. El launcher es gratis y siempre lo será.
Quick Play ||| Juego rápido
Change Settings, New Setup, Delete Setup ||| Cambiar ajustes, nueva configuración, eliminar configuración
Change Settings ||| Cambiar ajustes
New Setup ||| Nueva configuración
Delete Setup ||| Eliminar configuración
Set Up ||| Configurar
Check Update ||| Buscar actualización
Build ||| Compilar
▶  Play ||| ▶  Jugar
Planned / Future Updates ||| Actualizaciones previstas
•  More Apple Silicon runners as they become playable on a Mac. ||| •  Más runners para Apple Silicon cuando se puedan jugar en un Mac.
•  Mods, once an Apple Silicon runner loads them. ||| •  Mods, cuando un runner para Apple Silicon los cargue.
Release Notes ||| Notas de la versión
Setup saved. Press Check Update. ||| Configuración guardada. Pulsa Buscar actualización.
Checking... ||| Comprobando...
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Este runner personalizado aún no tiene URL de GitHub. Usa el engranaje > Cambiar ajustes.
Up to date. ||| Al día.
A new version is available. Press Update. ||| Hay una nueva versión disponible. Pulsa Actualizar.
Not installed yet. Press Update to download it, then Build. ||| Aún no está instalado. Pulsa Actualizar para descargarlo y luego Compilar.
Could not check (offline or git missing). ||| No se pudo comprobar (sin conexión o falta git).
Could not check: {0} ||| No se pudo comprobar: {0}
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0}. Buscar actualización, Compilar y luego Jugar.
Set up once: pick a runner (MacBox GDK is recommended) and its settings. After that it is just Check Update, Build and Play. ||| Configúralo una vez: elige un runner (se recomienda MacBox GDK) y sus ajustes. Después solo es Buscar actualización, Compilar y Jugar.
This runner was removed: its GitHub repository was taken down. Set up Quick Play with another runner. ||| Este runner se ha retirado: su repositorio de GitHub fue eliminado. Configura Juego rápido con otro runner.
Update ||| Actualizar
Save and finish setup ||| Guardar y terminar la configuración
Save and close ||| Guardar y cerrar
# ---- launch
Before you launch ||| Antes de iniciar
Before the game starts: ||| Antes de que empiece el juego:
• Warning: BareMetalVI on a Mac with 16 GB does not fit the open world in memory yet. The GPU runs out of memory as the world loads, and macOS can restart the whole Mac (kernel panic). Save your work in other apps first. ||| • Aviso: en un Mac de 16 GB, BareMetalVI todavía no cabe el mundo abierto en memoria. La GPU se queda sin memoria al cargar el mundo y macOS puede reiniciar todo el Mac (kernel panic). Guarda antes tu trabajo en otras apps.
• The first start compiles the game's shaders and can take several minutes. Later starts are faster. ||| • El primer inicio compila los shaders del juego y puede tardar varios minutos. Los siguientes son más rápidos.
• Warning: this runner is made for an Apple M3 or newer with 24 GB or more. On this Mac it starts anyway, untested: it may crash, show a black screen or run very slowly. ||| • Atención: este runner está hecho para un Apple M3 o más nuevo con 24 GB o más. En este Mac se inicia igualmente, sin probar: puede cerrarse, mostrar una pantalla negra o ir muy lento.
• Using each runner's recommended settings is advised. You can see them and what they do in Settings. ||| • Se aconsejan los ajustes recomendados de cada runner. Puedes verlos, y lo que hacen, en Ajustes.
Start the game now? ||| ¿Iniciar el juego ahora?
Launch options for this runner ||| Opciones de lanzamiento de este runner
Rename this Custom Runner ||| Renombrar este runner personalizado
Runner Status ||| Estado del runner
Please select a runner ||| Selecciona un runner
Runner Settings ||| Ajustes del runner
Upscaler: Game ||| Escalador: juego
↻  Update Source ||| ↻  Actualizar código
Download or update the runner's source with git. Nothing is built or run. ||| Descarga o actualiza el código del runner con git. No se compila ni se ejecuta nada.
Install / Update ||| Instalar / Actualizar
▶  Launch Game ||| ▶  Iniciar juego
■  Stop Game ||| ■  Detener juego
⏱  Benchmark ||| ⏱  Benchmark
⚙  Build ||| ⚙  Compilar
Runs the runner's own benchmark: the game passes its menus by itself, stands still, measures 120 world frames after 60 warm-up frames and closes. About 7 minutes on a 16 GB M1 Pro. Results are saved in Application Support/AmericasLauncher/bench. ||| Ejecuta el benchmark propio del runner: el juego pasa sus menús solo, se queda quieto, mide 120 fotogramas del mundo tras 60 de calentamiento y se cierra. Unos 7 minutos en un M1 Pro de 16 GB. Los resultados se guardan en Application Support/AmericasLauncher/bench.
Emulator version: - ||| Versión del emulador: -
Emulator version: not installed ||| Versión del emulador: no instalado
Emulator version: {0} ||| Versión del emulador: {0}
Source: {0} · not built yet ||| Código: {0} · aún sin compilar
Source: {0} · built: {1} ||| Código: {0} · compilado: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| No se han elegido la carpeta ni el exe del juego. Elígelos en Ajustes.
Click 'Update Source', then 'Build' first. ||| Primero pulsa «Actualizar código» y luego «Compilar».
Click 'Install / Update' first. ||| Primero pulsa «Instalar / Actualizar».
Send ||| Enviar
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Haz clic para alternar entre Xbox Series X, Xbox Series S y OFF para este runner.
This runner has no console selection. ||| Este runner no tiene selección de consola.
Click to cycle the upscaler this runner offers: the game's own, AMD FSR, or Off. MetalFX is not offered by any Mac runner yet. ||| Haz clic para alternar el escalador de este runner: el del juego, AMD FSR u Off. Ningún runner para Mac ofrece MetalFX todavía.
This runner has no upscaler choice. ||| Este runner no tiene opción de escalador.
Memory: auto ({0}) ||| Memoria: auto ({0})
Memory: {0} ||| Memoria: {0}
Ray tracing: ON ||| Trazado de rayos: ON
Ray tracing: OFF ||| Trazado de rayos: OFF
Click to turn the game's ray tracing on or off for this runner. Off stops building the ray-tracing structures: faster and lighter on memory, without ray-traced shadows and reflections. It applies at the next start. ||| Haz clic para activar o desactivar el trazado de rayos del juego en este runner. Desactivado, no se construyen las estructuras de trazado: más rápido y ligero en memoria, sin sombras ni reflejos con trazado de rayos. Se aplica en el próximo inicio.
Click to cycle the memory profile of this runner's recommended settings: auto (by this Mac's memory) or a Mac size. Smaller profiles cap textures and the window and keep the game's memory tighter. Picking a size also sets the Xbox profile its project pairs with it. ||| Haz clic para alternar el perfil de memoria de los ajustes recomendados de este runner: auto (según la memoria de este Mac) o un tamaño de Mac. Los perfiles pequeños limitan las texturas y la ventana y ajustan la memoria del juego. Elegir un tamaño también fija el perfil de Xbox que su proyecto le asocia.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Amarillo: hay código nuevo (Actualizar código), o está descargado pero aún sin compilar (Compilar).
Yellow: Runner is installed, but an update is available. ||| Amarillo: el runner está instalado, pero hay una actualización disponible.
Black: Runner is not built yet. ||| Negro: el runner aún no está compilado.
Black: Runner is not installed yet. ||| Negro: el runner aún no está instalado.
{0} — Apple Silicon ||| {0} — Apple Silicon
# ---- save page
Only VIctory based runners support this page (Custom Runners built from VIctory). ||| Solo los runners basados en VIctory admiten esta página (los runners personalizados hechos a partir de VIctory).
Save folder ||| Carpeta de partidas
Found automatically in the runner's Wine prefix: drive_c/users/<user>/AppData/Local/victory/data/<TITLE_ID>/saves. Each runner keeps its own saves. The folder cannot be changed here. ||| Se encuentra automáticamente en el prefijo de Wine del runner: drive_c/users/<user>/AppData/Local/victory/data/<TITLE_ID>/saves. Cada runner guarda sus propias partidas. La carpeta no se puede cambiar aquí.
Open save folder ||| Abrir carpeta de partidas
Refresh ||| Recargar
Runner: none installed yet. ||| Runner: ninguno instalado todavía.
Runner: {0} ||| Runner: {0}
Could not open the folder: {0} ||| No se pudo abrir la carpeta: {0}
No save folder yet. Install a VIctory based runner and run the game once; the folder is created automatically. ||| Aún no hay carpeta de partidas. Instala un runner basado en VIctory y ejecuta el juego una vez; la carpeta se crea automáticamente.
No save folder yet. Play with this runner and save once (run the game once); the folder is created automatically. ||| Aún no hay carpeta de partidas. Juega con este runner y guarda una vez; la carpeta se crea automáticamente.
# ---- port status
Data:  ||| Datos: 
, else  |||, si no 
Loading... ||| Cargando...
Overall progress · closest effort to playable ||| Progreso general · el proyecto más cerca de ser jugable
Top 3 avg: --% ||| Media top 3: --%
Top 3 avg: {0}% · Reached: {1} ||| Media top 3: {0}% · Alcanzado: {1}
✓ Reached ||| ✓ Alcanzado
Pending ||| Pendiente
Story progress ||| Progreso de la historia
Rendering ||| Renderizado
Performance ||| Rendimiento
Stability ||| Estabilidad
Mac runners ||| Runners para Mac
What changed ||| Qué ha cambiado
Click any runner to open its GitHub repository in your browser. ||| Haz clic en cualquier runner para abrir su repositorio de GitHub en el navegador.
Repository blocked (DMCA): installed copies still launch, updates fail ||| Repositorio bloqueado (DMCA): una copia instalada se inicia, las actualizaciones fallan
Runners can be taken down from GitHub at any moment (for example by DMCA requests), and many already have been. A runner listed here may stop downloading or updating without warning; keep a copy of the one that works for you. ||| Los runners pueden ser retirados de GitHub en cualquier momento (por ejemplo, por solicitudes DMCA), y muchos ya lo han sido. Un runner de esta lista puede dejar de descargarse o actualizarse sin aviso; guarda una copia del que te funcione.
Open GitHub ↗ ||| Abrir GitHub ↗
Failed to load: {0} ||| Error al cargar: {0}
Updated ||| Actualizado
Updated: {0} ||| Actualizado: {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Configura la carpeta del juego, la ruta del ejecutable, el almacenamiento y las actualizaciones del launcher.
Check for Updates ||| Buscar actualizaciones
Auto Update: OFF ||| Actualización automática: OFF
Auto Update: ON ||| Actualización automática: ON
On: a new version is installed as soon as the launcher opens. ||| Activado: la nueva versión se instala en cuanto se abre el launcher.
Current version ||| Versión actual
Current version: v{0} ||| Versión actual: v{0}
Update Now ||| Actualizar ahora
Open Release ||| Abrir versión
Checking for updates... ||| Buscando actualizaciones...
You are up to date (v{0}). ||| Tienes la última versión (v{0}).
Update available: {0} (current: v{1}). ||| Actualización disponible: {0} (actual: v{1}).
Could not check for updates: {0} ||| No se pudieron buscar actualizaciones: {0}
Update {0} found, but the launcher is not running from its app, so it cannot replace itself. ||| Se encontró la actualización {0}, pero el launcher no se ejecuta desde su app, así que no puede reemplazarse.
Update {0} found, but its download is not ready yet. ||| Se encontró la actualización {0}, pero su descarga aún no está lista.
Updating to {0}... the launcher restarts by itself. ||| Actualizando a {0}... el launcher se reinicia solo.
Updating to {0}: {1} ||| Actualizando a {0}: {1}
Update failed: {0} ||| Error al actualizar: {0}
Game Folder ||| Carpeta del juego
Select Game Folder ||| Elegir carpeta del juego
Game Executable ||| Ejecutable del juego
Select Game Exe ||| Elegir exe del juego
Custom Runners ||| Runners personalizados
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Tres espacios para tus propios runners. Escribe la URL del repositorio de GitHub sin .git al final. Ejemplo: https://github.com/Marvisak/VIctory
1. Custom Runner 1 ||| 1. Runner personalizado 1
2. Custom Runner 2 ||| 2. Runner personalizado 2
3. Custom Runner 3 ||| 3. Runner personalizado 3
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Borrado. Los botones de este runner personalizado están desactivados hasta que se indique una URL de GitHub.
Saved: {0} ||| Guardado: {0}
Recommended Settings ||| Ajustes recomendados
Each runner's own project recommends settings for how to run the game. They are applied every time you launch. Your own Launch Options below win over them. On Apple Silicon a runner's general recommendations are used. ||| El proyecto de cada runner recomienda ajustes para ejecutar el juego. Se aplican en cada lanzamiento. Tus propias opciones de lanzamiento de abajo tienen prioridad. En Apple Silicon se usan las recomendaciones generales del runner.
Recommended settings: ON ||| Ajustes recomendados: ON
Recommended settings: OFF ||| Ajustes recomendados: OFF
Game Settings (F10 menu) ||| Ajustes del juego (menú F10)
The options of the runner's settings menu over the game (F10, or fn+F10 on a Mac keyboard). They are saved to the same settings.ini the menu writes, so what you pick here is what the game starts with, and a change made in the menu shows here next time. "default" leaves the runner's own choice. Hover over an option for what it does. ||| Las opciones del menú de ajustes del runner sobre el juego (F10, o fn+F10 en un teclado Mac). Se guardan en el mismo settings.ini que escribe el menú: lo que elijas aquí es con lo que arranca el juego, y un cambio hecho en el menú aparece aquí la próxima vez. «default» deja la elección del propio runner. Pasa el cursor sobre una opción para ver qué hace.
This runner has no settings menu. ||| Este runner no tiene menú de ajustes.
Resolution ||| Resolución
Frame-rate cap ||| Límite de fotogramas
Upscaler mode ||| Modo de escalado
Upscaler (MetalFX) ||| Escalador (MetalFX)
Frame generation ||| Generación de fotogramas
FG motion clean-up ||| Limpieza de movimiento (FG)
Window scaling ||| Escalado de ventana
Frame-rate counter ||| Contador de fotogramas
What it does: ||| Qué hace:
When to turn it on: ||| Cuándo activarlo:
Variables passed while it is on: ||| Variables que se pasan mientras está activado:
Render targets are made over the game's own memory, as on the console, instead of memory of their own. ||| Los render targets se crean sobre la memoria del propio juego, como en la consola, en lugar de en memoria propia.
Leaves the 3 finest levels of large sampled textures out of GPU memory (up to 4). Each level left out saves about 3/4 of such a texture; close-up textures look blurrier. ||| Deja fuera de la memoria de la GPU los 3 niveles más finos de las texturas grandes que se muestrean (hasta 4). Cada nivel que se deja fuera ahorra cerca de 3/4 de esa textura; las texturas de cerca se ven más borrosas.
The smallest texture side (in pixels) MACBOX_TEXTURE_DROP_TOP_MIP applies to; without it 1024. ||| El lado de textura más pequeño (en píxeles) al que se aplica MACBOX_TEXTURE_DROP_TOP_MIP; sin ella, 1024.
Private textures get memory of their exact size instead of shared heaps, and staging heaps are 64 MB: nothing held by half-empty heaps. ||| Las texturas privadas reciben memoria de su tamaño exacto en lugar de montones compartidos, y los montones intermedios son de 64 MB: ningún montón medio vacío retiene memoria.
Render targets the game builds from scattered 64 KB pieces go over its memory too, laid out linearly. ||| Los render targets que el juego arma con trozos dispersos de 64 KB también van sobre su memoria, dispuestos linealmente.
Joins neighbouring 64 KB pieces of the game's memory so more render targets fit over it (about 220 MB). If the game keeps crashing at the same place, set it to 0. ||| Une trozos vecinos de 64 KB de la memoria del juego para que quepan más render targets sobre ella (unos 220 MB). Si el juego se cierra siempre en el mismo sitio, pon 0.
The compute copies of depth buffers go over the game's memory too (about 77 MB). ||| Las copias de cómputo de los búferes de profundidad también van sobre la memoria del juego (unos 77 MB).
The game's budget for streamed textures and geometry, in MB (the console's is 3977). Less saves memory, but walls and detail can load late or not at all; the world does not load below about 1600. ||| El presupuesto del juego para texturas y geometría en streaming, en MB (en la consola 3977). Menos ahorra memoria, pero paredes y detalles pueden cargar tarde o no cargar; por debajo de unos 1600 el mundo no carga.
The size the game renders its frame at. ||| El tamaño al que el juego renderiza su imagen.
Keeps at most 32 MB of textures nothing uses for reuse, and lets them go after 30 frames. ||| Guarda como máximo 32 MB de texturas que nada usa para reutilizarlas, y las libera tras 30 fotogramas.
Keeps the game's shader containers on disk until they are needed, so the runner's own memory stays flat instead of growing. ||| Guarda los contenedores de shaders del juego en disco hasta que hacen falta, así la memoria del runner se mantiene estable en vez de crecer.
Shaders mark the textures they read, so textures left empty until first use are made. Without it the screen can turn white and cutscenes stop. ||| Los shaders marcan las texturas que leen, para que se creen las texturas vacías hasta su primer uso. Sin esto, la pantalla puede quedarse en blanco y las cinemáticas detenerse.
Shaders mark the memory pages they write, so their results go back to the game. ||| Los shaders marcan las páginas de memoria en las que escriben, para que sus resultados vuelvan al juego.
This runner has no recommended settings. ||| Este runner no tiene ajustes recomendados.
Launch Options ||| Opciones de lanzamiento
Extra settings for each runner. Used every time it starts. Saved automatically. ||| Ajustes adicionales para cada runner. Se usan cada vez que se inicia. Se guardan automáticamente.
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| ARGUMENTOS ADICIONALES
Added after the runner's own arguments, e.g. --console series-s ||| Se añaden tras los argumentos propios del runner, p. ej. --console series-s
ENVIRONMENT VARIABLES ||| VARIABLES DE ENTORNO
Name ||| Nombre
Value ||| Valor
Remove ||| Quitar
None yet. Add one, or paste a list of NAME=value lines. ||| Ninguna todavía. Añade una o pega una lista de líneas NOMBRE=valor.
+ Add ||| + Añadir
Add a variable ||| Añadir una variable
Paste list ||| Pegar lista
Add NAME=value lines from the clipboard ||| Añadir líneas NOMBRE=valor desde el portapapeles
Copy list ||| Copiar lista
Copy these variables as NAME=value lines ||| Copiar estas variables como líneas NOMBRE=valor
Remove all ||| Quitar todas
Remove every variable for this runner ||| Quitar todas las variables de este runner
Storage & Cache ||| Almacenamiento y caché
Cool Start (Reset) ||| Cool Start (restablecer)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Eliminar todos los runners, la caché y los archivos locales de Americas Launcher para empezar de cero
Clear All Caches ||| Borrar todas las cachés
Delete every runner's shader and pipeline cache. Runners, the lifted title and saves are kept ||| Eliminar la caché de shaders y pipelines de todos los runners. Se conservan los runners, el título traducido y las partidas guardadas
There are no caches to clear. ||| No hay cachés que borrar.
Delete {0} of caches?\n\n{1}\n\nClose the game first. Runners, the lifted title and saves are kept. The next start compiles the shaders again, so it will be slow for a while. ||| ¿Eliminar {0} de cachés?\n\n{1}\n\nCierra primero el juego. Se conservan los runners, el título traducido y las partidas guardadas. En el próximo inicio los shaders se compilarán de nuevo, así que irá lento durante un rato.
Cleared {0} of caches. Could not delete:\n{1} ||| Se borraron {0} de cachés. No se pudo eliminar:\n{1}
Cleared {0} of caches. ||| Se borraron {0} de cachés.
Refresh Sizes ||| Actualizar tamaños
Custom Directories ||| Carpetas personalizadas
Runners Folder ||| Carpeta de runners
Browse... ||| Examinar...
Reset ||| Restablecer
Pipeline Cache ||| Caché de pipelines
The folder with amd_fidelityfx_upscaler_dx12.dll (AMD FidelityFX SDK, Kits/FidelityFX/signedbin) ||| La carpeta con amd_fidelityfx_upscaler_dx12.dll (AMD FidelityFX SDK, Kits/FidelityFX/signedbin)
Apple's Game Porting Toolkit .dmg, needed for the first setup of a Mac runner ||| El .dmg de Game Porting Toolkit de Apple, necesario para la primera instalación de un runner para Mac
Pipeline / Shader Cache ||| Caché de pipelines / shaders
Delete Cache ||| Eliminar caché
Installed Runners ||| Runners instalados
Delete ||| Eliminar
Review Before Build: OFF ||| Revisar antes de compilar: OFF
Review Before Build: ON ||| Revisar antes de compilar: ON
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Divide Instalar / Actualizar en Actualizar código (descarga el runner con git, no compila ni ejecuta nada) y Compilar (compila el código descargado sin actualizarlo), para poder revisar el código nuevo de un runner antes de compilarlo.
# ---- dialogs
No ||| No
OK ||| OK
Yes ||| Sí
# ---- v2.1: sidebar, Folders page, Settings right column
Update Available ||| Actualización disponible
Folders ||| Carpetas
New ||| Nuevo
Buy me a coffee ||| Invítame a un café
Quit ||| Salir
The folder each runner is downloaded and built in. Add local folder uses a copy you already have (git checkout); Move folder moves the runner somewhere else, such as another disk. Paths cannot have spaces: Wine's build breaks on them. ||| La carpeta en la que se descarga y compila cada runner. Añadir carpeta local usa una copia que ya tienes (git checkout); Mover carpeta lleva el runner a otro sitio, como otro disco. Las rutas no pueden tener espacios: la compilación de Wine falla con ellos.
Folder: {0} ||| Carpeta: {0}
Folder not found ||| Carpeta no encontrada
Local folder (linked from the runners folder) ||| Carpeta local (enlazada desde la carpeta de runners)
Not installed ||| No instalado
Downloaded, not built ||| Descargado, sin compilar
Build: {0} ||| Build: {0}
Add local folder ||| Añadir carpeta local
Move folder ||| Mover carpeta
Open folder ||| Abrir carpeta
A folder is being moved. ||| Se está moviendo una carpeta.
Wait until the install or update ends. ||| Espera a que termine la instalación o actualización.
Stop the game first. ||| Detén primero el juego.
Choose the folder with {0} ||| Elige la carpeta con {0}
Choose where to move {0} ||| Elige dónde mover {0}
The path has a space. Wine's build breaks on paths with spaces: pick or rename a folder without them. ||| La ruta tiene un espacio. La compilación de Wine falla con espacios: elige o renombra una carpeta sin ellos.
This folder is not a git checkout, so Update cannot check it. Use it anyway? ||| Esta carpeta no es un git checkout, así que la actualización no podrá comprobarla. ¿Usarla de todos modos?
The runner's current folder is kept, renamed to {0}. Continue? ||| La carpeta actual del runner se conserva, renombrada a {0}. ¿Continuar?
Could not use the folder: {0} ||| No se pudo usar la carpeta: {0}
{0} already exists. Remove it or pick another folder. ||| {0} ya existe. Elimínala o elige otra carpeta.
Could not move the folder: {0} ||| No se pudo mover la carpeta: {0}
Launcher Language ||| Idioma del launcher
Show Pre-launch Tips: ON ||| Consejos antes de iniciar: ACTIVADO
Show Pre-launch Tips: OFF ||| Consejos antes de iniciar: DESACTIVADO
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| Muestra los consejos antes de iniciar el juego. Desactívalo para saltar ese diálogo; puedes volver a activarlo aquí en cualquier momento.
Render targets get memory of their own instead of going over the game's memory (about 1 GB more memory). ||| Los render targets tienen su propia memoria en vez de la del juego (cerca de 1 GB más de memoria).
Render targets are not laid over scattered pieces of the game's memory: in tests that overwrote the game's own data. ||| Los render targets no se colocan sobre trozos dispersos de la memoria del juego: en las pruebas eso sobrescribía los datos del propio juego.
Pieces of the game's memory are not joined for render targets: in tests the game then read garbage and crashed. ||| Los trozos de memoria del juego no se unen para los render targets: en las pruebas el juego leía basura y se cerraba.
The compute copies of depth buffers get memory of their own. ||| Las copias de cálculo de los búferes de profundidad tienen su propia memoria.
GPU memory the game has not touched for a while stays in place, as in the tested run. ||| La memoria GPU que el juego no ha tocado en un rato se queda en su sitio, como en la prueba que funcionó.
Picture ||| Imagen
Ray tracing and shadows ||| Trazado de rayos y sombras
Lighting and effects ||| Iluminación y efectos
Textures and detail ||| Texturas y detalle
Water and volumetrics ||| Agua y efectos volumétricos
Controls ||| Controles
Output ||| Salida
Upscaling ||| Escalado
Frames ||| Fotogramas
Keyboard, mouse and trackpad ||| Teclado, ratón y trackpad
Untested: the title reads these, their effect on a Mac is not known yet ||| Sin probar: el juego los lee, su efecto en Mac aún no se conoce
Takes effect at once ||| Efecto inmediato
Takes effect at the next start ||| Efecto en el próximo inicio
Size and frame rate: launch variables, saved in this runner's launch options (over its recommended settings) ||| Tamaño y fotogramas: variables de inicio, guardadas en las opciones de inicio de este runner (por encima de sus ajustes recomendados)
Graphics preset ||| Preajuste gráfico
Skip probe resolve ||| Omitir resolve de sondas
The title's output size (its display modes on the Series S profile); it renders two thirds of it a side. A new size translates shaders again on its first starts. ||| El tamaño de salida del juego (sus modos de pantalla del perfil Series S); dibuja dos tercios de él por lado. Un tamaño nuevo vuelve a traducir los shaders en los primeros inicios.
The title's output size (its display modes on the Series S profile); it renders two thirds of it a side. A new size translates shaders again on its first starts. Also sets the smaller UI memory pool that goes with it. Needs a graphics preset. ||| El tamaño de salida del juego (sus modos de pantalla del perfil Series S); dibuja dos tercios de él por lado. Un tamaño nuevo vuelve a traducir los shaders en los primeros inicios. También fija el pool de memoria de la interfaz, más pequeño, que le corresponde. Necesita un preajuste gráfico.
How often the layer hands the title a frame. A graphics preset of cap or lower also holds the title itself to 30. ||| Cada cuánto la capa le da un fotograma al juego. Un preajuste gráfico cap o inferior también limita el propio juego a 30.
The size the title draws before MetalFX scales it up: quality is the title's own (two thirds a side), balanced 58 %. ||| El tamaño que dibuja el juego antes del escalado de MetalFX: quality es su propio tamaño (dos tercios por lado), balanced 58 %.
The 3D picture's size as a part of the output size, which MetalFX scales up: quality 0.67, balanced 0.58, performance 0.5, ultra performance 0.33 a side. ||| El tamaño de la imagen 3D como parte del tamaño de salida, que MetalFX escala: quality 0,67, balanced 0,58, performance 0,5, ultra performance 0,33 por lado.
cap: 30 FPS and no motion blur. shadows: cap plus smaller shadows. low: shadows plus lower lighting, reflections, water and detail. ultralow: low plus shorter grass and detail distance. inspect: only logs the title's defaults. ||| cap: 30 FPS y sin desenfoque de movimiento. shadows: cap más sombras reducidas. low: shadows más iluminación, reflejos, agua y detalle reducidos. ultralow: low más menor distancia de hierba y detalle. inspect: solo anota en el registro los ajustes por defecto del juego.
1 skips one ambient lighting pass (the screen probes' temporal resolve) for speed. ||| 1 omite una pasada de iluminación ambiental (el resolve temporal de las sondas de pantalla) para ganar velocidad.
File: {0} ||| Archivo: {0}
Not saved: {0} ||| No guardado: {0}
Start the game once with this runner: it writes the file with every option. It will be at: {0} ||| Inicia el juego una vez con este runner: escribe el archivo con todas las opciones. Estará en: {0}
Render scale (title's) ||| Escala de renderizado (del juego)
Temporal anti-aliasing ||| Antialiasing temporal
Motion blur ||| Desenfoque de movimiento
Motion blur limit ||| Límite del desenfoque de movimiento
Motion blur scale ||| Intensidad del desenfoque de movimiento
Gamma ||| Gamma
Sync interval ||| Intervalo de sincronización
Desired frame rate ||| Fotogramas deseados
Sun shadow quality ||| Calidad de sombras del sol
Global illumination quality ||| Calidad de la iluminación global
Graphics quality preset ||| Ajuste de calidad gráfica
Lighting quality ||| Calidad de iluminación
Local shadow quality ||| Calidad de sombras locales
Mirror quality ||| Calidad de espejos
Particle quality ||| Calidad de partículas
Reflection quality ||| Calidad de reflejos
Subsurface scattering ||| Dispersión subsuperficial
Tessellation ||| Teselado
Texture quality ||| Calidad de texturas
Volumetrics quality ||| Calidad de efectos volumétricos
Water quality ||| Calidad del agua
Light through thin surfaces ||| Luz a través de superficies finas
Ray-tracing structure quality ||| Calidad de la estructura de trazado
Damage models ||| Modelos de daños
Decal quality ||| Calidad de calcomanías
Decoration texture shift ||| Desplazamiento de texturas de decoración
Deep surface quality ||| Calidad de superficies profundas
Sun screen-space shadows ||| Sombras del sol en pantalla
Fur display quality ||| Calidad del pelaje
Grass detail distance ||| Distancia de detalle de la hierba
Hair memory budget ||| Memoria del pelo
Hair simulation quality ||| Calidad de simulación del pelo
Object detail distance ||| Distancia de detalle de objetos
Texture distance, all ||| Distancia de texturas, todas
Texture distance, high mat ||| Distancia de texturas, materiales altos
Texture distance, medium mat ||| Distancia de texturas, materiales medios
Texture distance, low mat ||| Distancia de texturas, materiales bajos
Texture distance, buildings ||| Distancia de texturas, edificios
Texture distance, objects ||| Distancia de texturas, objetos
Texture distance, HD models ||| Distancia de texturas, modelos HD
Texture distance, lone HD ||| Distancia de texturas, HD sueltos
Texture distance, distant ||| Distancia de texturas, lejanas
Texture distance, far 1 ||| Distancia de texturas, lejos 1
Texture distance, far 2 ||| Distancia de texturas, lejos 2
Texture distance, far 3 ||| Distancia de texturas, lejos 3
Texture distance, far 4 ||| Distancia de texturas, lejos 4
Small object cull size ||| Tamaño de descarte de objetos pequeños
Texture upgrades a frame ||| Mejoras de texturas por fotograma
Texture streaming quality ||| Calidad del streaming de texturas
Lens flare resolution shift ||| Desplazamiento de resolución de destellos
People texture limit ||| Límite de texturas de personas
People props texture limit ||| Límite de texturas de accesorios
Parallax occlusion quality ||| Calidad de oclusión por paralaje
Ray-traced sun shadows ||| Sombras del sol con trazado de rayos
Ray-traced local shadows ||| Sombras locales con trazado de rayos
Ray-traced distant lights ||| Luces lejanas con trazado de rayos
Ray-traced moving shadows ||| Sombras en movimiento con trazado de rayos
See-through shadow quality ||| Calidad de sombras transparentes
Tinted see-through shadows ||| Sombras transparentes tintadas
Grass shadows ||| Sombras de la hierba
Long shadows ||| Sombras largas
Particle shadows ||| Sombras de partículas
Soft shadows ||| Sombras suaves
Sharpening strength (adv.) ||| Intensidad de nitidez (avanzado)
Screen-space samples ||| Muestras en pantalla
Transfer queues ||| Colas de transferencia
Tree quality ||| Calidad de árboles
Tree tessellation ||| Teselado de árboles
Imposter quality ||| Calidad de impostores
Vehicle detail bias ||| Sesgo de detalle de vehículos
Vehicle texture limit ||| Límite de texturas de vehículos
High-detail vehicles ||| Vehículos de alto detalle
Volumetric lighting quality ||| Calidad de iluminación volumétrica
Volumetric full resolution ||| Efectos volumétricos a resolución completa
Water lighting quality ||| Calidad de iluminación del agua
Water reflection width ||| Ancho del reflejo del agua
Water reflection height ||| Alto del reflejo del agua
Water screen-space reflection ||| Reflejos del agua en pantalla
Water simulation quality ||| Calidad de simulación del agua
Water wave simulation ||| Simulación de olas
Water tessellation ||| Teselado del agua
Weapon texture limit ||| Límite de texturas de armas
Height-map shadow quality ||| Calidad de sombras del mapa de alturas
Map multisampling ||| Multimuestreo del mapa
Variable-rate shading ||| Sombreado de tasa variable
Time-of-day quality ||| Calidad del ciclo día-noche
Texture level bias ||| Sesgo de niveles de textura
1. Get the runner ||| 1. Obtener el runner
2. Play ||| 2. Jugar
3. Game settings ||| 3. Ajustes del juego
Show in Finder ||| Mostrar en Finder
Launch options ||| Opciones de inicio
F10 (fn+F10 on a Mac keyboard) shows the settings menu over the game: resolution, upscaler, frame generation and more, kept for the next launch. ||| F10 (fn+F10 en un teclado Mac) muestra el menú de ajustes sobre el juego: resolución, escalado, generación de fotogramas y más, guardados para el próximo inicio.
First launch only: the runner translates the game's shaders, which can take several minutes, and the first minutes in the world are slower. ||| Solo el primer inicio: el runner traduce los shaders del juego, lo que puede tardar varios minutos, y los primeros minutos en el mundo van más lentos.
# ---- v3.0.0 interface
General ||| General
Play ||| Jugar
Library ||| Biblioteca
More ||| Más
Collapse menu ||| Contraer menú
Expand menu ||| Expandir menú
Hide runner pages ||| Ocultar páginas de runners
Show runner pages ||| Mostrar páginas de runners
Current ||| Actual
What changed in each version of the launcher for macOS, newest first. ||| Qué cambió en cada versión del launcher para macOS, de la más reciente a la más antigua.
The save folder of each runner, found in its Wine prefix. Each runner keeps its own saves. ||| La carpeta de partidas guardadas de cada runner, encontrada en su prefijo de Wine. Cada runner guarda sus propias partidas.
Found automatically in the runner's Wine prefix: drive_c/users/<user>/AppData/Local/<runner>/data/<TITLE_ID>/saves (victory, macbox or winmac, by runner). Each runner keeps its own saves. The folder cannot be changed here. ||| Se encuentra automáticamente en el prefijo de Wine del runner: drive_c/users/<user>/AppData/Local/<runner>/data/<TITLE_ID>/saves (victory, macbox o winmac, según el runner). Cada runner guarda sus propias partidas. La carpeta no se puede cambiar aquí.
Game settings ||| Ajustes del juego
Recommended Runners for now ||| Runners recomendados por ahora
16 or 18 GB ||| 16 o 18 GB
24 GB or more ||| 24 GB o más
Palmera (experimental) ||| Palmera (experimental)
More Apple Silicon runners as they become playable on a Mac. ||| Más runners para Apple Silicon a medida que se puedan jugar en Mac.
Mods, once an Apple Silicon runner loads them. ||| Mods, en cuanto un runner para Apple Silicon los cargue.
A notarized app, so macOS opens it without asking. ||| Una app notarizada, que macOS abre sin preguntar.
Leaderboard ||| Clasificación
Milestone ||| Hito
Best FPS ||| Mejor FPS
Score ||| Puntuación
Launcher ||| Launcher
Game ||| Juego
Launcher updates ||| Actualizaciones del launcher
Logs and release notes stay in English. ||| Los registros y las notas de versión siguen en inglés.
Review Before Build ||| Revisar antes de compilar
Pre-launch Tips ||| Consejos antes de jugar
Questions & Requests? ||| ¿Preguntas y peticiones?
Quit Americas Launcher? ||| ¿Salir de Americas Launcher?
Choose the Game Folder in Settings and the game's own picture shows here. ||| Elige la carpeta del juego en Ajustes y aquí aparecerá la imagen del propio juego.
xbs_splash.png was not found in the Game Folder. ||| No se encontró xbs_splash.png en la carpeta del juego.
Open GitHub ||| Abrir GitHub
# ---- uninstall
Uninstall ||| Desinstalar
Removes this runner's source and build from the launcher's folder. Your saves, data and settings stay. A copy you added yourself is never touched. ||| Elimina el código fuente y la compilación de este runner de la carpeta del lanzador. Tus partidas, datos y ajustes se conservan. Una copia que añadiste tú nunca se toca.
Remove {0} from the launcher's folder?\nYour saves, data and settings stay. ||| ¿Quitar {0} de la carpeta del lanzador?\nTus partidas, datos y ajustes se conservan.
{0} was uninstalled. Your saves and settings were kept. ||| {0} se desinstaló. Tus partidas y ajustes se conservaron.
The console the game sees. Series S runs fastest; Series X is more demanding (more CPU and memory). Takes effect at the next start. ||| La consola que ve el juego. La Series S es la más rápida; la Series X exige más (más CPU y memoria). Se aplica en el siguiente inicio.
# ---- welcome
Choose the game folder ||| Elegir la carpeta del juego
Recommended ||| Recomendado
Set up this runner ||| Configurar este runner
Skip ||| Omitir
Three quick steps. Every one can be skipped, and everything can be changed later in Settings. ||| Tres pasos rápidos. Cada uno se puede omitir y todo se cambia después en Ajustes.
Your language ||| Tu idioma
Where the game is ||| Dónde está el juego
The runner for Quick Play (MacBox GDK is recommended) ||| El runner para Quick Play (se recomienda MacBox GDK)
No game folder chosen yet. ||| Aún no se eligió la carpeta del juego.
Game folder: {0} ||| Carpeta del juego: {0}
# ---- game settings pop-up and larp tabs
Game Settings ||| Ajustes del juego
Close ||| Cerrar
Display ||| Pantalla
HUD and stats ||| HUD y estadísticas
Memory ||| Memoria
Quality ||| Calidad
Shadows ||| Sombras
Textures ||| Texturas
Upscaler ||| Escalador
Detail ||| Detalle
Latency ||| Latencia
HDR10 ||| HDR10
Menu ||| Menú
Other ||| Otros
Mouse ||| Ratón
Camera ||| Cámara
Vehicle ||| Vehículo
Controller ||| Mando
On-screen indicators ||| Indicadores en pantalla
Performance panels ||| Paneles de rendimiento
Small panel ||| Panel pequeño
Memory budgets ||| Presupuestos de memoria
Pipeline cache ||| Caché de pipelines
# ---- 3.4.0: game screen, play time, Save backups and library, Settings categories
Now playing ||| Jugando ahora
Back to launcher ||| Volver al lanzador
Stop game ||| Detener juego
Stopping… ||| Deteniendo…
This session ||| Esta sesión
Total play time ||| Tiempo de juego total
Started ||| Iniciado
Last save backup ||| Última copia de partidas
Shortcuts ||| Atajos
Back up saves ||| Copiar partidas
Saves folder ||| Carpeta de partidas
Runner folder ||| Carpeta del runner
Game folder ||| Carpeta del juego
Copy or save log ||| Copiar o guardar el registro
Session details ||| Detalles de la sesión
Live log ||| Registro en vivo
Type here to answer a question from the runner, then press Return. ||| Escribe aquí la respuesta a una pregunta del runner y pulsa Retorno.
Open game screen ||| Abrir pantalla de juego
Play is locked until this game is closed. ||| Play está bloqueado hasta que se cierre este juego.
Tip: WinMac has its own menu inside the game (F10). Settings changed here apply the next time the game starts. ||| Consejo: WinMac tiene su propio menú dentro del juego (F10). Los ajustes cambiados aquí se aplican la próxima vez que se inicie el juego.
Version ||| Versión
Console ||| Consola
None yet ||| Aún no
The game is not waiting for any input. ||| El juego no está esperando ninguna entrada.
That folder does not exist yet. ||| Esa carpeta aún no existe.
Stop the running game before starting another one. ||| Detén el juego en curso antes de iniciar otro.
Log copied and saved to {0} ||| Registro copiado y guardado en {0}
Could not save the log: {0} ||| No se pudo guardar el registro: {0}
Play time ||| Tiempo de juego
Nothing played yet. The time each runner runs shows here. ||| Aún no se ha jugado nada. Aquí aparecerá cuánto ha funcionado cada runner.
In all: {0} ||| En total: {0}
Running now ||| En curso
Last played {0} ||| Última partida {0}
{n0} h {n1} min ||| {n0} h {n1} min
{n0} h ||| {n0} h
{n0} min ||| {n0} min
less than a minute ||| menos de un minuto
Back up your progress, install saves and open the save folders. ||| Copia tu progreso, instala partidas y abre las carpetas de partidas.
Backups ||| Copias
Search saves ||| Buscar partidas
Selected save ||| Partida elegida
Pick a save from the list ||| Elige una partida de la lista
Install ||| Instalar
Export ||| Exportar
Import ||| Importar
Keep a runner's saves on this Mac as a save in this list ||| Guardar las partidas de un runner en este Mac como una partida de esta lista
Add a saves folder from anywhere (a backup, another Mac or PC) to this list ||| Añadir a esta lista una carpeta saves de cualquier sitio (una copia, otro Mac o PC)
Only saves made on this Mac can be deleted ||| Solo se pueden borrar las partidas creadas en este Mac
Saves from the saves folder of the launcher's GitHub repository, and the ones made on this Mac. Install puts the chosen save into a runner's saves folder; every VIctory based runner supports it. ||| Partidas de la carpeta saves del repositorio del lanzador en GitHub y las creadas en este Mac. Instalar pone la partida elegida en la carpeta de partidas de un runner; todos los runners basados en VIctory lo admiten.
On this Mac ||| En este Mac
Automatic backup: ON ||| Copia automática: ACTIVADA
Automatic backup: OFF ||| Copia automática: DESACTIVADA
Keeps your best save in {n0} backup slots. ||| Guarda tu mejor partida en {n0} ranuras de copia.
Open backups folder ||| Abrir carpeta de copias
Back up best save now ||| Copiar la mejor partida ahora
Best save now ||| Mejor partida ahora
No saves found yet. Start a runner and save the game once, or add a folder below. ||| Aún no se encontraron partidas. Inicia un runner y guarda la partida una vez, o añade una carpeta abajo.
Most progress, then newest ||| Más progreso, luego la más reciente
Newest, then most progress ||| La más reciente, luego más progreso
Only on start and after a game ||| Solo al iniciar y después de jugar
Every {n0} minutes ||| Cada {n0} minutos
Best save ||| Mejor partida
Check ||| Comprobación
Last check: {0} ||| Última comprobación: {0}
Saves found ||| Partidas encontradas
Add folder ||| Añadir carpeta
Add a saves folder the launcher does not know, e.g. a copy on another disk ||| Añadir una carpeta de partidas que el lanzador no conoce, p. ej. una copia en otro disco
No runner is installed yet. ||| Aún no hay ningún runner instalado.
No saves folder yet: {0}. ||| Aún sin carpeta de partidas: {0}.
A runner makes its saves folder (data/TITLE_ID/saves in its Wine prefix) the first time the game saves. ||| Un runner crea su carpeta de partidas (data/TITLE_ID/saves en su prefijo de Wine) la primera vez que el juego guarda.
Best ||| Mejor
Added folder ||| Carpeta añadida
Could not read: {0} ||| No se pudo leer: {0}
No saves folder found in {0} ||| No se encontró carpeta de partidas en {0}
No save slots in this folder yet. ||| Aún no hay ranuras de guardado en esta carpeta.
Last: {0} · {n0} save slot ||| Última: {0} · {n0} ranura
Last: {0} · {n0} save slots ||| Última: {0} · {n0} ranuras
Back up ||| Copiar
Take this folder off the list. Nothing is deleted. ||| Quitar esta carpeta de la lista. No se borra nada.
{n0} of {n1} ||| {n0} de {n1}
Backup history ||| Historial de copias
No backups yet ||| Aún no hay copias
The first one appears here after a runner has saved the game. ||| La primera aparecerá aquí cuando un runner haya guardado la partida.
Untitled save ||| Partida sin nombre
Manual ||| Manual
Auto ||| Auto
Locked ||| Fijada
Saved in game {0} · backed up {1} · {2} ||| Guardada en el juego {0} · copiada {1} · {2}
Saved in game {0} · backed up {1} · {2} · {3} ||| Guardada en el juego {0} · copiada {1} · {2} · {3}
backed up {0} · {1} ||| copiada {0} · {1}
Restore ||| Restaurar
Unlock ||| Soltar
Lock ||| Fijar
Put this save back into a runner's saves folder ||| Devolver esta partida a la carpeta de partidas de un runner
Let the rotation delete this backup when the slots are full ||| Dejar que la rotación borre esta copia cuando las ranuras estén llenas
Keep this backup: the rotation never deletes a locked backup ||| Conservar esta copia: la rotación nunca borra una copia fijada
Choose a saves folder, a runner's data folder, or the runner folder ||| Elige una carpeta saves, la carpeta de datos de un runner o la carpeta del runner
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID/saves, or the runner folder. ||| No se encontraron partidas en esa carpeta. Elige una carpeta saves, la carpeta data que contiene TITLE_ID/saves o la carpeta del runner.
Delete the backup "{0}" from {1}? This cannot be undone. ||| ¿Borrar la copia «{0}» del {1}? No se puede deshacer.
This backup is locked. ||| Esta copia está fijada.
Close the running game and wait for an install to finish before changing saves. ||| Cierra el juego en curso y espera a que termine una instalación antes de cambiar partidas.
No runner has a saves folder yet. Start a runner and save once, so its saves folder (data/TITLE_ID/saves) is made. ||| Ningún runner tiene aún carpeta de partidas. Inicia un runner y guarda una vez para que se cree su carpeta (data/TITLE_ID/saves).
Restore "{0}" into: ||| Restaurar «{0}» en:
Restore this save into {0}? ||| ¿Restaurar esta partida en {0}?
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| La partida actual se copia primero y luego se reemplaza. La carpeta reemplazada también se guarda como saves.replaced hasta la próxima restauración o instalación.
Cancel ||| Cancelar
Install "{0}" into: ||| Instalar «{0}» en:
Install this save into {0}? ||| ¿Instalar esta partida en {0}?
No installed runner has a saves folder yet. ||| Ningún runner instalado tiene aún carpeta de partidas.
Export the saves of: ||| Exportar las partidas de:
Choose the saves folder ||| Elige la carpeta saves
The folder must be named "saves". Choose the saves folder itself. ||| La carpeta debe llamarse «saves». Elige la propia carpeta saves.
A name for this save: ||| Un nombre para esta partida:
Delete the save "{0}" from this Mac? This cannot be undone. ||| ¿Borrar la partida «{0}» de este Mac? No se puede deshacer.
Loading the saves list... ||| Cargando la lista de partidas...
Could not load the saves list: {0} The last loaded list is still shown. ||| No se pudo cargar la lista de partidas: {0} Se sigue mostrando la última lista cargada.
Downloading {0}... ||| Descargando {0}...
Backing up {0}... ||| Copiando {0}...
Installed "{0}" into {1}. {2} ||| «{0}» instalada en {1}. {2}
Install failed: {0} ||| Falló la instalación: {0}
Saved "{0}" on this Mac. ||| «{0}» guardada en este Mac.
Could not save it: {0} ||| No se pudo guardar: {0}
Deleted "{0}". ||| «{0}» borrada.
Could not delete it: {0} ||| No se pudo borrar: {0}
Copied ||| Copiado
Copy path ||| Copiar ruta
The version you have, and when the launcher looks for a new one. ||| Tu versión y cuándo busca el lanzador una nueva.
This launcher is two or more releases behind. Update it: runners and fixes change quickly, and old versions stop working with them. ||| Este lanzador va dos o más versiones por detrás. Actualízalo: los runners y las correcciones cambian rápido y las versiones antiguas dejan de funcionar con ellos.
""";
}
