// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Mac;

// English text ||| Russian text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class MacLocalizer
{
    private const string RuData = """
# ---- sidebar and window
Github Page ||| Страница на GitHub
Home ||| Главная
Launch ||| Запуск
Save ||| Сохранения
Mods ||| Моды
Soon ||| Скоро
Coming soon: no Apple Silicon runner loads mods yet ||| Скоро: ни один раннер для Apple Silicon пока не загружает моды
Port Status ||| Статус порта
Runners ||| Раннеры
Settings ||| Настройки
Language ||| Язык
A new launcher update is available ||| Доступно обновление лаунчера
Questions & Requests?\nClick here ||| Вопросы и предложения?\nНажмите здесь
# ---- home
Welcome to Americas Launcher ||| Добро пожаловать в Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Установите раннер, выберите настройки и запустите свою копию игры. Лаунчер бесплатен и всегда останется бесплатным.
Quick Play ||| Быстрая игра
Change Settings, New Setup, Delete Setup ||| Изменить настройки, новая настройка, удалить настройку
Change Settings ||| Изменить настройки
New Setup ||| Новая настройка
Delete Setup ||| Удалить настройку
Set Up ||| Настроить
Check Update ||| Проверить обновления
Build ||| Собрать
▶  Play ||| ▶  Играть
Planned / Future Updates ||| Планируемые обновления
•  More Apple Silicon runners as they become playable on a Mac. ||| •  Больше раннеров для Apple Silicon, когда в них можно будет играть на Mac.
•  Mods, once an Apple Silicon runner loads them. ||| •  Моды, как только раннер для Apple Silicon начнёт их загружать.
Release Notes ||| Примечания к выпуску
Setup saved. Press Check Update. ||| Настройка сохранена. Нажмите «Проверить обновления».
Checking... ||| Проверка...
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| У этого Custom Runner ещё нет URL GitHub. Откройте шестерёнку > «Изменить настройки».
Up to date. ||| Актуально.
A new version is available. Press Update. ||| Доступна новая версия. Нажмите «Обновить».
Not installed yet. Press Update to download it, then Build. ||| Ещё не установлено. Нажмите «Обновить», чтобы скачать, затем «Собрать».
Could not check (offline or git missing). ||| Не удалось проверить (нет сети или не установлен git).
Could not check: {0} ||| Не удалось проверить: {0}
Runner: {0}. Check Update, Build, then Play. ||| Раннер: {0}. Проверить обновления, Собрать, затем Играть.
Set up once: pick a runner (MacBox GDK is recommended) and its settings. After that it is just Check Update, Build and Play. ||| Настройте один раз: выберите раннер (рекомендуется MacBox GDK) и его настройки. Дальше только «Проверить обновление», «Собрать» и «Играть».
This runner was removed: its GitHub repository was taken down. Set up Quick Play with another runner. ||| Этот раннер удалён: его репозиторий на GitHub закрыли. Настройте Быструю игру с другим раннером.
Update ||| Обновить
Save and finish setup ||| Сохранить и завершить настройку
Save and close ||| Сохранить и закрыть
# ---- launch
Before you launch ||| Перед запуском
Before the game starts: ||| Перед стартом игры:
• Warning: BareMetalVI on a Mac with 16 GB does not fit the open world in memory yet. The GPU runs out of memory as the world loads, and macOS can restart the whole Mac (kernel panic). Save your work in other apps first. ||| • Внимание: BareMetalVI на Mac с 16 ГБ пока не помещает открытый мир в память. При загрузке мира GPU исчерпывает память, и macOS может перезагрузить весь Mac (kernel panic). Сначала сохраните работу в других программах.
• The first start compiles the game's shaders and can take several minutes. Later starts are faster. ||| • Первый запуск компилирует шейдеры игры и может занять несколько минут. Следующие запуски быстрее.
• Warning: this runner is made for an Apple M3 or newer with 24 GB or more. On this Mac it starts anyway, untested: it may crash, show a black screen or run very slowly. ||| • Внимание: этот раннер создан для Apple M3 или новее с 24 ГБ или больше. На этом Mac он всё равно запустится, но не проверен: возможны вылеты, чёрный экран или очень низкая скорость.
• Using each runner's recommended settings is advised. You can see them and what they do in Settings. ||| • Советуем рекомендуемые настройки каждого раннера. Их и что они делают видно в Настройках.
Start the game now? ||| Запустить игру сейчас?
Launch options for this runner ||| Параметры запуска для этого раннера
Rename this Custom Runner ||| Переименовать этот свой раннер
Runner Status ||| Статус раннера
Please select a runner ||| Выберите раннер
Runner Settings ||| Настройки раннера
Upscaler: Game ||| Апскейлер: игры
↻  Update Source ||| ↻  Обновить исходники
Download or update the runner's source with git. Nothing is built or run. ||| Скачать или обновить исходный код раннера через git. Ничего не собирается и не запускается.
Install / Update ||| Установить / Обновить
▶  Launch Game ||| ▶  Запустить игру
■  Stop Game ||| ■  Остановить игру
⏱  Benchmark ||| ⏱  Бенчмарк
⚙  Build ||| ⚙  Собрать
Runs the runner's own benchmark: the game passes its menus by itself, stands still, measures 120 world frames after 60 warm-up frames and closes. About 7 minutes on a 16 GB M1 Pro. Results are saved in Application Support/AmericasLauncher/bench. ||| Запускает собственный бенчмарк раннера: игра сама проходит меню, персонаж стоит, измеряются 120 кадров в мире после 60 кадров прогрева, и игра закрывается. Около 7 минут на M1 Pro с 16 ГБ. Результаты сохраняются в Application Support/AmericasLauncher/bench.
Emulator version: - ||| Версия эмулятора: -
Emulator version: not installed ||| Версия эмулятора: не установлена
Emulator version: {0} ||| Версия эмулятора: {0}
Source: {0} · not built yet ||| Исходники: {0} · ещё не собрано
Source: {0} · built: {1} ||| Исходники: {0} · собрано: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| Папка игры и exe-файл игры не выбраны. Выберите их в настройках.
Click 'Update Source', then 'Build' first. ||| Сначала нажмите «Обновить код», затем «Собрать».
Click 'Install / Update' first. ||| Сначала нажмите «Установить / обновить».
Send ||| Отправить
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Нажмите, чтобы переключать Xbox Series X, Xbox Series S и ВЫКЛ для этого раннера.
This runner has no console selection. ||| У этого раннера нет выбора консоли.
Click to cycle the upscaler this runner offers: the game's own, AMD FSR, or Off. MetalFX is not offered by any Mac runner yet. ||| Нажмите, чтобы переключать апскейлер раннера: встроенный в игру, AMD FSR или выключен. MetalFX пока не предлагает ни один раннер для Mac.
This runner has no upscaler choice. ||| У этого раннера нет выбора апскейлера.
Memory: auto ({0}) ||| Память: авто ({0})
Memory: {0} ||| Память: {0}
Ray tracing: ON ||| Трассировка лучей: ВКЛ
Ray tracing: OFF ||| Трассировка лучей: ВЫКЛ
Click to turn the game's ray tracing on or off for this runner. Off stops building the ray-tracing structures: faster and lighter on memory, without ray-traced shadows and reflections. It applies at the next start. ||| Нажмите, чтобы включить или выключить трассировку лучей игры для этого раннера. Выключено: структуры для трассировки не строятся, игра быстрее и легче для памяти, но без трассированных теней и отражений. Действует со следующего запуска.
Click to cycle the memory profile of this runner's recommended settings: auto (by this Mac's memory) or a Mac size. Smaller profiles cap textures and the window and keep the game's memory tighter. Picking a size also sets the Xbox profile its project pairs with it. ||| Нажмите, чтобы переключать профиль памяти рекомендуемых настроек этого раннера: авто (по памяти этого Mac) или размер Mac. Меньшие профили ограничивают текстуры и окно и держат память игры плотнее. Выбор размера также ставит профиль Xbox, с которым его сочетает проект раннера.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Жёлтый: в репозитории есть новые исходники («Обновить исходники») или они скачаны, но ещё не собраны («Собрать»).
Yellow: Runner is installed, but an update is available. ||| Жёлтый: раннер установлен, но доступно обновление.
Black: Runner is not built yet. ||| Чёрный: раннер ещё не собран.
Black: Runner is not installed yet. ||| Чёрный: раннер ещё не установлен.
{0} — Apple Silicon ||| {0} — Apple Silicon
# ---- save page
Only VIctory based runners support this page (Custom Runners built from VIctory). ||| Эту страницу поддерживают только раннеры на основе VIctory (свои раннеры, собранные из VIctory).
Save folder ||| Папка сохранений
Found automatically in the runner's Wine prefix: drive_c/users/<user>/AppData/Local/victory/data/<TITLE_ID>/saves. Each runner keeps its own saves. The folder cannot be changed here. ||| Находится автоматически в Wine-префиксе раннера: drive_c/users/<user>/AppData/Local/victory/data/<TITLE_ID>/saves. У каждого раннера свои сохранения. Изменить папку здесь нельзя.
Open save folder ||| Открыть папку сохранений
Refresh ||| Обновить
Runner: none installed yet. ||| Раннер: пока ни одного не установлено.
Runner: {0} ||| Раннер: {0}
Could not open the folder: {0} ||| Не удалось открыть папку: {0}
No save folder yet. Install a VIctory based runner and run the game once; the folder is created automatically. ||| Папки сохранений пока нет. Установите раннер на основе VIctory и запустите игру один раз: папка создастся автоматически.
No save folder yet. Play with this runner and save once (run the game once); the folder is created automatically. ||| Папки сохранений пока нет. Поиграйте с этим раннером и сохранитесь один раз: папка создастся автоматически.
# ---- port status
Data:  ||| Данные: 
, else  |||, иначе 
Loading... ||| Загрузка...
Overall progress · closest effort to playable ||| Общий прогресс · ближайший к играбельности проект
Top 3 avg: --% ||| Среднее топ-3: --%
Top 3 avg: {0}% · Reached: {1} ||| Среднее топ-3: {0}% · Достигнуто: {1}
✓ Reached ||| ✓ Достигнуто
Pending ||| Ожидается
Story progress ||| Прогресс сюжета
Rendering ||| Рендеринг
Performance ||| Производительность
Stability ||| Стабильность
Mac runners ||| Раннеры для Mac
What changed ||| Что изменилось
Click any runner to open its GitHub repository in your browser. ||| Нажмите на любой раннер, чтобы открыть его репозиторий GitHub в браузере.
Repository blocked (DMCA): installed copies still launch, updates fail ||| Репозиторий заблокирован (DMCA): установленная копия запускается, обновления не работают
Runners can be taken down from GitHub at any moment (for example by DMCA requests), and many already have been. A runner listed here may stop downloading or updating without warning; keep a copy of the one that works for you. ||| Раннеры могут исчезнуть с GitHub в любой момент (например, из-за DMCA-запросов), и многие уже исчезли. Раннер из списка может без предупреждения перестать скачиваться или обновляться; сохраните копию того, что у вас работает.
Open GitHub ↗ ||| Открыть GitHub ↗
Failed to load: {0} ||| Не удалось загрузить: {0}
Updated ||| Обновлено
Updated: {0} ||| Обновлено: {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Настройте папку игры, путь к exe, хранилище и обновления лаунчера.
Check for Updates ||| Проверить обновления
Auto Update: OFF ||| Автообновление: ВЫКЛ
Auto Update: ON ||| Автообновление: ВКЛ
On: a new version is installed as soon as the launcher opens. ||| Включено: новая версия устанавливается сразу при открытии лаунчера.
Current version ||| Текущая версия
Current version: v{0} ||| Текущая версия: v{0}
Update Now ||| Обновить сейчас
Open Release ||| Открыть релиз
Checking for updates... ||| Проверка обновлений...
You are up to date (v{0}). ||| У вас актуальная версия (v{0}).
Update available: {0} (current: v{1}). ||| Доступно обновление: {0} (текущая: v{1}).
Could not check for updates: {0} ||| Не удалось проверить обновления: {0}
Update {0} found, but the launcher is not running from its app, so it cannot replace itself. ||| Найдено обновление {0}, но лаунчер запущен не из приложения, поэтому не может заменить себя.
Update {0} found, but its download is not ready yet. ||| Найдено обновление {0}, но файл для загрузки ещё не готов.
Updating to {0}... the launcher restarts by itself. ||| Обновление до {0}... лаунчер перезапустится сам.
Updating to {0}: {1} ||| Обновление до {0}: {1}
Update failed: {0} ||| Не удалось обновиться: {0}
Game Folder ||| Папка игры
Select Game Folder ||| Выбрать папку игры
Game Executable ||| Исполняемый файл игры
Select Game Exe ||| Выбрать exe игры
Custom Runners ||| Свои раннеры
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Три слота для ваших раннеров. Введите URL репозитория GitHub без «.git» в конце. Пример: https://github.com/Marvisak/VIctory
1. Custom Runner 1 ||| 1. Свой раннер 1
2. Custom Runner 2 ||| 2. Свой раннер 2
3. Custom Runner 3 ||| 3. Свой раннер 3
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Очищено. Кнопки этого раннера отключены, пока не указан адрес GitHub.
Saved: {0} ||| Сохранено: {0}
Recommended Settings ||| Рекомендуемые настройки
Each runner's own project recommends settings for how to run the game. They are applied every time you launch. Your own Launch Options below win over them. On Apple Silicon a runner's general recommendations are used. ||| Проект каждого раннера рекомендует настройки для запуска игры. Они применяются при каждом запуске. Ваши параметры запуска ниже имеют приоритет. На Apple Silicon используются общие рекомендации раннера.
Recommended settings: ON ||| Рекомендуемые настройки: ВКЛ
Recommended settings: OFF ||| Рекомендуемые настройки: ВЫКЛ
Game Settings (F10 menu) ||| Настройки игры (меню F10)
The options of the runner's settings menu over the game (F10, or fn+F10 on a Mac keyboard). They are saved to the same settings.ini the menu writes, so what you pick here is what the game starts with, and a change made in the menu shows here next time. "default" leaves the runner's own choice. Hover over an option for what it does. ||| Параметры меню настроек раннера поверх игры (F10, или fn+F10 на клавиатуре Mac). Они сохраняются в тот же settings.ini, который пишет меню: что выберете здесь, с тем игра и запустится, а изменение в меню появится здесь в следующий раз. «default» оставляет выбор самого раннера. Наведите на параметр, чтобы увидеть, что он делает.
This runner has no settings menu. ||| У этого раннера нет меню настроек.
Resolution ||| Разрешение
Frame-rate cap ||| Ограничение кадров
Upscaler mode ||| Режим апскейла
Upscaler (MetalFX) ||| Апскейлер (MetalFX)
Frame generation ||| Генерация кадров
FG motion clean-up ||| Очистка движения для FG
Window scaling ||| Масштабирование окна
Frame-rate counter ||| Счётчик кадров
What it does: ||| Что делает:
When to turn it on: ||| Когда включать:
Variables passed while it is on: ||| Переменные, которые передаются, пока он включён:
Render targets are made over the game's own memory, as on the console, instead of memory of their own. ||| Render target'ы создаются поверх собственной памяти игры, как на консоли, а не в отдельной памяти.
Leaves the 3 finest levels of large sampled textures out of GPU memory (up to 4). Each level left out saves about 3/4 of such a texture; close-up textures look blurrier. ||| Не держит в памяти GPU 3 самых мелких уровня больших семплируемых текстур (до 4). Каждый убранный уровень экономит около 3/4 такой текстуры; текстуры вблизи выглядят размытее.
The smallest texture side (in pixels) MACBOX_TEXTURE_DROP_TOP_MIP applies to; without it 1024. ||| Наименьшая сторона текстуры (в пикселях), к которой применяется MACBOX_TEXTURE_DROP_TOP_MIP; без неё 1024.
Private textures get memory of their exact size instead of shared heaps, and staging heaps are 64 MB: nothing held by half-empty heaps. ||| Приватные текстуры получают память точно своего размера вместо общих куч, а промежуточные кучи имеют 64 МБ: полупустые кучи ничего не держат.
Render targets the game builds from scattered 64 KB pieces go over its memory too, laid out linearly. ||| Render target'ы, которые игра собирает из разбросанных кусков по 64 КБ, тоже ложатся поверх её памяти, линейно.
Joins neighbouring 64 KB pieces of the game's memory so more render targets fit over it (about 220 MB). If the game keeps crashing at the same place, set it to 0. ||| Объединяет соседние куски памяти игры по 64 КБ, чтобы поверх неё помещалось больше render target'ов (примерно 220 МБ). Если игра каждый раз падает в одном и том же месте, поставьте 0.
The compute copies of depth buffers go over the game's memory too (about 77 MB). ||| Вычислительные копии буферов глубины тоже ложатся поверх памяти игры (примерно 77 МБ).
The game's budget for streamed textures and geometry, in MB (the console's is 3977). Less saves memory, but walls and detail can load late or not at all; the world does not load below about 1600. ||| Бюджет игры на текстуры и геометрию из стриминга, в МБ (на консоли 3977). Меньше экономит память, но стены и детали могут появляться поздно или не появляться вовсе; ниже примерно 1600 мир не загружается.
The size the game renders its frame at. ||| Размер, в котором игра рендерит кадр.
Keeps at most 32 MB of textures nothing uses for reuse, and lets them go after 30 frames. ||| Держит для повторного использования не более 32 МБ текстур, которые ничто не использует, и отпускает их через 30 кадров.
Keeps the game's shader containers on disk until they are needed, so the runner's own memory stays flat instead of growing. ||| Держит контейнеры шейдеров игры на диске, пока они не понадобятся, так что собственная память раннера не растёт.
Shaders mark the textures they read, so textures left empty until first use are made. Without it the screen can turn white and cutscenes stop. ||| Шейдеры отмечают текстуры, которые читают, поэтому текстуры, пустые до первого использования, создаются. Без этого экран может стать белым, а катсцены остановиться.
Shaders mark the memory pages they write, so their results go back to the game. ||| Шейдеры отмечают страницы памяти, в которые пишут, поэтому их результаты возвращаются в игру.
This runner has no recommended settings. ||| У этого раннера нет рекомендуемых настроек.
Launch Options ||| Параметры запуска
Extra settings for each runner. Used every time it starts. Saved automatically. ||| Дополнительные настройки для каждого раннера. Применяются при каждом запуске. Сохраняются автоматически.
RUNNER ||| РАННЕР
EXTRA ARGUMENTS ||| ДОПОЛНИТЕЛЬНЫЕ АРГУМЕНТЫ
Added after the runner's own arguments, e.g. --console series-s ||| Добавляются после собственных аргументов раннера, например --console series-s
ENVIRONMENT VARIABLES ||| ПЕРЕМЕННЫЕ СРЕДЫ
Name ||| Имя
Value ||| Значение
Remove ||| Удалить
None yet. Add one, or paste a list of NAME=value lines. ||| Пока нет. Добавьте переменную или вставьте список строк вида NAME=value.
+ Add ||| + Добавить
Add a variable ||| Добавить переменную
Paste list ||| Вставить список
Add NAME=value lines from the clipboard ||| Добавить строки NAME=value из буфера обмена
Copy list ||| Копировать список
Copy these variables as NAME=value lines ||| Скопировать эти переменные как строки NAME=value
Remove all ||| Удалить все
Remove every variable for this runner ||| Удалить все переменные этого раннера
Storage & Cache ||| Хранилище и кэш
Cool Start (Reset) ||| Cool Start (сброс)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Удалить все раннеры, кэш и локальные файлы Americas Launcher, чтобы начать с чистого листа
Clear All Caches ||| Очистить все кэши
Delete every runner's shader and pipeline cache. Runners, the lifted title and saves are kept ||| Удалить кэш шейдеров и конвейеров всех раннеров. Раннеры, лифт игры и сохранения остаются
There are no caches to clear. ||| Кэшей для очистки нет.
Delete {0} of caches?\n\n{1}\n\nClose the game first. Runners, the lifted title and saves are kept. The next start compiles the shaders again, so it will be slow for a while. ||| Удалить {0} кэшей?\n\n{1}\n\nСначала закройте игру. Раннеры, лифт игры и сохранения остаются. При следующем запуске шейдеры будут компилироваться заново, поэтому какое-то время игра будет работать медленно.
Cleared {0} of caches. Could not delete:\n{1} ||| Очищено {0} кэшей. Не удалось удалить:\n{1}
Cleared {0} of caches. ||| Очищено {0} кэшей.
Refresh Sizes ||| Обновить размеры
Custom Directories ||| Пользовательские папки
Runners Folder ||| Папка раннеров
Browse... ||| Обзор...
Reset ||| Сбросить
Pipeline Cache ||| Кэш конвейеров
The folder with amd_fidelityfx_upscaler_dx12.dll (AMD FidelityFX SDK, Kits/FidelityFX/signedbin) ||| Папка с amd_fidelityfx_upscaler_dx12.dll (AMD FidelityFX SDK, Kits/FidelityFX/signedbin)
Apple's Game Porting Toolkit .dmg, needed for the first setup of a Mac runner ||| .dmg Game Porting Toolkit от Apple, нужен для первой настройки раннера для Mac
Pipeline / Shader Cache ||| Кэш конвейеров / шейдеров
Delete Cache ||| Удалить кэш
Installed Runners ||| Установленные раннеры
Delete ||| Удалить
Review Before Build: OFF ||| Проверка перед сборкой: ВЫКЛ
Review Before Build: ON ||| Проверка перед сборкой: ВКЛ
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Разделяет «Установить / Обновить» на «Обновить исходники» (скачивает раннер через git, ничего не собирает и не запускает) и «Собрать» (собирает скачанные исходники без обновления), чтобы новый код раннера можно было проверить до сборки.
# ---- dialogs
No ||| Нет
OK ||| OK
Yes ||| Да
# ---- v2.1: sidebar, Folders page, Settings right column
Update Available ||| Доступно обновление
Folders ||| Папки
New ||| Новое
Buy me a coffee ||| Купи мне кофе
Quit ||| Выйти
The folder each runner is downloaded and built in. Add local folder uses a copy you already have (git checkout); Move folder moves the runner somewhere else, such as another disk. Paths cannot have spaces: Wine's build breaks on them. ||| Папка, в которую каждый раннер загружается и собирается. «Добавить локальную папку» берёт копию, которая у вас уже есть (git checkout); «Переместить папку» переносит раннер в другое место, например на другой диск. В путях не может быть пробелов: на них ломается сборка Wine.
Folder: {0} ||| Папка: {0}
Folder not found ||| Папка не найдена
Local folder (linked from the runners folder) ||| Локальная папка (ссылка из папки раннеров)
Not installed ||| Не установлен
Downloaded, not built ||| Загружен, не собран
Build: {0} ||| Сборка: {0}
Add local folder ||| Добавить локальную папку
Move folder ||| Переместить папку
Open folder ||| Открыть папку
A folder is being moved. ||| Папка ещё перемещается.
Wait until the install or update ends. ||| Подождите, пока закончится установка или обновление.
Stop the game first. ||| Сначала остановите игру.
Choose the folder with {0} ||| Выберите папку с {0}
Choose where to move {0} ||| Выберите, куда переместить {0}
The path has a space. Wine's build breaks on paths with spaces: pick or rename a folder without them. ||| В пути есть пробел. Сборка Wine ломается на путях с пробелами: выберите или переименуйте папку без них.
This folder is not a git checkout, so Update cannot check it. Use it anyway? ||| Эта папка не git checkout, поэтому обновление не сможет её проверить. Всё равно использовать?
The runner's current folder is kept, renamed to {0}. Continue? ||| Текущая папка раннера будет сохранена под именем {0}. Продолжить?
Could not use the folder: {0} ||| Не удалось использовать папку: {0}
{0} already exists. Remove it or pick another folder. ||| {0} уже существует. Удалите её или выберите другую папку.
Could not move the folder: {0} ||| Не удалось переместить папку: {0}
Launcher Language ||| Язык лаунчера
Show Pre-launch Tips: ON ||| Советы перед запуском: ВКЛ
Show Pre-launch Tips: OFF ||| Советы перед запуском: ВЫКЛ
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| Показывает советы перед стартом игры. Выключите, чтобы пропускать это окно; включить снова можно здесь в любой момент.
Render targets get memory of their own instead of going over the game's memory (about 1 GB more memory). ||| Render target'ы получают отдельную память вместо памяти игры (примерно на 1 ГБ больше памяти).
Render targets are not laid over scattered pieces of the game's memory: in tests that overwrote the game's own data. ||| Render target'ы не кладутся поверх разбросанных кусков памяти игры: в тестах это перезаписывало собственные данные игры.
Pieces of the game's memory are not joined for render targets: in tests the game then read garbage and crashed. ||| Куски памяти игры не объединяются для render target'ов: в тестах игра тогда читала мусор и вылетала.
The compute copies of depth buffers get memory of their own. ||| Вычислительные копии буферов глубины получают отдельную память.
GPU memory the game has not touched for a while stays in place, as in the tested run. ||| GPU-память, которой игра давно не касалась, остаётся на месте, как в проверенном запуске.
Picture ||| Изображение
Ray tracing and shadows ||| Трассировка и тени
Lighting and effects ||| Освещение и эффекты
Textures and detail ||| Текстуры и детализация
Water and volumetrics ||| Вода и объёмные эффекты
Controls ||| Управление
Output ||| Вывод
Upscaling ||| Масштабирование
Frames ||| Кадры
Keyboard, mouse and trackpad ||| Клавиатура, мышь и трекпад
Untested: the title reads these, their effect on a Mac is not known yet ||| Не проверены: игра их читает, но как они действуют на Mac, пока неизвестно
Takes effect at once ||| Действует сразу
Takes effect at the next start ||| Действует со следующего запуска
Size and frame rate: launch variables, saved in this runner's launch options (over its recommended settings) ||| Размер и частота кадров: переменные запуска, сохранённые в параметрах запуска этого раннера (важнее рекомендованных)
Graphics preset ||| Пресет графики
Skip probe resolve ||| Пропуск resolve зондов
The title's output size (its display modes on the Series S profile); it renders two thirds of it a side. A new size translates shaders again on its first starts. ||| Размер вывода игры (её режимы экрана в профиле Series S); она рисует две трети от него по каждой стороне. Новый размер на первых запусках заново переводит шейдеры.
The title's output size (its display modes on the Series S profile); it renders two thirds of it a side. A new size translates shaders again on its first starts. Also sets the smaller UI memory pool that goes with it. Needs a graphics preset. ||| Размер вывода игры (её режимы экрана в профиле Series S); она рисует две трети от него по каждой стороне. Новый размер на первых запусках заново переводит шейдеры. Также ставит меньший пул памяти интерфейса под этот размер. Нужен пресет графики.
How often the layer hands the title a frame. A graphics preset of cap or lower also holds the title itself to 30. ||| Как часто слой отдаёт игре кадр. Пресет графики cap или ниже и саму игру держит на 30.
The size the title draws before MetalFX scales it up: quality is the title's own (two thirds a side), balanced 58 %. ||| Размер, в котором игра рисует картинку перед масштабированием MetalFX: quality — собственный размер игры (две трети по стороне), balanced — 58 %.
The 3D picture's size as a part of the output size, which MetalFX scales up: quality 0.67, balanced 0.58, performance 0.5, ultra performance 0.33 a side. ||| Размер 3D-картинки как доля размера вывода, которую MetalFX масштабирует: quality 0,67, balanced 0,58, performance 0,5, ultra performance 0,33 по стороне.
cap: 30 FPS and no motion blur. shadows: cap plus smaller shadows. low: shadows plus lower lighting, reflections, water and detail. ultralow: low plus shorter grass and detail distance. inspect: only logs the title's defaults. ||| cap: 30 FPS и без размытия в движении. shadows: cap плюс меньшие тени. low: shadows плюс упрощённое освещение, отражения, вода и детали. ultralow: low плюс меньшая дальность травы и деталей. inspect: только пишет в лог настройки игры по умолчанию.
1 skips one ambient lighting pass (the screen probes' temporal resolve) for speed. ||| 1 пропускает один проход фонового освещения (временной resolve экранных зондов) ради скорости.
File: {0} ||| Файл: {0}
Not saved: {0} ||| Не сохранено: {0}
Start the game once with this runner: it writes the file with every option. It will be at: {0} ||| Запустите игру с этим раннером один раз: он запишет файл со всеми параметрами. Файл будет здесь: {0}
Render scale (title's) ||| Масштаб рендеринга (игры)
Temporal anti-aliasing ||| Временное сглаживание
Motion blur ||| Размытие в движении
Motion blur limit ||| Предел размытия в движении
Motion blur scale ||| Сила размытия в движении
Gamma ||| Гамма
Sync interval ||| Интервал синхронизации
Desired frame rate ||| Желаемая частота кадров
Sun shadow quality ||| Качество теней от солнца
Global illumination quality ||| Качество глобального освещения
Graphics quality preset ||| Пресет качества графики
Lighting quality ||| Качество освещения
Local shadow quality ||| Качество теней от ламп
Mirror quality ||| Качество зеркал
Particle quality ||| Качество частиц
Reflection quality ||| Качество отражений
Subsurface scattering ||| Подповерхностное рассеивание
Tessellation ||| Тесселяция
Texture quality ||| Качество текстур
Volumetrics quality ||| Качество объёмных эффектов
Water quality ||| Качество воды
Light through thin surfaces ||| Свет сквозь тонкие поверхности
Ray-tracing structure quality ||| Качество структуры трассировки
Damage models ||| Модели повреждений
Decal quality ||| Качество декалей
Decoration texture shift ||| Сдвиг текстур декора
Deep surface quality ||| Качество глубоких поверхностей
Sun screen-space shadows ||| Экранные тени от солнца
Fur display quality ||| Качество меха
Grass detail distance ||| Дальность деталей травы
Hair memory budget ||| Память для волос
Hair simulation quality ||| Качество симуляции волос
Object detail distance ||| Дальность деталей объектов
Texture distance, all ||| Дальность текстур, все
Texture distance, high mat ||| Дальность текстур, высокие материалы
Texture distance, medium mat ||| Дальность текстур, средние материалы
Texture distance, low mat ||| Дальность текстур, низкие материалы
Texture distance, buildings ||| Дальность текстур, здания
Texture distance, objects ||| Дальность текстур, объекты
Texture distance, HD models ||| Дальность текстур, HD-модели
Texture distance, lone HD ||| Дальность текстур, отдельные HD
Texture distance, distant ||| Дальность текстур, дальние
Texture distance, far 1 ||| Дальность текстур, далеко 1
Texture distance, far 2 ||| Дальность текстур, далеко 2
Texture distance, far 3 ||| Дальность текстур, далеко 3
Texture distance, far 4 ||| Дальность текстур, далеко 4
Small object cull size ||| Размер отсечения мелких объектов
Texture upgrades a frame ||| Обновлений текстур за кадр
Texture streaming quality ||| Качество потоковых текстур
Lens flare resolution shift ||| Сдвиг разрешения бликов
People texture limit ||| Предел текстур людей
People props texture limit ||| Предел текстур вещей людей
Parallax occlusion quality ||| Качество параллакса
Ray-traced sun shadows ||| Трассированные тени от солнца
Ray-traced local shadows ||| Трассированные тени от ламп
Ray-traced distant lights ||| Трассированные дальние огни
Ray-traced moving shadows ||| Трассированные тени движущихся объектов
See-through shadow quality ||| Качество теней прозрачных поверхностей
Tinted see-through shadows ||| Цветные тени прозрачных поверхностей
Grass shadows ||| Тени травы
Long shadows ||| Длинные тени
Particle shadows ||| Тени частиц
Soft shadows ||| Мягкие тени
Sharpening strength (adv.) ||| Сила резкости (доп.)
Screen-space samples ||| Экранные выборки
Transfer queues ||| Очереди передачи
Tree quality ||| Качество деревьев
Tree tessellation ||| Тесселяция деревьев
Imposter quality ||| Качество дальних заменителей
Vehicle detail bias ||| Сдвиг детализации машин
Vehicle texture limit ||| Предел текстур машин
High-detail vehicles ||| Машины с высокой детализацией
Volumetric lighting quality ||| Качество объёмного освещения
Volumetric full resolution ||| Объёмные эффекты в полном разрешении
Water lighting quality ||| Качество освещения воды
Water reflection width ||| Ширина отражения в воде
Water reflection height ||| Высота отражения в воде
Water screen-space reflection ||| Экранные отражения на воде
Water simulation quality ||| Качество симуляции воды
Water wave simulation ||| Симуляция волн
Water tessellation ||| Тесселяция воды
Weapon texture limit ||| Предел текстур оружия
Height-map shadow quality ||| Качество теней карты высот
Map multisampling ||| Сглаживание карты
Variable-rate shading ||| Переменная частота затенения
Time-of-day quality ||| Качество смены времени суток
Texture level bias ||| Сдвиг уровней текстур
1. Get the runner ||| 1. Получить раннер
2. Play ||| 2. Играть
3. Game settings ||| 3. Настройки игры
Show in Finder ||| Показать в Finder
Launch options ||| Параметры запуска
F10 (fn+F10 on a Mac keyboard) shows the settings menu over the game: resolution, upscaler, frame generation and more, kept for the next launch. ||| F10 (fn+F10 на клавиатуре Mac) открывает меню настроек поверх игры: разрешение, масштабирование, генерация кадров и другое; выбор сохраняется на следующий запуск.
First launch only: the runner translates the game's shaders, which can take several minutes, and the first minutes in the world are slower. ||| Только первый запуск: раннер переводит шейдеры игры, это может занять несколько минут, и первые минуты в мире игра идёт медленнее.
# ---- v3.0.0 interface
General ||| Общее
Play ||| Играть
Library ||| Библиотека
More ||| Ещё
Collapse menu ||| Свернуть меню
Expand menu ||| Развернуть меню
Hide runner pages ||| Скрыть страницы раннеров
Show runner pages ||| Показать страницы раннеров
Current ||| Текущая
What changed in each version of the launcher for macOS, newest first. ||| Что изменилось в каждой версии лаунчера для macOS, от новейшей.
The save folder of each runner, found in its Wine prefix. Each runner keeps its own saves. ||| Папка сохранений каждого раннера, найденная в его Wine-префиксе. У каждого раннера свои сохранения.
Found automatically in the runner's Wine prefix: drive_c/users/<user>/AppData/Local/<runner>/data/<TITLE_ID>/saves (victory, macbox or winmac, by runner). Each runner keeps its own saves. The folder cannot be changed here. ||| Находится автоматически в Wine-префиксе раннера: drive_c/users/<user>/AppData/Local/<runner>/data/<TITLE_ID>/saves (victory, macbox или winmac, в зависимости от раннера). У каждого раннера свои сохранения. Изменить папку здесь нельзя.
Game settings ||| Настройки игры
Recommended Runners for now ||| Рекомендуемые раннеры сейчас
16 or 18 GB ||| 16 или 18 ГБ
24 GB or more ||| 24 ГБ и больше
Palmera (experimental) ||| Palmera (экспериментальный)
More Apple Silicon runners as they become playable on a Mac. ||| Больше раннеров для Apple Silicon, когда в них можно будет играть на Mac.
Mods, once an Apple Silicon runner loads them. ||| Моды, как только раннер для Apple Silicon начнёт их загружать.
A notarized app, so macOS opens it without asking. ||| Нотаризованное приложение, которое macOS открывает без вопросов.
Leaderboard ||| Таблица лидеров
Milestone ||| Этап
Best FPS ||| Лучший FPS
Score ||| Балл
Launcher ||| Лаунчер
Game ||| Игра
Launcher updates ||| Обновления лаунчера
Logs and release notes stay in English. ||| Журналы и примечания к выпускам остаются на английском.
Review Before Build ||| Проверка перед сборкой
Pre-launch Tips ||| Советы перед запуском
Questions & Requests? ||| Вопросы и пожелания?
Quit Americas Launcher? ||| Выйти из Americas Launcher?
Choose the Game Folder in Settings and the game's own picture shows here. ||| Выберите папку игры в настройках, и здесь появится собственное изображение игры.
xbs_splash.png was not found in the Game Folder. ||| xbs_splash.png не найден в папке игры.
Open GitHub ||| Открыть GitHub
# ---- uninstall
Uninstall ||| Удалить
Removes this runner's source and build from the launcher's folder. Your saves, data and settings stay. A copy you added yourself is never touched. ||| Удаляет исходники и сборку этого раннера из папки лаунчера. Ваши сейвы, данные и настройки остаются. Копия, которую вы добавили сами, не затрагивается.
Remove {0} from the launcher's folder?\nYour saves, data and settings stay. ||| Удалить {0} из папки лаунчера?\nВаши сейвы, данные и настройки останутся.
{0} was uninstalled. Your saves and settings were kept. ||| {0} удалён. Сейвы и настройки сохранены.
The console the game sees. Series S runs fastest; Series X is more demanding (more CPU and memory). Takes effect at the next start. ||| Консоль, которую видит игра. Series S работает быстрее всего; Series X требовательнее (больше процессора и памяти). Действует со следующего запуска.
# ---- welcome
Choose the game folder ||| Выбрать папку с игрой
Recommended ||| Рекомендуется
Set up this runner ||| Настроить этот раннер
Skip ||| Пропустить
Three quick steps. Every one can be skipped, and everything can be changed later in Settings. ||| Три быстрых шага. Любой можно пропустить, а всё можно изменить позже в Настройках.
Your language ||| Ваш язык
Where the game is ||| Где игра
The runner for Quick Play (MacBox GDK is recommended) ||| Раннер для быстрой игры (рекомендуется MacBox GDK)
No game folder chosen yet. ||| Папка с игрой ещё не выбрана.
Game folder: {0} ||| Папка с игрой: {0}
# ---- game settings pop-up and larp tabs
Game Settings ||| Настройки игры
Close ||| Закрыть
Display ||| Экран
HUD and stats ||| HUD и статистика
Memory ||| Память
Quality ||| Качество
Shadows ||| Тени
Textures ||| Текстуры
Upscaler ||| Апскейлер
Detail ||| Детализация
Latency ||| Задержка
HDR10 ||| HDR10
Menu ||| Меню
Other ||| Другое
Mouse ||| Мышь
Camera ||| Камера
Vehicle ||| Транспорт
Controller ||| Контроллер
On-screen indicators ||| Индикаторы на экране
Performance panels ||| Панели производительности
Small panel ||| Малая панель
Memory budgets ||| Лимиты памяти
Pipeline cache ||| Кэш конвейеров
# ---- 3.4.0: game screen, play time, Save backups and library, Settings categories
Now playing ||| Сейчас в игре
Back to launcher ||| Назад в лаунчер
Stop game ||| Остановить игру
Stopping… ||| Остановка…
This session ||| Эта сессия
Total play time ||| Общее время игры
Started ||| Запущено
Last save backup ||| Последняя копия сохранений
Shortcuts ||| Ярлыки
Back up saves ||| Скопировать сохранения
Saves folder ||| Папка сохранений
Runner folder ||| Папка раннера
Game folder ||| Папка игры
Copy or save log ||| Скопировать или сохранить лог
Session details ||| Детали сессии
Live log ||| Живой лог
Type here to answer a question from the runner, then press Return. ||| Напишите здесь ответ на вопрос раннера и нажмите Return.
Open game screen ||| Открыть экран игры
Play is locked until this game is closed. ||| Play заблокирован, пока эта игра не закроется.
Tip: WinMac has its own menu inside the game (F10). Settings changed here apply the next time the game starts. ||| Совет: у WinMac есть своё меню в игре (F10). Настройки, изменённые здесь, действуют со следующего запуска игры.
Version ||| Версия
Console ||| Консоль
None yet ||| Пока нет
The game is not waiting for any input. ||| Игра сейчас не ждёт ввода.
That folder does not exist yet. ||| Этой папки ещё нет.
Stop the running game before starting another one. ||| Остановите запущенную игру, прежде чем запускать другую.
Log copied and saved to {0} ||| Лог скопирован и сохранён в {0}
Could not save the log: {0} ||| Не удалось сохранить лог: {0}
Play time ||| Время игры
Nothing played yet. The time each runner runs shows here. ||| Пока ничего не сыграно. Здесь появится, сколько работал каждый раннер.
In all: {0} ||| Всего: {0}
Running now ||| Сейчас запущено
Last played {0} ||| Последняя игра {0}
{n0} h {n1} min ||| {n0} ч {n1} мин
{n0} h ||| {n0} ч
{n0} min ||| {n0} мин
less than a minute ||| меньше минуты
Back up your progress, install saves and open the save folders. ||| Делайте копии прогресса, устанавливайте сохранения и открывайте их папки.
Backups ||| Копии
Search saves ||| Поиск сохранений
Selected save ||| Выбранное сохранение
Pick a save from the list ||| Выберите сохранение из списка
Install ||| Установить
Export ||| Экспорт
Import ||| Импорт
Keep a runner's saves on this Mac as a save in this list ||| Сохранить сохранения раннера на этом Mac как сохранение в этом списке
Add a saves folder from anywhere (a backup, another Mac or PC) to this list ||| Добавить в список папку saves откуда угодно (копия, другой Mac или ПК)
Only saves made on this Mac can be deleted ||| Удалять можно только сохранения, созданные на этом Mac
Saves from the saves folder of the launcher's GitHub repository, and the ones made on this Mac. Install puts the chosen save into a runner's saves folder; every VIctory based runner supports it. ||| Сохранения из папки saves репозитория лаунчера на GitHub и созданные на этом Mac. «Установить» кладёт выбранное сохранение в папку сохранений раннера; это поддерживают все раннеры на основе VIctory.
On this Mac ||| На этом Mac
Automatic backup: ON ||| Автоматические копии: ВКЛ.
Automatic backup: OFF ||| Автоматические копии: ВЫКЛ.
Keeps your best save in {n0} backup slots. ||| Хранит лучшее сохранение в {n0} слотах копий.
Open backups folder ||| Открыть папку копий
Back up best save now ||| Скопировать лучшее сохранение сейчас
Best save now ||| Лучшее сохранение сейчас
No saves found yet. Start a runner and save the game once, or add a folder below. ||| Сохранений пока не найдено. Запустите раннер и сохраните игру хотя бы раз или добавьте папку ниже.
Most progress, then newest ||| Наибольший прогресс, затем самое новое
Newest, then most progress ||| Самое новое, затем наибольший прогресс
Only on start and after a game ||| Только при запуске и после игры
Every {n0} minutes ||| Каждые {n0} мин
Best save ||| Лучшее сохранение
Check ||| Проверка
Last check: {0} ||| Последняя проверка: {0}
Saves found ||| Найденные сохранения
Add folder ||| Добавить папку
Add a saves folder the launcher does not know, e.g. a copy on another disk ||| Добавить папку сохранений, которую лаунчер не знает, например копию на другом диске
No runner is installed yet. ||| Ещё не установлен ни один раннер.
No saves folder yet: {0}. ||| Пока нет папки сохранений: {0}.
A runner makes its saves folder (data/TITLE_ID/saves in its Wine prefix) the first time the game saves. ||| Раннер создаёт папку сохранений (data/TITLE_ID/saves в своём префиксе Wine), когда игра впервые сохраняется.
Best ||| Лучшее
Added folder ||| Добавленная папка
Could not read: {0} ||| Не удалось прочитать: {0}
No saves folder found in {0} ||| Папка сохранений не найдена в {0}
No save slots in this folder yet. ||| В этой папке пока нет слотов сохранения.
Last: {0} · {n0} save slot ||| Последнее: {0} · слотов: {n0}
Last: {0} · {n0} save slots ||| Последнее: {0} · слотов: {n0}
Back up ||| Скопировать
Take this folder off the list. Nothing is deleted. ||| Убрать эту папку из списка. Ничего не удаляется.
{n0} of {n1} ||| {n0} из {n1}
Backup history ||| История копий
No backups yet ||| Копий пока нет
The first one appears here after a runner has saved the game. ||| Первая появится здесь, как только раннер сохранит игру.
Untitled save ||| Сохранение без названия
Manual ||| Вручную
Auto ||| Авто
Locked ||| Закреплено
Saved in game {0} · backed up {1} · {2} ||| Сохранено в игре {0} · копия {1} · {2}
Saved in game {0} · backed up {1} · {2} · {3} ||| Сохранено в игре {0} · копия {1} · {2} · {3}
backed up {0} · {1} ||| копия {0} · {1}
Restore ||| Восстановить
Unlock ||| Открепить
Lock ||| Закрепить
Put this save back into a runner's saves folder ||| Вернуть это сохранение в папку сохранений раннера
Let the rotation delete this backup when the slots are full ||| Разрешить ротации удалить эту копию, когда слоты заполнятся
Keep this backup: the rotation never deletes a locked backup ||| Сохранить эту копию: ротация никогда не удаляет закреплённые копии
Choose a saves folder, a runner's data folder, or the runner folder ||| Выберите папку сохранений, папку данных раннера или папку раннера
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID/saves, or the runner folder. ||| В этой папке сохранений не найдено. Выберите папку saves, папку data с TITLE_ID/saves или папку раннера.
Delete the backup "{0}" from {1}? This cannot be undone. ||| Удалить копию «{0}» от {1}? Это нельзя отменить.
This backup is locked. ||| Эта копия закреплена.
Close the running game and wait for an install to finish before changing saves. ||| Закройте запущенную игру и дождитесь конца установки, прежде чем менять сохранения.
No runner has a saves folder yet. Start a runner and save once, so its saves folder (data/TITLE_ID/saves) is made. ||| Ни у одного раннера пока нет папки сохранений. Запустите раннер и сохранитесь, чтобы появилась его папка (data/TITLE_ID/saves).
Restore "{0}" into: ||| Восстановить «{0}» в:
Restore this save into {0}? ||| Восстановить это сохранение в {0}?
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| Текущее сохранение там сначала копируется, затем заменяется. Заменённая папка также остаётся как saves.replaced до следующего восстановления или установки.
Cancel ||| Отмена
Install "{0}" into: ||| Установить «{0}» в:
Install this save into {0}? ||| Установить это сохранение в {0}?
No installed runner has a saves folder yet. ||| Ни у одного установленного раннера пока нет папки сохранений.
Export the saves of: ||| Экспортировать сохранения:
Choose the saves folder ||| Выберите папку saves
The folder must be named "saves". Choose the saves folder itself. ||| Папка должна называться «saves». Выберите саму папку saves.
A name for this save: ||| Название для этого сохранения:
Delete the save "{0}" from this Mac? This cannot be undone. ||| Удалить сохранение «{0}» с этого Mac? Это нельзя отменить.
Loading the saves list... ||| Загрузка списка сохранений...
Could not load the saves list: {0} The last loaded list is still shown. ||| Не удалось загрузить список сохранений: {0} Показан последний загруженный список.
Downloading {0}... ||| Загрузка {0}...
Backing up {0}... ||| Копирование {0}...
Installed "{0}" into {1}. {2} ||| «{0}» установлено в {1}. {2}
Install failed: {0} ||| Не удалось установить: {0}
Saved "{0}" on this Mac. ||| «{0}» сохранено на этом Mac.
Could not save it: {0} ||| Не удалось сохранить: {0}
Deleted "{0}". ||| «{0}» удалено.
Could not delete it: {0} ||| Не удалось удалить: {0}
Copied ||| Скопировано
Copy path ||| Скопировать путь
The version you have, and when the launcher looks for a new one. ||| Ваша версия и то, когда лаунчер ищет новую.
This launcher is two or more releases behind. Update it: runners and fixes change quickly, and old versions stop working with them. ||| Этот лаунчер отстал на два или больше выпуска. Обновите его: раннеры и исправления быстро меняются, и старые версии перестают с ними работать.
""";
}
