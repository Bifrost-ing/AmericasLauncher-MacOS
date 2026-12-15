// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Mac;

// English text ||| Ukrainian text. {0}, {1}: any text; {n0}: a number; \n: a line break. Lines starting with # are comments.
public static partial class MacLocalizer
{
    private const string UkData = """
# ---- sidebar and window
Github Page ||| Сторінка на GitHub
Home ||| Головна
Launch ||| Запуск
Save ||| Збереження
Mods ||| Моди
Soon ||| Незабаром
Coming soon: no Apple Silicon runner loads mods yet ||| Незабаром: жоден раннер для Apple Silicon ще не завантажує моди
Port Status ||| Статус порту
Runners ||| Раннери
Settings ||| Налаштування
Language ||| Мова
A new launcher update is available ||| Доступне оновлення лаунчера
Questions & Requests?\nClick here ||| Питання та побажання?\nНатисніть тут
# ---- home
Welcome to Americas Launcher ||| Ласкаво просимо до Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Встановіть раннер, оберіть налаштування та запустіть свою копію гри. Лаунчер безкоштовний і завжди таким залишиться.
Quick Play ||| Швидка гра
Change Settings, New Setup, Delete Setup ||| Змінити налаштування, нове налаштування, видалити налаштування
Change Settings ||| Змінити налаштування
New Setup ||| Нове налаштування
Delete Setup ||| Видалити налаштування
Set Up ||| Налаштувати
Check Update ||| Перевірити оновлення
Build ||| Зібрати
▶  Play ||| ▶  Грати
Planned / Future Updates ||| Заплановано / майбутні оновлення
•  More Apple Silicon runners as they become playable on a Mac. ||| •  Більше раннерів для Apple Silicon, коли на них можна буде грати на Mac.
•  Mods, once an Apple Silicon runner loads them. ||| •  Моди, щойно раннер для Apple Silicon почне їх завантажувати.
Release Notes ||| Що нового
Setup saved. Press Check Update. ||| Налаштування збережено. Натисніть «Перевірити оновлення».
Checking... ||| Перевірка...
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| У цього власного раннера ще немає адреси GitHub. Шестірня > Змінити налаштування.
Up to date. ||| Актуальна версія.
A new version is available. Press Update. ||| Доступна нова версія. Натисніть «Оновити».
Not installed yet. Press Update to download it, then Build. ||| Ще не встановлено. Натисніть «Оновити», щоб завантажити, потім «Зібрати».
Could not check (offline or git missing). ||| Не вдалося перевірити (немає мережі або git).
Could not check: {0} ||| Не вдалося перевірити: {0}
Runner: {0}. Check Update, Build, then Play. ||| Раннер: {0}. Перевірте оновлення, зберіть, потім грайте.
Set up once: pick a runner (MacBox GDK is recommended) and its settings. After that it is just Check Update, Build and Play. ||| Налаштуйте один раз: оберіть раннер (рекомендовано MacBox GDK) і його налаштування. Далі лише «Перевірити оновлення», «Зібрати» і «Грати».
This runner was removed: its GitHub repository was taken down. Set up Quick Play with another runner. ||| Цей раннер видалено: його репозиторій на GitHub закрили. Налаштуйте Швидку гру з іншим раннером.
Update ||| Оновити
Save and finish setup ||| Зберегти й завершити
Save and close ||| Зберегти й закрити
# ---- launch
Before you launch ||| Перед запуском
Before the game starts: ||| Перед стартом гри:
• Warning: BareMetalVI on a Mac with 16 GB does not fit the open world in memory yet. The GPU runs out of memory as the world loads, and macOS can restart the whole Mac (kernel panic). Save your work in other apps first. ||| • Увага: BareMetalVI на Маку з 16 ГБ поки не вміщує відкритий світ у пам'ять. Під час завантаження світу GPU вичерпує пам'ять, і macOS може перезавантажити весь Мак (kernel panic). Спершу збережіть роботу в інших програмах.
• The first start compiles the game's shaders and can take several minutes. Later starts are faster. ||| • Перший запуск компілює шейдери гри й може тривати кілька хвилин. Наступні запуски швидші.
• Warning: this runner is made for an Apple M3 or newer with 24 GB or more. On this Mac it starts anyway, untested: it may crash, show a black screen or run very slowly. ||| • Увага: цей раннер створено для Apple M3 або новішого з 24 ГБ або більше. На цьому Mac він усе одно запуститься, але не перевірений: можливі вильоти, чорний екран або дуже низька швидкість.
• Using each runner's recommended settings is advised. You can see them and what they do in Settings. ||| • Радимо рекомендовані налаштування кожного раннера. Їх і що вони роблять видно в Налаштуваннях.
Start the game now? ||| Запустити гру зараз?
Launch options for this runner ||| Параметри запуску цього раннера
Rename this Custom Runner ||| Перейменувати цей власний раннер
Runner Status ||| Стан раннера
Please select a runner ||| Оберіть раннер
Runner Settings ||| Налаштування раннера
Upscaler: Game ||| Апскейлер: гри
↻  Update Source ||| ↻  Оновити код
Download or update the runner's source with git. Nothing is built or run. ||| Завантажити або оновити код раннера через git. Нічого не збирається і не запускається.
Install / Update ||| Встановити / оновити
▶  Launch Game ||| ▶  Запустити гру
■  Stop Game ||| ■  Зупинити гру
⏱  Benchmark ||| ⏱  Бенчмарк
⚙  Build ||| ⚙  Зібрати
Runs the runner's own benchmark: the game passes its menus by itself, stands still, measures 120 world frames after 60 warm-up frames and closes. About 7 minutes on a 16 GB M1 Pro. Results are saved in Application Support/AmericasLauncher/bench. ||| Запускає власний бенчмарк раннера: гра сама проходить меню, персонаж стоїть, вимірюються 120 кадрів у світі після 60 кадрів розігріву, і гра закривається. Близько 7 хвилин на M1 Pro з 16 ГБ. Результати зберігаються в Application Support/AmericasLauncher/bench.
Emulator version: - ||| Версія емулятора: -
Emulator version: not installed ||| Версія емулятора: не встановлено
Emulator version: {0} ||| Версія емулятора: {0}
Source: {0} · not built yet ||| Код: {0} · ще не зібрано
Source: {0} · built: {1} ||| Код: {0} · зібрано: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| Не обрано папку гри та exe-файл гри. Оберіть їх у налаштуваннях.
Click 'Update Source', then 'Build' first. ||| Спершу натисніть «Оновити код», потім «Зібрати».
Click 'Install / Update' first. ||| Спершу натисніть «Встановити / оновити».
Send ||| Надіслати
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Натисніть, щоб перемикати Xbox Series X, Xbox Series S і ВИМК для цього раннера.
This runner has no console selection. ||| У цього раннера немає вибору консолі.
Click to cycle the upscaler this runner offers: the game's own, AMD FSR, or Off. MetalFX is not offered by any Mac runner yet. ||| Натисніть, щоб перемикати апскейлер цього раннера: власний гри, AMD FSR або вимкнено. MetalFX поки не пропонує жоден раннер для Mac.
This runner has no upscaler choice. ||| У цього раннера немає вибору апскейлера.
Memory: auto ({0}) ||| Пам'ять: авто ({0})
Memory: {0} ||| Пам'ять: {0}
Ray tracing: ON ||| Трасування променів: УВІМК
Ray tracing: OFF ||| Трасування променів: ВИМК
Click to turn the game's ray tracing on or off for this runner. Off stops building the ray-tracing structures: faster and lighter on memory, without ray-traced shadows and reflections. It applies at the next start. ||| Натисніть, щоб увімкнути або вимкнути трасування променів гри для цього раннера. Вимкнено: структури для трасування не будуються, гра швидша й легша для пам'яті, але без трасованих тіней і відбиттів. Діє з наступного запуску.
Click to cycle the memory profile of this runner's recommended settings: auto (by this Mac's memory) or a Mac size. Smaller profiles cap textures and the window and keep the game's memory tighter. Picking a size also sets the Xbox profile its project pairs with it. ||| Натисніть, щоб перемикати профіль пам'яті рекомендованих налаштувань цього раннера: авто (за пам'яттю цього Mac) або розмір Mac. Менші профілі обмежують текстури й вікно та тримають пам'ять гри щільніше. Вибір розміру також ставить профіль Xbox, з яким його поєднує проєкт раннера.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Жовтий: є новий код (Оновити код) або його завантажено, але ще не зібрано (Зібрати).
Yellow: Runner is installed, but an update is available. ||| Жовтий: раннер встановлено, але є оновлення.
Black: Runner is not built yet. ||| Чорний: раннер ще не зібрано.
Black: Runner is not installed yet. ||| Чорний: раннер ще не встановлено.
{0} — Apple Silicon ||| {0} — Apple Silicon
# ---- save page
Only VIctory based runners support this page (Custom Runners built from VIctory). ||| Цю сторінку підтримують лише раннери на основі VIctory (власні раннери, зібрані з VIctory).
Save folder ||| Папка збережень
Found automatically in the runner's Wine prefix: drive_c/users/<user>/AppData/Local/victory/data/<TITLE_ID>/saves. Each runner keeps its own saves. The folder cannot be changed here. ||| Знаходиться автоматично в Wine-префіксі раннера: drive_c/users/<user>/AppData/Local/victory/data/<TITLE_ID>/saves. Кожен раннер має власні збереження. Змінити папку тут не можна.
Open save folder ||| Відкрити папку збережень
Refresh ||| Оновити
Runner: none installed yet. ||| Раннер: ще жодного не встановлено.
Runner: {0} ||| Раннер: {0}
Could not open the folder: {0} ||| Не вдалося відкрити папку: {0}
No save folder yet. Install a VIctory based runner and run the game once; the folder is created automatically. ||| Папки збережень ще немає. Встановіть раннер на основі VIctory і запустіть гру один раз: папка створиться автоматично.
No save folder yet. Play with this runner and save once (run the game once); the folder is created automatically. ||| Папки збережень ще немає. Пограйте з цим раннером і збережіться один раз: папка створиться автоматично.
# ---- port status
Data:  ||| Дані:
, else  |||, інакше 
Loading... ||| Завантаження...
Overall progress · closest effort to playable ||| Загальний прогрес · найближчий до грабельного стану
Top 3 avg: --% ||| Середнє топ-3: --%
Top 3 avg: {0}% · Reached: {1} ||| Середнє топ-3: {0}% · Досягнуто: {1}
✓ Reached ||| ✓ Досягнуто
Pending ||| Очікується
Story progress ||| Прогрес сюжету
Rendering ||| Рендеринг
Performance ||| Продуктивність
Stability ||| Стабільність
Mac runners ||| Раннери для Mac
What changed ||| Що змінилося
Click any runner to open its GitHub repository in your browser. ||| Натисніть на раннер, щоб відкрити його репозиторій GitHub у браузері.
Repository blocked (DMCA): installed copies still launch, updates fail ||| Репозиторій заблоковано (DMCA): встановлена копія запускається, оновлення не працюють
Runners can be taken down from GitHub at any moment (for example by DMCA requests), and many already have been. A runner listed here may stop downloading or updating without warning; keep a copy of the one that works for you. ||| Раннери можуть зникнути з GitHub будь-якої миті (наприклад, через DMCA-запити), і багато вже зникли. Раннер зі списку може без попередження перестати завантажуватися чи оновлюватися; збережіть копію того, що у вас працює.
Open GitHub ↗ ||| Відкрити GitHub ↗
Failed to load: {0} ||| Не вдалося завантажити: {0}
Updated ||| Оновлено
Updated: {0} ||| Оновлено: {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Налаштуйте папку гри, шлях до exe-файлу, сховище та оновлення лаунчера.
Check for Updates ||| Перевірити оновлення
Auto Update: OFF ||| Автооновлення: ВИМК
Auto Update: ON ||| Автооновлення: УВІМК
On: a new version is installed as soon as the launcher opens. ||| Увімкнено: нова версія встановлюється одразу, коли відкривається лаунчер.
Current version ||| Поточна версія
Current version: v{0} ||| Поточна версія: v{0}
Update Now ||| Оновити зараз
Open Release ||| Відкрити реліз
Checking for updates... ||| Перевірка оновлень...
You are up to date (v{0}). ||| У вас остання версія (v{0}).
Update available: {0} (current: v{1}). ||| Доступне оновлення: {0} (поточна: v{1}).
Could not check for updates: {0} ||| Не вдалося перевірити оновлення: {0}
Update {0} found, but the launcher is not running from its app, so it cannot replace itself. ||| Знайдено оновлення {0}, але лаунчер запущено не з застосунку, тож він не може себе замінити.
Update {0} found, but its download is not ready yet. ||| Знайдено оновлення {0}, але його завантаження ще не готове.
Updating to {0}... the launcher restarts by itself. ||| Оновлення до {0}... лаунчер перезапуститься сам.
Updating to {0}: {1} ||| Оновлення до {0}: {1}
Update failed: {0} ||| Оновлення не вдалося: {0}
Game Folder ||| Папка гри
Select Game Folder ||| Обрати папку гри
Game Executable ||| Exe-файл гри
Select Game Exe ||| Обрати exe гри
Custom Runners ||| Власні раннери
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Три слоти для ваших власних раннерів. Вкажіть адресу репозиторію GitHub без .git у кінці. Приклад: https://github.com/Marvisak/VIctory
1. Custom Runner 1 ||| 1. Власний раннер 1
2. Custom Runner 2 ||| 2. Власний раннер 2
3. Custom Runner 3 ||| 3. Власний раннер 3
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Очищено. Кнопки цього власного раннера вимкнені, доки не вказано адресу GitHub.
Saved: {0} ||| Збережено: {0}
Recommended Settings ||| Рекомендовані налаштування
Each runner's own project recommends settings for how to run the game. They are applied every time you launch. Your own Launch Options below win over them. On Apple Silicon a runner's general recommendations are used. ||| Проєкт кожного раннера рекомендує налаштування для запуску гри. Вони застосовуються під час кожного запуску. Ваші власні параметри запуску нижче мають перевагу. На Apple Silicon використовуються загальні рекомендації раннера.
Recommended settings: ON ||| Рекомендовані налаштування: УВІМК
Recommended settings: OFF ||| Рекомендовані налаштування: ВИМК
Game Settings (F10 menu) ||| Налаштування гри (меню F10)
The options of the runner's settings menu over the game (F10, or fn+F10 on a Mac keyboard). They are saved to the same settings.ini the menu writes, so what you pick here is what the game starts with, and a change made in the menu shows here next time. "default" leaves the runner's own choice. Hover over an option for what it does. ||| Параметри меню налаштувань раннера поверх гри (F10, або fn+F10 на клавіатурі Mac). Вони зберігаються в той самий settings.ini, який пише меню: що виберете тут, з тим гра й запуститься, а зміна в меню з'явиться тут наступного разу. «default» лишає вибір самого раннера. Наведіть на параметр, щоб побачити, що він робить.
This runner has no settings menu. ||| Цей раннер не має меню налаштувань.
Resolution ||| Роздільність
Frame-rate cap ||| Обмеження кадрів
Upscaler mode ||| Режим апскейлу
Upscaler (MetalFX) ||| Апскейлер (MetalFX)
Frame generation ||| Генерація кадрів
FG motion clean-up ||| Очищення руху для FG
Window scaling ||| Масштабування вікна
Frame-rate counter ||| Лічильник кадрів
What it does: ||| Що робить:
When to turn it on: ||| Коли вмикати:
Variables passed while it is on: ||| Змінні, що передаються, поки він увімкнений:
Render targets are made over the game's own memory, as on the console, instead of memory of their own. ||| Render target'и створюються поверх власної пам'яті гри, як на консолі, а не в окремій пам'яті.
Leaves the 3 finest levels of large sampled textures out of GPU memory (up to 4). Each level left out saves about 3/4 of such a texture; close-up textures look blurrier. ||| Не тримає в пам'яті GPU 3 найдрібніші рівні великих текстур, які семплюються (до 4). Кожен прибраний рівень економить близько 3/4 такої текстури; текстури зблизька виглядають розмитіше.
The smallest texture side (in pixels) MACBOX_TEXTURE_DROP_TOP_MIP applies to; without it 1024. ||| Найменша сторона текстури (у пікселях), до якої застосовується MACBOX_TEXTURE_DROP_TOP_MIP; без неї 1024.
Private textures get memory of their exact size instead of shared heaps, and staging heaps are 64 MB: nothing held by half-empty heaps. ||| Приватні текстури отримують пам'ять точно свого розміру замість спільних куп, а проміжні купи мають 64 МБ: напівпорожні купи нічого не тримають.
Render targets the game builds from scattered 64 KB pieces go over its memory too, laid out linearly. ||| Render target'и, які гра складає з розкиданих шматків по 64 КБ, теж лягають поверх її пам'яті, лінійно.
Joins neighbouring 64 KB pieces of the game's memory so more render targets fit over it (about 220 MB). If the game keeps crashing at the same place, set it to 0. ||| Об'єднує сусідні шматки пам'яті гри по 64 КБ, щоб поверх неї вміщалося більше render target'ів (приблизно 220 МБ). Якщо гра щоразу падає в тому самому місці, поставте 0.
The compute copies of depth buffers go over the game's memory too (about 77 MB). ||| Обчислювальні копії буферів глибини теж лягають поверх пам'яті гри (приблизно 77 МБ).
The game's budget for streamed textures and geometry, in MB (the console's is 3977). Less saves memory, but walls and detail can load late or not at all; the world does not load below about 1600. ||| Бюджет гри на текстури й геометрію зі стрімінгу, у МБ (на консолі 3977). Менше заощаджує пам'ять, але стіни й деталі можуть з'являтися пізно або не з'являтися зовсім; нижче приблизно 1600 світ не завантажується.
The size the game renders its frame at. ||| Розмір, у якому гра рендерить кадр.
Keeps at most 32 MB of textures nothing uses for reuse, and lets them go after 30 frames. ||| Тримає для повторного використання щонайбільше 32 МБ текстур, які ніщо не використовує, і відпускає їх через 30 кадрів.
Keeps the game's shader containers on disk until they are needed, so the runner's own memory stays flat instead of growing. ||| Тримає контейнери шейдерів гри на диску, доки вони не знадобляться, тож власна пам'ять раннера не росте.
Shaders mark the textures they read, so textures left empty until first use are made. Without it the screen can turn white and cutscenes stop. ||| Шейдери позначають текстури, які читають, тож текстури, порожні до першого використання, створюються. Без цього екран може стати білим, а катсцени зупинитися.
Shaders mark the memory pages they write, so their results go back to the game. ||| Шейдери позначають сторінки пам'яті, у які пишуть, тож їхні результати повертаються в гру.
This runner has no recommended settings. ||| У цього раннера немає рекомендованих налаштувань.
Launch Options ||| Параметри запуску
Extra settings for each runner. Used every time it starts. Saved automatically. ||| Додаткові налаштування для кожного раннера. Застосовуються під час кожного запуску. Зберігаються автоматично.
RUNNER ||| РАННЕР
EXTRA ARGUMENTS ||| ДОДАТКОВІ АРГУМЕНТИ
Added after the runner's own arguments, e.g. --console series-s ||| Додаються після власних аргументів раннера, напр. --console series-s
ENVIRONMENT VARIABLES ||| ЗМІННІ СЕРЕДОВИЩА
Name ||| Назва
Value ||| Значення
Remove ||| Видалити
None yet. Add one, or paste a list of NAME=value lines. ||| Поки немає. Додайте змінну або вставте список рядків NAME=value.
+ Add ||| + Додати
Add a variable ||| Додати змінну
Paste list ||| Вставити список
Add NAME=value lines from the clipboard ||| Додати рядки NAME=value з буфера обміну
Copy list ||| Копіювати список
Copy these variables as NAME=value lines ||| Скопіювати ці змінні як рядки NAME=value
Remove all ||| Видалити все
Remove every variable for this runner ||| Видалити всі змінні цього раннера
Storage & Cache ||| Сховище та кеш
Cool Start (Reset) ||| Чистий старт (скидання)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Видалити всі раннери, кеш і локальні файли Americas Launcher, щоб почати з нуля
Clear All Caches ||| Очистити всі кеші
Delete every runner's shader and pipeline cache. Runners, the lifted title and saves are kept ||| Видалити кеш шейдерів і конвеєрів усіх раннерів. Раннери, ліфт гри та збереження лишаються
There are no caches to clear. ||| Кешів для очищення немає.
Delete {0} of caches?\n\n{1}\n\nClose the game first. Runners, the lifted title and saves are kept. The next start compiles the shaders again, so it will be slow for a while. ||| Видалити {0} кешів?\n\n{1}\n\nСпершу закрийте гру. Раннери, ліфт гри та збереження лишаються. Під час наступного запуску шейдери компілюватимуться знову, тож якийсь час гра працюватиме повільно.
Cleared {0} of caches. Could not delete:\n{1} ||| Очищено {0} кешів. Не вдалося видалити:\n{1}
Cleared {0} of caches. ||| Очищено {0} кешів.
Refresh Sizes ||| Оновити розміри
Custom Directories ||| Власні папки
Runners Folder ||| Папка раннерів
Browse... ||| Огляд...
Reset ||| Скинути
Pipeline Cache ||| Кеш конвеєрів
The folder with amd_fidelityfx_upscaler_dx12.dll (AMD FidelityFX SDK, Kits/FidelityFX/signedbin) ||| Папка з amd_fidelityfx_upscaler_dx12.dll (AMD FidelityFX SDK, Kits/FidelityFX/signedbin)
Apple's Game Porting Toolkit .dmg, needed for the first setup of a Mac runner ||| .dmg Game Porting Toolkit від Apple, потрібен для першого налаштування раннера для Mac
Pipeline / Shader Cache ||| Кеш конвеєрів / шейдерів
Delete Cache ||| Видалити кеш
Installed Runners ||| Встановлені раннери
Delete ||| Видалити
Review Before Build: OFF ||| Перегляд перед збіркою: ВИМК
Review Before Build: ON ||| Перегляд перед збіркою: УВІМК
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Розділяє «Встановити / оновити» на «Оновити код» (завантажує раннер через git, нічого не збирає і не запускає) та «Зібрати» (збирає завантажений код, не оновлюючи його), щоб новий код раннера можна було переглянути до збірки.
# ---- dialogs
No ||| Ні
OK ||| OK
Yes ||| Так
# ---- v2.1: sidebar, Folders page, Settings right column
Update Available ||| Доступне оновлення
Folders ||| Папки
New ||| Нове
Buy me a coffee ||| Купи мені каву
Quit ||| Вийти
The folder each runner is downloaded and built in. Add local folder uses a copy you already have (git checkout); Move folder moves the runner somewhere else, such as another disk. Paths cannot have spaces: Wine's build breaks on them. ||| Папка, у яку кожен раннер завантажується і збирається. «Додати локальну папку» бере копію, яка вже є у вас (git checkout); «Перемістити папку» переносить раннер деінде, наприклад на інший диск. У шляхах не може бути пробілів: на них ламається збірка Wine.
Folder: {0} ||| Папка: {0}
Folder not found ||| Папку не знайдено
Local folder (linked from the runners folder) ||| Локальна папка (посилання з папки раннерів)
Not installed ||| Не встановлено
Downloaded, not built ||| Завантажено, не зібрано
Build: {0} ||| Збірка: {0}
Add local folder ||| Додати локальну папку
Move folder ||| Перемістити папку
Open folder ||| Відкрити папку
A folder is being moved. ||| Папка ще переміщується.
Wait until the install or update ends. ||| Зачекайте, поки закінчиться встановлення чи оновлення.
Stop the game first. ||| Спершу зупиніть гру.
Choose the folder with {0} ||| Виберіть папку з {0}
Choose where to move {0} ||| Виберіть, куди перемістити {0}
The path has a space. Wine's build breaks on paths with spaces: pick or rename a folder without them. ||| У шляху є пробіл. Збірка Wine ламається на шляхах із пробілами: виберіть або перейменуйте папку без них.
This folder is not a git checkout, so Update cannot check it. Use it anyway? ||| Ця папка не є git checkout, тож оновлення не зможе її перевірити. Усе одно використати?
The runner's current folder is kept, renamed to {0}. Continue? ||| Поточну папку раннера буде збережено з новою назвою {0}. Продовжити?
Could not use the folder: {0} ||| Не вдалося використати папку: {0}
{0} already exists. Remove it or pick another folder. ||| {0} уже існує. Видаліть її або виберіть іншу папку.
Could not move the folder: {0} ||| Не вдалося перемістити папку: {0}
Launcher Language ||| Мова лаунчера
Show Pre-launch Tips: ON ||| Поради перед запуском: УВІМК
Show Pre-launch Tips: OFF ||| Поради перед запуском: ВИМК
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| Показує поради перед стартом гри. Вимкніть, щоб пропускати це вікно; увімкнути знову можна тут будь-коли.
Render targets get memory of their own instead of going over the game's memory (about 1 GB more memory). ||| Render target'и отримують окрему пам'ять замість пам'яті гри (приблизно на 1 ГБ більше пам'яті).
Render targets are not laid over scattered pieces of the game's memory: in tests that overwrote the game's own data. ||| Render target'и не кладуться поверх розкиданих шматків пам'яті гри: у тестах це перезаписувало власні дані гри.
Pieces of the game's memory are not joined for render targets: in tests the game then read garbage and crashed. ||| Шматки пам'яті гри не об'єднуються для render target'ів: у тестах гра тоді читала сміття й вилітала.
The compute copies of depth buffers get memory of their own. ||| Обчислювальні копії буферів глибини отримують окрему пам'ять.
GPU memory the game has not touched for a while stays in place, as in the tested run. ||| GPU-пам'ять, якої гра давно не торкалася, лишається на місці, як у перевіреному запуску.
Picture ||| Картинка
Ray tracing and shadows ||| Трасування й тіні
Lighting and effects ||| Освітлення й ефекти
Textures and detail ||| Текстури й деталізація
Water and volumetrics ||| Вода й об'ємні ефекти
Controls ||| Керування
Output ||| Вивід
Upscaling ||| Масштабування
Frames ||| Кадри
Keyboard, mouse and trackpad ||| Клавіатура, миша й трекпад
Untested: the title reads these, their effect on a Mac is not known yet ||| Не перевірені: гра їх читає, але як вони діють на Mac, ще невідомо
Takes effect at once ||| Діє одразу
Takes effect at the next start ||| Діє з наступного запуску
Size and frame rate: launch variables, saved in this runner's launch options (over its recommended settings) ||| Розмір і частота кадрів: змінні запуску, збережені в параметрах запуску цього раннера (мають перевагу над рекомендованими)
Graphics preset ||| Пресет графіки
Skip probe resolve ||| Пропуск resolve зондів
The title's output size (its display modes on the Series S profile); it renders two thirds of it a side. A new size translates shaders again on its first starts. ||| Розмір виводу гри (її режими екрана в профілі Series S); вона малює дві третини від нього по кожній стороні. Новий розмір на перших запусках знову перекладає шейдери.
The title's output size (its display modes on the Series S profile); it renders two thirds of it a side. A new size translates shaders again on its first starts. Also sets the smaller UI memory pool that goes with it. Needs a graphics preset. ||| Розмір виводу гри (її режими екрана в профілі Series S); вона малює дві третини від нього по кожній стороні. Новий розмір на перших запусках знову перекладає шейдери. Також ставить менший пул пам'яті інтерфейсу під цей розмір. Потрібен пресет графіки.
How often the layer hands the title a frame. A graphics preset of cap or lower also holds the title itself to 30. ||| Як часто шар віддає грі кадр. Пресет графіки cap або нижчий і саму гру тримає на 30.
The size the title draws before MetalFX scales it up: quality is the title's own (two thirds a side), balanced 58 %. ||| Розмір, у якому гра малює картинку перед масштабуванням MetalFX: quality — власний розмір гри (дві третини по стороні), balanced — 58 %.
The 3D picture's size as a part of the output size, which MetalFX scales up: quality 0.67, balanced 0.58, performance 0.5, ultra performance 0.33 a side. ||| Розмір 3D-картинки як частка розміру виводу, яку MetalFX масштабує: quality 0,67, balanced 0,58, performance 0,5, ultra performance 0,33 по стороні.
cap: 30 FPS and no motion blur. shadows: cap plus smaller shadows. low: shadows plus lower lighting, reflections, water and detail. ultralow: low plus shorter grass and detail distance. inspect: only logs the title's defaults. ||| cap: 30 FPS і без розмиття в русі. shadows: cap плюс менші тіні. low: shadows плюс простіше освітлення, відбиття, вода й деталі. ultralow: low плюс коротша дальність трави й деталей. inspect: лише записує в лог налаштування гри за замовчуванням.
1 skips one ambient lighting pass (the screen probes' temporal resolve) for speed. ||| 1 пропускає один прохід фонового освітлення (часовий resolve екранних зондів) заради швидкості.
File: {0} ||| Файл: {0}
Not saved: {0} ||| Не збережено: {0}
Start the game once with this runner: it writes the file with every option. It will be at: {0} ||| Запустіть гру з цим раннером один раз: він запише файл з усіма параметрами. Файл буде тут: {0}
Render scale (title's) ||| Масштаб рендерингу (гри)
Temporal anti-aliasing ||| Тимчасове згладжування
Motion blur ||| Розмиття в русі
Motion blur limit ||| Межа розмиття в русі
Motion blur scale ||| Сила розмиття в русі
Gamma ||| Гама
Sync interval ||| Інтервал синхронізації
Desired frame rate ||| Бажана частота кадрів
Sun shadow quality ||| Якість тіней від сонця
Global illumination quality ||| Якість глобального освітлення
Graphics quality preset ||| Набір якості графіки
Lighting quality ||| Якість освітлення
Local shadow quality ||| Якість тіней від ламп
Mirror quality ||| Якість дзеркал
Particle quality ||| Якість частинок
Reflection quality ||| Якість відбиттів
Subsurface scattering ||| Підповерхневе розсіювання
Tessellation ||| Тесселяція
Texture quality ||| Якість текстур
Volumetrics quality ||| Якість об'ємних ефектів
Water quality ||| Якість води
Light through thin surfaces ||| Світло крізь тонкі поверхні
Ray-tracing structure quality ||| Якість структури трасування
Damage models ||| Моделі пошкоджень
Decal quality ||| Якість декалей
Decoration texture shift ||| Зсув текстур декору
Deep surface quality ||| Якість глибоких поверхонь
Sun screen-space shadows ||| Екранні тіні від сонця
Fur display quality ||| Якість хутра
Grass detail distance ||| Дальність деталей трави
Hair memory budget ||| Пам'ять для волосся
Hair simulation quality ||| Якість симуляції волосся
Object detail distance ||| Дальність деталей об'єктів
Texture distance, all ||| Дальність текстур, усі
Texture distance, high mat ||| Дальність текстур, високі матеріали
Texture distance, medium mat ||| Дальність текстур, середні матеріали
Texture distance, low mat ||| Дальність текстур, низькі матеріали
Texture distance, buildings ||| Дальність текстур, будівлі
Texture distance, objects ||| Дальність текстур, об'єкти
Texture distance, HD models ||| Дальність текстур, HD-моделі
Texture distance, lone HD ||| Дальність текстур, окремі HD
Texture distance, distant ||| Дальність текстур, далекі
Texture distance, far 1 ||| Дальність текстур, далеко 1
Texture distance, far 2 ||| Дальність текстур, далеко 2
Texture distance, far 3 ||| Дальність текстур, далеко 3
Texture distance, far 4 ||| Дальність текстур, далеко 4
Small object cull size ||| Розмір відсікання дрібних об'єктів
Texture upgrades a frame ||| Оновлень текстур за кадр
Texture streaming quality ||| Якість потокових текстур
Lens flare resolution shift ||| Зсув роздільності відблисків
People texture limit ||| Межа текстур людей
People props texture limit ||| Межа текстур речей людей
Parallax occlusion quality ||| Якість паралаксу
Ray-traced sun shadows ||| Трасовані тіні від сонця
Ray-traced local shadows ||| Трасовані тіні від ламп
Ray-traced distant lights ||| Трасовані далекі вогні
Ray-traced moving shadows ||| Трасовані тіні рухомих об'єктів
See-through shadow quality ||| Якість тіней прозорих поверхонь
Tinted see-through shadows ||| Кольорові тіні прозорих поверхонь
Grass shadows ||| Тіні трави
Long shadows ||| Довгі тіні
Particle shadows ||| Тіні частинок
Soft shadows ||| М'які тіні
Sharpening strength (adv.) ||| Сила різкості (дод.)
Screen-space samples ||| Екранні вибірки
Transfer queues ||| Черги передавання
Tree quality ||| Якість дерев
Tree tessellation ||| Тесселяція дерев
Imposter quality ||| Якість далеких замінників
Vehicle detail bias ||| Зсув деталізації машин
Vehicle texture limit ||| Межа текстур машин
High-detail vehicles ||| Машини з високою деталізацією
Volumetric lighting quality ||| Якість об'ємного освітлення
Volumetric full resolution ||| Об'ємні ефекти в повній роздільності
Water lighting quality ||| Якість освітлення води
Water reflection width ||| Ширина відбиття у воді
Water reflection height ||| Висота відбиття у воді
Water screen-space reflection ||| Екранні відбиття на воді
Water simulation quality ||| Якість симуляції води
Water wave simulation ||| Симуляція хвиль
Water tessellation ||| Тесселяція води
Weapon texture limit ||| Межа текстур зброї
Height-map shadow quality ||| Якість тіней карти висот
Map multisampling ||| Згладжування мапи
Variable-rate shading ||| Змінна частота затінення
Time-of-day quality ||| Якість зміни часу доби
Texture level bias ||| Зсув рівнів текстур
1. Get the runner ||| 1. Отримати раннер
2. Play ||| 2. Грати
3. Game settings ||| 3. Налаштування гри
Show in Finder ||| Показати у Finder
Launch options ||| Параметри запуску
F10 (fn+F10 on a Mac keyboard) shows the settings menu over the game: resolution, upscaler, frame generation and more, kept for the next launch. ||| F10 (fn+F10 на клавіатурі Mac) відкриває меню налаштувань поверх гри: роздільна здатність, масштабування, генерація кадрів та інше; вибір зберігається на наступний запуск.
First launch only: the runner translates the game's shaders, which can take several minutes, and the first minutes in the world are slower. ||| Лише перший запуск: раннер перекладає шейдери гри, це може тривати кілька хвилин, і перші хвилини у світі гра йде повільніше.
# ---- v3.0.0 interface
General ||| Загальне
Play ||| Грати
Library ||| Бібліотека
More ||| Більше
Collapse menu ||| Згорнути меню
Expand menu ||| Розгорнути меню
Hide runner pages ||| Сховати сторінки раннерів
Show runner pages ||| Показати сторінки раннерів
Current ||| Поточна
What changed in each version of the launcher for macOS, newest first. ||| Що змінилося в кожній версії лаунчера для macOS, від найновішої.
The save folder of each runner, found in its Wine prefix. Each runner keeps its own saves. ||| Папка збережень кожного раннера, знайдена в його Wine-префіксі. Кожен раннер має власні збереження.
Found automatically in the runner's Wine prefix: drive_c/users/<user>/AppData/Local/<runner>/data/<TITLE_ID>/saves (victory, macbox or winmac, by runner). Each runner keeps its own saves. The folder cannot be changed here. ||| Знаходиться автоматично в Wine-префіксі раннера: drive_c/users/<user>/AppData/Local/<runner>/data/<TITLE_ID>/saves (victory, macbox або winmac, залежно від раннера). Кожен раннер має власні збереження. Змінити папку тут не можна.
Game settings ||| Налаштування гри
Recommended Runners for now ||| Рекомендовані раннери зараз
16 or 18 GB ||| 16 або 18 ГБ
24 GB or more ||| 24 ГБ і більше
Palmera (experimental) ||| Palmera (експериментальний)
More Apple Silicon runners as they become playable on a Mac. ||| Більше раннерів для Apple Silicon, коли на них можна буде грати на Mac.
Mods, once an Apple Silicon runner loads them. ||| Моди, щойно раннер для Apple Silicon почне їх завантажувати.
A notarized app, so macOS opens it without asking. ||| Нотаризований застосунок, який macOS відкриває без запитань.
Leaderboard ||| Таблиця лідерів
Milestone ||| Етап
Best FPS ||| Найкращий FPS
Score ||| Бал
Launcher ||| Лаунчер
Game ||| Гра
Launcher updates ||| Оновлення лаунчера
Logs and release notes stay in English. ||| Журнали та примітки до випусків лишаються англійською.
Review Before Build ||| Перевірка перед збиранням
Pre-launch Tips ||| Поради перед запуском
Questions & Requests? ||| Питання та побажання?
Quit Americas Launcher? ||| Вийти з Americas Launcher?
Choose the Game Folder in Settings and the game's own picture shows here. ||| Виберіть папку гри в налаштуваннях, і тут з'явиться власне зображення гри.
xbs_splash.png was not found in the Game Folder. ||| xbs_splash.png не знайдено в папці гри.
Open GitHub ||| Відкрити GitHub
# ---- uninstall
Uninstall ||| Видалити
Removes this runner's source and build from the launcher's folder. Your saves, data and settings stay. A copy you added yourself is never touched. ||| Видаляє джерело та збірку цього раннера з папки лаунчера. Ваші сейви, дані та налаштування залишаються. Копія, яку ви додали самі, не чіпається.
Remove {0} from the launcher's folder?\nYour saves, data and settings stay. ||| Видалити {0} з папки лаунчера?\nВаші сейви, дані та налаштування залишаться.
{0} was uninstalled. Your saves and settings were kept. ||| {0} видалено. Сейви та налаштування збережено.
The console the game sees. Series S runs fastest; Series X is more demanding (more CPU and memory). Takes effect at the next start. ||| Консоль, яку бачить гра. Series S працює найшвидше; Series X вимогливіша (більше процесора та пам'яті). Діє з наступного запуску.
# ---- welcome
Choose the game folder ||| Обрати папку з грою
Recommended ||| Рекомендовано
Set up this runner ||| Налаштувати цей раннер
Skip ||| Пропустити
Three quick steps. Every one can be skipped, and everything can be changed later in Settings. ||| Три швидкі кроки. Кожен можна пропустити, а все можна змінити пізніше в Налаштуваннях.
Your language ||| Ваша мова
Where the game is ||| Де гра
The runner for Quick Play (MacBox GDK is recommended) ||| Раннер для швидкої гри (рекомендовано MacBox GDK)
No game folder chosen yet. ||| Папку з грою ще не обрано.
Game folder: {0} ||| Папка з грою: {0}
# ---- game settings pop-up and larp tabs
Game Settings ||| Налаштування гри
Close ||| Закрити
Display ||| Екран
HUD and stats ||| HUD і статистика
Memory ||| Пам'ять
Quality ||| Якість
Shadows ||| Тіні
Textures ||| Текстури
Upscaler ||| Апскейлер
Detail ||| Деталізація
Latency ||| Затримка
HDR10 ||| HDR10
Menu ||| Меню
Other ||| Інше
Mouse ||| Миша
Camera ||| Камера
Vehicle ||| Транспорт
Controller ||| Контролер
On-screen indicators ||| Індикатори на екрані
Performance panels ||| Панелі продуктивності
Small panel ||| Мала панель
Memory budgets ||| Ліміти пам'яті
Pipeline cache ||| Кеш конвеєрів
# ---- 3.4.0: game screen, play time, Save backups and library, Settings categories
Now playing ||| Зараз у грі
Back to launcher ||| Назад до лаунчера
Stop game ||| Зупинити гру
Stopping… ||| Зупинка…
This session ||| Ця сесія
Total play time ||| Загальний час гри
Started ||| Запущено
Last save backup ||| Остання копія сейвів
Shortcuts ||| Ярлики
Back up saves ||| Скопіювати сейви
Saves folder ||| Папка сейвів
Runner folder ||| Папка раннера
Game folder ||| Папка гри
Copy or save log ||| Скопіювати або зберегти лог
Session details ||| Деталі сесії
Live log ||| Живий лог
Type here to answer a question from the runner, then press Return. ||| Напишіть тут відповідь на запитання раннера й натисніть Return.
Open game screen ||| Відкрити екран гри
Play is locked until this game is closed. ||| Play заблоковано, доки ця гра не закриється.
Tip: WinMac has its own menu inside the game (F10). Settings changed here apply the next time the game starts. ||| Порада: у WinMac є власне меню в грі (F10). Налаштування, змінені тут, діють з наступного запуску гри.
Version ||| Версія
Console ||| Консоль
None yet ||| Ще немає
The game is not waiting for any input. ||| Гра зараз не чекає на введення.
That folder does not exist yet. ||| Цієї папки ще немає.
Stop the running game before starting another one. ||| Зупиніть запущену гру, перш ніж запускати іншу.
Log copied and saved to {0} ||| Лог скопійовано й збережено в {0}
Could not save the log: {0} ||| Не вдалося зберегти лог: {0}
Play time ||| Час гри
Nothing played yet. The time each runner runs shows here. ||| Ще нічого не зіграно. Тут з'явиться, скільки працював кожен раннер.
In all: {0} ||| Усього: {0}
Running now ||| Зараз запущено
Last played {0} ||| Остання гра {0}
{n0} h {n1} min ||| {n0} год {n1} хв
{n0} h ||| {n0} год
{n0} min ||| {n0} хв
less than a minute ||| менше хвилини
Back up your progress, install saves and open the save folders. ||| Робіть копії прогресу, встановлюйте сейви та відкривайте папки сейвів.
Backups ||| Копії
Search saves ||| Пошук сейвів
Selected save ||| Вибраний сейв
Pick a save from the list ||| Виберіть сейв зі списку
Install ||| Встановити
Export ||| Експорт
Import ||| Імпорт
Keep a runner's saves on this Mac as a save in this list ||| Зберегти сейви раннера на цьому Mac як сейв у цьому списку
Add a saves folder from anywhere (a backup, another Mac or PC) to this list ||| Додати до списку папку saves звідки завгодно (копія, інший Mac чи ПК)
Only saves made on this Mac can be deleted ||| Видаляти можна лише сейви, створені на цьому Mac
Saves from the saves folder of the launcher's GitHub repository, and the ones made on this Mac. Install puts the chosen save into a runner's saves folder; every VIctory based runner supports it. ||| Сейви з папки saves репозиторію лаунчера на GitHub і ті, що створені на цьому Mac. «Встановити» кладе вибраний сейв у папку сейвів раннера; це підтримують усі раннери на основі VIctory.
On this Mac ||| На цьому Mac
Automatic backup: ON ||| Автоматичні копії: УВІМК.
Automatic backup: OFF ||| Автоматичні копії: ВИМК.
Keeps your best save in {n0} backup slots. ||| Зберігає найкращий сейв у {n0} слотах копій.
Open backups folder ||| Відкрити папку копій
Back up best save now ||| Скопіювати найкращий сейв зараз
Best save now ||| Найкращий сейв зараз
No saves found yet. Start a runner and save the game once, or add a folder below. ||| Сейвів ще не знайдено. Запустіть раннер і збережіть гру хоча б раз або додайте папку нижче.
Most progress, then newest ||| Найбільший прогрес, потім найновіший
Newest, then most progress ||| Найновіший, потім найбільший прогрес
Only on start and after a game ||| Лише під час запуску й після гри
Every {n0} minutes ||| Кожні {n0} хв
Best save ||| Найкращий сейв
Check ||| Перевірка
Last check: {0} ||| Остання перевірка: {0}
Saves found ||| Знайдені сейви
Add folder ||| Додати папку
Add a saves folder the launcher does not know, e.g. a copy on another disk ||| Додати папку сейвів, якої лаунчер не знає, наприклад копію на іншому диску
No runner is installed yet. ||| Ще не встановлено жодного раннера.
No saves folder yet: {0}. ||| Ще немає папки сейвів: {0}.
A runner makes its saves folder (data/TITLE_ID/saves in its Wine prefix) the first time the game saves. ||| Раннер створює папку сейвів (data/TITLE_ID/saves у своєму префіксі Wine), коли гра вперше зберігається.
Best ||| Найкращий
Added folder ||| Додана папка
Could not read: {0} ||| Не вдалося прочитати: {0}
No saves folder found in {0} ||| Папку сейвів не знайдено в {0}
No save slots in this folder yet. ||| У цій папці ще немає слотів збереження.
Last: {0} · {n0} save slot ||| Останній: {0} · слотів: {n0}
Last: {0} · {n0} save slots ||| Останній: {0} · слотів: {n0}
Back up ||| Скопіювати
Take this folder off the list. Nothing is deleted. ||| Прибрати цю папку зі списку. Нічого не видаляється.
{n0} of {n1} ||| {n0} з {n1}
Backup history ||| Історія копій
No backups yet ||| Копій ще немає
The first one appears here after a runner has saved the game. ||| Перша з'явиться тут, щойно раннер збереже гру.
Untitled save ||| Сейв без назви
Manual ||| Вручну
Auto ||| Авто
Locked ||| Закріплено
Saved in game {0} · backed up {1} · {2} ||| Збережено в грі {0} · копія {1} · {2}
Saved in game {0} · backed up {1} · {2} · {3} ||| Збережено в грі {0} · копія {1} · {2} · {3}
backed up {0} · {1} ||| копія {0} · {1}
Restore ||| Відновити
Unlock ||| Відкріпити
Lock ||| Закріпити
Put this save back into a runner's saves folder ||| Повернути цей сейв у папку сейвів раннера
Let the rotation delete this backup when the slots are full ||| Дозволити ротації видалити цю копію, коли слоти заповняться
Keep this backup: the rotation never deletes a locked backup ||| Зберегти цю копію: ротація ніколи не видаляє закріплені копії
Choose a saves folder, a runner's data folder, or the runner folder ||| Виберіть папку сейвів, папку даних раннера або папку раннера
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID/saves, or the runner folder. ||| У цій папці сейвів не знайдено. Виберіть папку saves, папку data з TITLE_ID/saves або папку раннера.
Delete the backup "{0}" from {1}? This cannot be undone. ||| Видалити копію «{0}» від {1}? Це не можна скасувати.
This backup is locked. ||| Ця копія закріплена.
Close the running game and wait for an install to finish before changing saves. ||| Закрийте запущену гру й дочекайтеся кінця встановлення, перш ніж змінювати сейви.
No runner has a saves folder yet. Start a runner and save once, so its saves folder (data/TITLE_ID/saves) is made. ||| Ще в жодного раннера немає папки сейвів. Запустіть раннер і збережіться, щоб з'явилася його папка (data/TITLE_ID/saves).
Restore "{0}" into: ||| Відновити «{0}» у:
Restore this save into {0}? ||| Відновити цей сейв у {0}?
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| Поточний сейв там спершу копіюється, потім замінюється. Замінену папку також залишено як saves.replaced до наступного відновлення чи встановлення.
Cancel ||| Скасувати
Install "{0}" into: ||| Встановити «{0}» у:
Install this save into {0}? ||| Встановити цей сейв у {0}?
No installed runner has a saves folder yet. ||| Ще в жодного встановленого раннера немає папки сейвів.
Export the saves of: ||| Експортувати сейви:
Choose the saves folder ||| Виберіть папку saves
The folder must be named "saves". Choose the saves folder itself. ||| Папка має називатися «saves». Виберіть саму папку saves.
A name for this save: ||| Назва для цього сейву:
Delete the save "{0}" from this Mac? This cannot be undone. ||| Видалити сейв «{0}» з цього Mac? Це не можна скасувати.
Loading the saves list... ||| Завантаження списку сейвів...
Could not load the saves list: {0} The last loaded list is still shown. ||| Не вдалося завантажити список сейвів: {0} Показано останній завантажений список.
Downloading {0}... ||| Завантаження {0}...
Backing up {0}... ||| Копіювання {0}...
Installed "{0}" into {1}. {2} ||| «{0}» встановлено в {1}. {2}
Install failed: {0} ||| Не вдалося встановити: {0}
Saved "{0}" on this Mac. ||| «{0}» збережено на цьому Mac.
Could not save it: {0} ||| Не вдалося зберегти: {0}
Deleted "{0}". ||| «{0}» видалено.
Could not delete it: {0} ||| Не вдалося видалити: {0}
Copied ||| Скопійовано
Copy path ||| Скопіювати шлях
The version you have, and when the launcher looks for a new one. ||| Ваша версія і те, коли лаунчер шукає нову.
This launcher is two or more releases behind. Update it: runners and fixes change quickly, and old versions stop working with them. ||| Цей лаунчер відстав на два чи більше випуски. Оновіть його: раннери й виправлення швидко змінюються, і старі версії перестають з ними працювати.
""";
}
