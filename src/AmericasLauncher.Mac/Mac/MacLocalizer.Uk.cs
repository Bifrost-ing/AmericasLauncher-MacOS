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
Aspect ratio: {0} ||| Співвідношення сторін: {0}
Resolution: {0} ||| Роздільність: {0}
Fit my screen: ON ||| Під мій екран: ON
Fit my screen: OFF ||| Під мій екран: OFF
{0} (screen) ||| {0} (екран)
auto ({0}) ||| авто ({0})
On: at each start the launcher sizes the game to the display it is on, in that display's shape (32:9 on a super-ultrawide, 16:10 on a MacBook below the notch), so the picture fills it with no black bars and nothing stretched. Resolution then picks how tall (1080 by default). Off: the runner's own size. ||| On: під час кожного запуску лаунчер підганяє гру під екран, на якому він відкритий, у формі цього екрана (32:9 на суперультраширокому, 16:10 на MacBook під вирізом), щоб картинка заповнювала його без чорних смуг і без розтягування. «Роздільність» тоді вибирає висоту (типово 1080). Off: власний розмір раннера.
Click to cycle the picture's shape: default (the runner's own), then each shape this runner draws, such as 16:9, 21:9 or 32:9. Pick your screen's shape: the game draws its picture and HUD in it, with no black bars and nothing stretched. It applies at the next start. ||| Натисніть, щоб перемкнути форму картинки: типова (як у раннера), далі кожна форма, яку малює цей раннер, наприклад 16:9, 21:9 або 32:9. Виберіть форму свого екрана: гра малює в ній картинку й HUD, без чорних смуг і без розтягування. Застосовується під час наступного запуску.
Click to cycle the output sizes of the chosen aspect ratio. A larger size is sharper and costs more GPU time. It is the same setting as Resolution in Game settings, and applies at the next start. ||| Натисніть, щоб перемкнути розміри виводу для вибраного співвідношення сторін. Більший розмір чіткіший і коштує більше часу GPU. Це те саме налаштування, що «Роздільність» у «Налаштуваннях гри»; застосовується під час наступного запуску.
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
{0} folders, see Clear All Caches ||| {0} папок, див. «Очистити всі кеші»
Cache ||| Кеш
Clear cache ||| Очистити кеш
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
# ---- WinMac launch tiles (v0.1.7) and the runner add-on
The title's output size (its display modes on the Series S profile); the 3D picture is drawn smaller and scaled up to it. A new size translates shaders again on its first starts. ||| Розмір виводу гри (її режими екрана в профілі Series S); 3D-картинка малюється меншою й масштабується до нього. Новий розмір на перших запусках знову перекладає шейдери.
The title's output size (its display modes on the Series S profile); the 3D picture is drawn smaller and scaled up to it. A new size translates shaders again on its first starts. Also sets the smaller UI memory pool that goes with it. Needs a graphics preset. ||| Розмір виводу гри (її режими екрана в профілі Series S); 3D-картинка малюється меншою й масштабується до нього. Новий розмір на перших запусках знову перекладає шейдери. Також ставить менший пул пам'яті інтерфейсу під цей розмір. Потрібен пресет графіки.
World ||| Світ
Start-up ||| Запуск гри
FSR 4 upscaler: launch variables ||| Апскейлер FSR 4: змінні запуску
Window and display: launch variables ||| Вікно й дисплей: змінні запуску
Crowds, traffic and draw distance: launch variables ||| Натовп, трафік і дальність прорисовки: змінні запуску
Shader preparation and intro: launch variables ||| Підготовка шейдерів та інтро: змінні запуску
Keyboard and controller: launch variables ||| Клавіатура й геймпад: змінні запуску
Render quality ||| Якість рендерингу
Aspect ratio ||| Співвідношення сторін
Retina drawing ||| Retina-рендеринг
M1 and M2 profile ||| Профіль M1 і M2
FSR 4 ||| FSR 4
FSR 4 model ||| Модель FSR 4
Crowd density ||| Густота натовпу
Traffic density ||| Густота трафіку
Draw distance ||| Дальність прорисовки
Shader preparation ||| Підготовка шейдерів
Preparation workers ||| Потоки підготовки
Intro movies ||| Інтро-ролики
Control layout ||| Розкладка керування
on ||| увімк
off ||| вимк
fit 16:9 ||| вписати 16:9
stretch to fill ||| розтягнути на все вікно
automatic ||| автоматично
rescan before launch ||| перевірити перед запуском
prepare only ||| лише підготувати
skip ||| пропустити
Install FSR 4 ||| Встановити FSR 4
Reinstall FSR 4 ||| Перевстановити FSR 4
■  Cancel ||| ■  Скасувати
The size the title draws before the upscaler scales it up. balanced (58 %) is WinMac's default: 1120x624 for 1080p. quality is the title's own size (1280x720 for 1080p), sharper and slower; the percentages lie between. ||| Розмір, у якому гра малює картинку перед апскейлом. balanced (58 %) — типовий для WinMac: 1120x624 для 1080p. quality — власний розмір гри (1280x720 для 1080p), чіткіше й повільніше; відсотки — проміжні варіанти.
fit 16:9 (WinMac's default) keeps the picture 16:9 with black bars where the window or screen is wider or taller. stretch to fill uses the whole window and can distort the picture. With an ultrawide Resolution, default is stretch to fill: the game then draws its picture in that shape. ||| «вписати 16:9» (типово у WinMac) тримає картинку 16:9 з чорними смугами, де вікно чи екран ширші або вищі. «розтягнути на все вікно» заповнює все вікно, але може спотворити картинку. З ультрашироким розміром типово стоїть «розтягнути на все вікно»: гра тоді малює картинку в цій формі.
on (the default) draws at the display's own pixels. Turn it off if the game window stays black. ||| «увімк» (типово) малює в рідних пікселях дисплея. Вимкніть, якщо вікно гри лишається чорним.
Experimental, for M1 and M2 Macs: 720p output and no Retina drawing (on M2 also a fence that keeps indirect compute in order). A Resolution or Retina drawing set here wins over it. Other Macs ignore it. ||| Експериментально, для Mac на M1 і M2: вивід 720p і без Retina-рендерингу (на M2 ще й бар'єр, що тримає непрямі обчислення в порядку). Роздільність або Retina-рендеринг, задані тут, мають перевагу. Інші Mac його ігнорують.
AMD's FSR 4 upscales in MetalFX temporal's place: thin things such as overhead wires stay whole while the camera moves. Install it first (the Install FSR 4 button on this runner's page). Fast on M5; on M1 to M4 it is experimental and slower. Needs 1920x1080 output. Without it installed, MetalFX upscales. ||| FSR 4 від AMD масштабує замість MetalFX temporal: тонкі речі, як-от дроти над дорогою, лишаються цілими, коли камера рухається. Спершу встановіть його (кнопка «Встановити FSR 4» на сторінці цього раннера). Швидкий на M5; на M1–M4 експериментальний і повільніший. Потрібен вивід 1920x1080. Якщо не встановлено, масштабує MetalFX.
lite (the default) is FSR 4.1.2 INT8 Lite, the fastest. lite-pixfix adds the port's pixelization fix. full is the 4.1.1 model, full-exact the same with exact math, full-lossy the 4.1.1 model on fewer frames. The full models cost more GPU time. ||| lite (типово) — FSR 4.1.2 INT8 Lite, найшвидша. lite-pixfix додає виправлення пікселізації від порту. full — модель 4.1.1, full-exact — те саме з точною математикою, full-lossy — модель 4.1.1 на меншій кількості кадрів. Повні моделі коштують більше часу GPU.
How many people are about, as a part of the title's own crowd. WinMac's default is 50 %; 100 % is the title's own. Lower is lighter on the CPU. ||| Скільки людей на вулицях, як частка власного натовпу гри. Типово у WinMac 50 %; 100 % — як у самій грі. Менше — легше для процесора.
The same for vehicles, on the road and parked. WinMac's default is 50 %; 100 % is the title's own. ||| Те саме для машин, на дорозі й припаркованих. Типово у WinMac 50 %; 100 % — як у самій грі.
How far the world's detail is drawn, as a part of the title's own. WinMac's default is 70 %; 100 % leaves it alone. Lower is lighter, and far things appear later. ||| Як далеко малюються деталі світу, як частка власної дальності гри. Типово у WinMac 70 %; 100 % лишає як є. Менше — легше, а далекі об'єкти з'являються пізніше.
automatic (the default) translates the shader pack before the game starts when it changed, and skips it after a finished pass. rescan before launch checks the pack again. prepare only prepares the shaders and exits without starting the game. off skips preparation and uses what is already in the cache. ||| «автоматично» (типово) перекладає пакет шейдерів перед стартом гри, коли він змінився, і пропускає після завершеного проходу. «перевірити перед запуском» перевіряє пакет знову. «лише підготувати» готує шейдери й виходить, не запускаючи гру. «вимк» пропускає підготовку й бере те, що вже є в кеші.
How many shaders are prepared at once (WinMac's default is 4). More is faster on Macs with more cores and memory. ||| Скільки шейдерів готується одночасно (типово у WinMac 4). Більше — швидше на Mac з більшою кількістю ядер і пам'яті.
skip tells the game its intro movies are not there, so it goes straight on. If a start hangs at a black screen with it on, set it back to default. ||| «пропустити» каже грі, що інтро-роликів немає, тож вона йде одразу далі. Якщо з цим старт зависає на чорному екрані, поверніть default.
pc (the default): the PC layout with mouse look. legacy: the older keyboard table. xbox: the layout from before WinMac's PR #21, with Xbox prompts, stick-based mouse look and F8 to release the mouse. ||| pc (типово): PC-розкладка з оглядом мишею. legacy: старіша таблиця клавіш. xbox: розкладка до PR #21 WinMac, з підказками Xbox, оглядом стіком і F8 для звільнення миші.
Play with ||| Грати на
Combine keyboard and controllers ||| Об'єднати клавіатуру й геймпади
Mouse speed ||| Швидкість миші
keyboard and mouse ||| клавіатура й миша
Xbox controller ||| геймпад Xbox
DualSense / PlayStation controller ||| геймпад DualSense / PlayStation
Nintendo controller ||| геймпад Nintendo
on (the default): the keyboard, mouse and every controller act as one player. off: each controller is a player of its own. ||| «увімк» (типово): клавіатура, миша й усі геймпади діють як один гравець. «вимк»: кожен геймпад — окремий гравець.
Camera speed for the mouse and trackpad (1 is the default). ||| Швидкість камери для миші й трекпада (типово 1).
# ---- WinMac.app options, quick sets, button mappings
The title's output size (its display modes on the Series S profile); the 3D picture is drawn smaller and scaled up to it. A new size translates shaders again on its first starts. 2560x1440 and 3840x2160 need the Series X console. The ultrawide sizes (21:9: 2560x1080 and 3440x1440; 32:9: 3840x1080 and 5120x1440) need WinMac 0.1.10 or newer: the game draws its picture and HUD in that shape, for a screen of the same shape. A larger size costs more GPU time: 5120x1440 is close to 3840x2160. fit my screen: the launcher picks the size at each start from the display it is on, in that display's shape. ||| Розмір виводу гри (її режими екрана в профілі Series S); 3D-картинка малюється меншою й масштабується до нього. Новий розмір на перших запусках знову перекладає шейдери. 2560x1440 і 3840x2160 потребують консолі Series X. Ультраширокі розміри (21:9: 2560x1080 і 3440x1440; 32:9: 3840x1080 і 5120x1440) потребують WinMac 0.1.10 або новішого: гра малює картинку й HUD у цій формі, для екрана тієї ж форми. Більший розмір коштує більше часу GPU: 5120x1440 близький до 3840x2160. «fit my screen» (під мій екран): лаунчер під час кожного запуску вибирає розмір за екраном, на якому він відкритий, у формі цього екрана.
Upscaler: launch variables ||| Апскейлер: змінні запуску
Frame-rate counter and F10 menu: launch variables ||| Лічильник кадрів і меню F10: змінні запуску
Mouse, sticks and steering: launch variables ||| Миша, стіки й кермування: змінні запуску
Memory: launch variables ||| Пам'ять: змінні запуску
Compute and hybrid rays: launch variables ||| Обчислювальні й гібридні промені: змінні запуску
Ray tracing ||| Трасування променів
Counter size ||| Розмір лічильника
In-game settings menu (F10) ||| Меню налаштувань у грі (F10)
Press Enter on start-up ||| Натискати Enter на старті
Mouse look ||| Огляд мишею
Mouse dead zone ||| Мертва зона миші
Stick dead zone ||| Мертва зона стіка
Gradual steering ||| Плавне кермування
Memory preset ||| Набір пам'яті
Texture levels to skip ||| Пропустити рівні текстур
Metal budget (GB) ||| Бюджет Metal (ГБ)
Release unused textures ||| Звільняти невикористані текстури
Prevent App Nap ||| Не давати App Nap
Bypass shader cache ||| Оминати кеш шейдерів
Bundled compute helpers ||| Вбудовані обчислювальні помічники
Traversal mode ||| Режим обходу
Load all replacements ||| Завантажувати всі заміни
FSR 4 Lite ||| FSR 4 Lite
FSR 4 Lite + pixel fix ||| FSR 4 Lite + виправлення пікселів
FSR 4.1.1 full model ||| FSR 4.1.1, повна модель
FSR 4.1.1 full, exact math ||| FSR 4.1.1 повна, точна математика
FSR 4.1.1 full, lossy ||| FSR 4.1.1 повна, з втратами
MetalFX temporal ||| MetalFX temporal
MetalFX spatial ||| MetalFX spatial
bilinear ||| білінійний
the game's own ||| власний гри
16 GB Mac ||| Mac на 16 ГБ
previous ||| попередній
standard ||| стандартний
experimental ||| експериментальний
How big the frame-rate counter at the top is drawn, 1 to 6. ||| Наскільки великим малюється лічильник кадрів угорі, від 1 до 6.
on (the default): F10, fn+F10 or View + Menu on a pad opens WinMac's settings over the game. off hides it. ||| «увімк» (типово): F10, fn+F10 або View + Menu на геймпаді відкривають налаштування WinMac поверх гри. «вимк» ховає їх.
on (the default): the launcher presses Enter 20, 30 and 40 seconds in, so the game passes its first screens by itself. off leaves them to you. ||| «увімк» (типово): через 20, 30 і 40 секунд натискається Enter, тож гра сама проходить перші екрани. «вимк» лишає їх вам.
on (the default): moving the mouse turns the camera. Click the game window to capture the mouse; F6 or Option+Esc releases it. ||| «увімк» (типово): рух миші повертає камеру. Клацніть у вікні гри, щоб захопити мишу; F6 або Option+Esc її відпускає.
Small mouse movements below this are ignored. ||| Рухи миші, менші за це, ігноруються.
A controller stick's movement below this is ignored (0.15 by default). Raise it if the camera or character drifts. ||| Рух стіка, менший за це, ігнорується (типово 0.15). Збільште, якщо камера чи персонаж «пливуть».
on (the default): A and D steer to full lock in about a tenth of a second, so cars do not jerk. off steers at once. ||| «увімк» (типово): A і D повертають кермо до упору приблизно за десяту частку секунди, тож машини не смикаються. «вимк» повертає одразу.
16 GB Mac: WinMac's set for Macs with 16 GB of memory (textures given up earlier, shader containers kept on disk). The launcher's recommended settings already pick it on 16 and 18 GB Macs. ||| «Mac на 16 ГБ»: набір WinMac для Mac з 16 ГБ пам'яті (текстури звільняються раніше, контейнери шейдерів лишаються на диску). Рекомендовані налаштування лаунчера вже вмикають його на Mac з 16 і 18 ГБ.
Leaves out the finest levels of large textures: saves memory, textures look softer. 0 is the default. ||| Пропускає найдрібніші рівні великих текстур: економить пам'ять, текстури м'якші. Типово 0.
Above this much GPU memory, WinMac gives empty heaps back at once. Lower helps a small Mac keep room for macOS. ||| Понад стільки пам'яті GPU WinMac одразу віддає порожні купи. Менше значення допомагає малому Mac лишити місце для macOS.
on: frees textures the game is not using when the GPU nears its memory limit. ||| «увімк»: звільняє текстури, які гра не використовує, коли GPU наближається до межі пам'яті.
on (the default): macOS does not slow the game down when its window is in the background. ||| «увімк» (типово): macOS не сповільнює гру, коли її вікно на задньому плані.
on: builds every Metal pipeline again instead of reading the saved ones. Only for troubleshooting: starts get much slower. ||| «увімк»: будує кожен пайплайн Metal заново замість збережених. Лише для пошуку проблем: старти стають значно повільнішими.
With Compute rays: on (the default) uses WinMac's eight faster compute shaders for indirect lighting, clouds and more. off uses the game's own, translated. ||| З обчислювальними променями: «увімк» (типово) бере вісім швидших обчислювальних шейдерів WinMac для непрямого освітлення, хмар тощо. «вимк» — власні шейдери гри, перекладені.
With Compute rays: how rays walk the scene. standard (3) is the default, previous (2) the older box test, experimental (4) builds on 3. ||| З обчислювальними променями: як промені обходять сцену. «стандартний» (3) — типовий, «попередній» (2) — старіша перевірка, «експериментальний» (4) — розвиток 3.
With Hybrid rays: on loads every bundled tracing replacement as well. Hardware rays always loads them. ||| З гібридними променями: «увімк» додатково завантажує всі вбудовані заміни трасування. Апаратні промені завантажують їх завжди.
Fastest ||| Найшвидше
Balanced ||| Збалансовано
Best picture ||| Найкраща картинка
Reset all ||| Скинути все
720p output, balanced render quality, MetalFX, fewer people and cars, shorter draw distance. For any Mac, and the first choice on 16 GB. ||| Вивід 720p, якість рендерингу balanced, MetalFX, менше людей і машин, коротша прорисовка. Для будь-якого Mac і перший вибір на 16 ГБ.
1080p at the game's own render size (quality), FSR 4 Lite where it is installed, the game's own crowds, traffic and draw distance. Needs a fast Mac (M3 Pro or newer, 24 GB or more). ||| 1080p у власному розмірі рендерингу гри (quality), FSR 4 Lite, якщо встановлено, натовп, трафік і прорисовка як у самій грі. Потрібен швидкий Mac (M3 Pro або новіший, 24 ГБ і більше).
Every option on this page back to default: WinMac's own choices and the launcher's recommended settings. ||| Усі параметри на цій сторінці — назад до типових: власний вибір WinMac і рекомендовані налаштування лаунчера.
Quick set-up: one click picks the main options for you. You can change any of them below. ||| Швидке налаштування: один клік обирає головні параметри за вас. Будь-який з них можна змінити нижче.
Set every option on this page back to default? ||| Повернути всі параметри на цій сторінці до типових?
Prepare recent pipelines ||| Підготувати недавні пайплайни
Builds the Metal pipelines you used in earlier play again, with your current settings, then quits. Useful after a cache reset or an update: the first minutes of play get smoother. Takes several minutes. ||| Знову будує пайплайни Metal з ваших попередніх ігор з поточними налаштуваннями й закривається. Корисно після скидання кешу чи оновлення: перші хвилини гри стають плавнішими. Триває кілька хвилин.
Preparing the Metal pipelines of your earlier play. This takes several minutes; the game quits by itself. ||| Готую пайплайни Metal з ваших попередніх ігор. Це займе кілька хвилин; гра закриється сама.
Button mappings ||| Кнопки керування
Which keys, mouse buttons and controller buttons do what in the game. ||| Які клавіші, кнопки миші й геймпада що роблять у грі.
Filter actions or keys ||| Пошук дії або клавіші
Keyboard and mouse ||| Клавіатура й миша
Choose what each physical button sends to the game. All connected controllers share this layout; the prompts show the game button. ||| Оберіть, що кожна фізична кнопка надсилає грі. Усі під'єднані геймпади мають цю розкладку; підказки показують кнопку гри.
Type the keys for each action, separated by commas, or NONE to unbind. MOUSE1, MOUSE2 and MOUSE3 are the left, right and middle buttons. ||| Впишіть клавіші для кожної дії через кому або NONE, щоб зняти призначення. MOUSE1, MOUSE2 і MOUSE3 — ліва, права й середня кнопки.
Changes apply on the next launch. ||| Зміни діють з наступного запуску.
Check the binding for {0} ||| Перевірте призначення для {0}
Button mappings saved: {0} ||| Кнопки керування збережено: {0}
Unbound ||| Не призначено
The button mappings come with WinMac's source: press Install / Update first. ||| Кнопки керування йдуть із кодом WinMac: спершу натисніть «Встановити / Оновити».
Auto Update ||| Автооновлення
Show Pre-launch Tips ||| Поради перед запуском
Recommended settings ||| Рекомендовані налаштування
Automatic backup ||| Автоматичні копії
Choose… ||| Обрати…
The runner's settings for the game, the same as its F10 menu. Changes apply at the next start; "default" keeps the runner's own choice. ||| Налаштування раннера для гри — ті самі, що в його меню F10. Зміни діють з наступного запуску; «default» лишає вибір самого раннера.
Tools ||| Інструменти
Activity log ||| Журнал
What the runner prints while it downloads, builds and runs ||| Що раннер пише, поки завантажується, збирається й працює
Automatic ||| Автоматично
Xbox ||| Xbox
DualSense ||| DualSense
Nintendo ||| Nintendo
Keyboard, mouse and any paired controller all work; the prompts show your keys. ||| Працюють клавіатура, миша й будь-який під'єднаний геймпад; підказки показують ваші клавіші.
The game sees no controller and shows your keys in its prompts. ||| Гра не бачить геймпада й показує ваші клавіші в підказках.
Pair the controller with macOS first (System Settings, Bluetooth). The prompts show Xbox buttons. ||| Спершу під'єднайте геймпад до macOS (Системні параметри, Bluetooth). Підказки показують кнопки Xbox.
Pair the controller with macOS first (System Settings, Bluetooth). The prompts show PlayStation buttons. ||| Спершу під'єднайте геймпад до macOS (Системні параметри, Bluetooth). Підказки показують кнопки PlayStation.
Pair the controller with macOS first (System Settings, Bluetooth). The prompts show Nintendo buttons. ||| Спершу під'єднайте геймпад до macOS (Системні параметри, Bluetooth). Підказки показують кнопки Nintendo.
Button mappings… ||| Кнопки керування…
Open on GitHub ||| Відкрити на GitHub
Uninstall… ||| Видалити…
Advanced ||| Розширені
Launch options for experienced users: extra arguments and environment variables ||| Параметри запуску для досвідчених: додаткові аргументи й змінні середовища
What the runner's project recommends; the launcher uses it at every start unless Recommended settings is off in Settings. ||| Що радить проєкт раннера; лаунчер застосовує це на кожному запуску, якщо в Settings не вимкнено «Рекомендовані налаштування».
Each runner's project recommends settings for running the game on a Mac, and the launcher uses them at every start. What a runner recommends is on its page, under Advanced; your own launch options win over it. ||| Проєкт кожного раннера радить налаштування для гри на Mac, і лаунчер застосовує їх на кожному запуску. Що саме радить раннер — на його сторінці, у розділі «Розширені»; ваші власні параметри запуску мають перевагу.
working… ||| виконується…
Downloading update ||| Завантажую оновлення
Removing ||| Видаляю
Deleting the pipeline cache ||| Видаляю кеш пайплайнів
Clearing caches ||| Очищаю кеші
Install updates automatically ||| Встановлювати оновлення автоматично
A new version is installed as soon as the launcher opens. ||| Нова версія встановлюється, щойно відкривається лаунчер.
Your own runners ||| Ваші власні раннери
Up to three runners from GitHub that are not in the list. Paste the repository's address, for example https://github.com/Marvisak/VIctory; each one gets a page under Launch. ||| До трьох раннерів з GitHub, яких немає в списку. Вставте адресу репозиторію, наприклад https://github.com/Marvisak/VIctory; кожен отримає сторінку в розділі Launch.
Slot 1 ||| Слот 1
Slot 2 ||| Слот 2
Slot 3 ||| Слот 3
Calculating sizes… ||| Обчислюю розміри…
No runners installed yet. ||| Ще не встановлено жодного раннера.
Clear All Caches… ||| Очистити всі кеші…
Deletes every runner's shader and pipeline cache. Runners, the game and saves are kept; the next starts translate shaders again. ||| Видаляє кеш шейдерів і пайплайнів усіх раннерів. Раннери, гра й збереження лишаються; наступні запуски знову перекладуть шейдери.
Start Over ||| Почати з нуля
Start Over… ||| Почати з нуля…
Deletes all runners with their game data and saves, the caches, the save backups and the launcher's settings, as on a first start. The game files you chose are not touched. Copy any save you want to keep first. ||| Видаляє всі раннери разом з даними гри й збереженнями, кеші, резервні копії збережень і налаштування лаунчера, як при першому запуску. Вибрані вами файли гри не зачіпаються. Спершу скопіюйте збереження, які хочете залишити.
This deletes all runners with their game data and saves, the caches, the save backups and the launcher's settings. It cannot be undone.\n\nStart over? ||| Буде видалено всі раннери разом з даними гри й збереженнями, кеші, резервні копії збережень і налаштування лаунчера. Скасувати це неможливо.\n\nПочати з нуля?
Done. The launcher is as on a first start. ||| Готово. Лаунчер такий, як при першому запуску.
Starting over ||| Починаю з нуля
Saved in the runner's settings.ini. ||| Зберігається у settings.ini раннера.
Start the game once with this runner: it writes the file with every option. ||| Запустіть гру з цим раннером один раз: він створить файл з усіма параметрами.
# ---- WinMac 0.1.8: reduced-grid FSR 4, screen effects, native DualSense
Sets up AMD's FSR 4 upscaler for WinMac through a community Metal port (its v4.7 release): a 31 MB download and about a minute of building. Needs macOS 26 or newer and Xcode's Metal toolchain. Once installed, FSR 4 Lite upscales by default; Game Settings, Picture, Upscaler picks another model. ||| Встановлює апскейлер AMD FSR 4 для WinMac через спільнотний порт на Metal (його реліз v4.7): завантаження 31 МБ і близько хвилини збирання. Потрібні macOS 26 або новіша та Metal toolchain з Xcode. Після встановлення FSR 4 Lite апскейлить типово; іншу модель можна вибрати в Налаштуваннях гри, Картинка, Апскейлер.
What scales the picture up to the output size. FSR 4 Lite is WinMac's default on every Mac once FSR 4 is installed (the Install FSR 4 button), else MetalFX temporal, sharp and fast. FSR 4 keeps thin things such as overhead wires steady in motion and needs 1920x1080 output; on M1 to M4 it costs more GPU time than on M5, so choose MetalFX temporal there if the frame rate matters more. The full models cost more than Lite; the reduced-grid ones cost less and lose some detail, and need FSR 4 installed again (Reinstall FSR 4) if it was installed before WinMac 0.1.8. Picking here clears the upscaler chosen in the F10 menu, which would win over it. ||| Що масштабує картинку до розміру виводу. FSR 4 Lite — типовий вибір WinMac на всіх Mac, щойно FSR 4 встановлено (кнопка Install FSR 4), інакше MetalFX temporal, чіткий і швидкий. FSR 4 тримає тонкі речі, як-от дроти над дорогою, стабільними в русі й потребує виводу 1920x1080; на M1–M4 він забирає більше часу GPU, ніж на M5, тож там вибирайте MetalFX temporal, якщо FPS важливіший. Повні моделі дорожчі за Lite; моделі зі зменшеною сіткою дешевші, але втрачають частину деталей і потребують повторного встановлення FSR 4 (Reinstall FSR 4), якщо його встановили до WinMac 0.1.8. Вибір тут скидає апскейлер з меню F10, який інакше мав би перевагу.
WinMac's own defaults: the game's 1080p output at balanced render quality (58 %) with FSR 4 Lite where it is installed, else MetalFX. ||| Власні типові налаштування WinMac: вивід гри 1080p зі збалансованою якістю рендеру (58 %) і FSR 4 Lite там, де його встановлено, інакше MetalFX.
What you play with. keyboard and mouse: the game sees no controller and shows your keys in its prompts. A controller: pair it with macOS first; the game shows its buttons (Xbox, DualSense / PlayStation or Nintendo) and the keyboard and mouse keep working. whatever I used last: the prompts follow the last device used (with a DualSense on native input, the DualSense tab). The xbox control layout always shows Xbox buttons. ||| На чому ви граєте. клавіатура й миша: гра не бачить геймпада й показує ваші клавіші в підказках. Геймпад: спершу підключіть його в macOS; гра показує його кнопки (Xbox, DualSense / PlayStation або Nintendo), а клавіатура й миша далі працюють. те, чим грав останнім: підказки йдуть за останнім пристроєм (з DualSense на рідному вводі, вкладка DualSense). Розкладка xbox завжди показує кнопки Xbox.
Controller rumble (Wine) ||| Вібрація геймпада (Wine)
Vibration of Xbox and other controllers through Wine; off by default. A DualSense on native input vibrates through its own settings (the DualSense tab). ||| Вібрація Xbox та інших геймпадів через Wine; типово вимкнена. DualSense на рідному вводі вібрує за власними налаштуваннями (вкладка DualSense).
Flicker and flash fixes: launch variables ||| Виправлення мерехтіння й спалахів: змінні запуску
Screen effects: launch variables ||| Екранні ефекти: змінні запуску
Input and prompts: launch variables ||| Ввід і підказки: змінні запуску
Vibration: launch variables ||| Вібрація: змінні запуску
Driving and game effects: launch variables ||| Водіння та ефекти гри: змінні запуску
Touchpad, light and USB: launch variables ||| Тачпад, світло й USB: змінні запуску
Controller speaker and radio: launch variables ||| Динамік геймпада й радіо: змінні запуску
FSR 4 Lite, reduced grid ||| FSR 4 Lite, зменшена сітка
FSR 4.1.1 full, reduced grid ||| FSR 4.1.1 повна, зменшена сітка
whatever I used last ||| те, чим грав останнім
Reflection speckle fix ||| Виправлення цяток у відбиттях
on: clears stale ray directions, so reflections show no colored flashes with stand-in lighting. Off by default. ||| увімк: очищає застарілі напрямки променів, тож відбиття не дають кольорових спалахів із замінним освітленням. Типово вимкнено.
Scenery flicker fix ||| Виправлення мерехтіння пейзажу
on: waits for the GPU before culling distant scenery. Can stop trees and buildings blinking out for a frame, but may lower the frame rate. Off by default. ||| увімк: чекає на GPU перед відсіканням далеких об'єктів. Може прибрати зникання дерев і будівель на кадр, але може знизити FPS. Типово вимкнено.
Depth of field ||| Глибина різкості
off keeps the whole picture in focus, backgrounds in cutscenes and when aiming included. A change translates those shaders again on the next start. ||| вимк тримає всю картинку різкою, разом із фоном у кат-сценах і під час прицілювання. Зміна знову перекладає ці шейдери під час наступного запуску.
Dark screen edges ||| Темні краї екрана
off removes the dark gradient at the top and bottom of the screen. It is strongest at night. ||| вимк прибирає темний градієнт угорі й унизу екрана. Найсильніший він уночі.
Vignette ||| Віньєтка
off removes the darker corners. ||| вимк прибирає темніші кути.
Heat haze ||| Марево від спеки
off removes heat shimmer. The sky and haze stay. ||| вимк прибирає тремтіння повітря від спеки. Небо й серпанок лишаються.
Native DualSense input ||| Рідний ввід DualSense
To play with a DualSense: connect it to the Mac (USB cable, or pair it in System Settings → Bluetooth) and set this to on. That is all: on also sets Play with to whatever I used last, so the game sees the controller. You get the DualSense's own vibration, adaptive triggers, light bar and touchpad. The other rows on this tab only work with this on. Off by default; applies on the next game start. ||| Щоб грати на DualSense: підключіть його до Mac (кабелем USB або в Системних параметрах → Bluetooth) і виберіть тут увімк. Більше нічого не треба: увімк також ставить «Грати на» на «те, чим грав останнім», тож гра бачить геймпад. Ви отримаєте власну вібрацію DualSense, адаптивні тригери, світлову панель і тачпад. Інші рядки цієї вкладки працюють лише з цим увімкненим. Типово вимкнено; діє з наступного запуску гри.
Native feedback ||| Рідний відгук
on (the default): vibration, triggers and light. input only: buttons and sticks alone. The DualSense page of the F10 menu needs it. ||| увімк (типово): вібрація, тригери й світло. лише ввід: тільки кнопки й стіки. Сторінка DualSense у меню F10 потребує цього.
input only ||| лише ввід
Diagnostic trace ||| Діагностичний журнал
on: writes controller activity summaries to the game log. ||| увімк: записує підсумки активності геймпада в журнал гри.
Grip vibration ||| Вібрація рукояток
Strength of the grips' vibration, 0 to 10 (10 by default). ||| Сила вібрації рукояток, від 0 до 10 (типово 10).
Soft vibration boost ||| Підсилення слабкої вібрації
Lifts faint effects while keeping silence silent and full impacts as they are. Off by default. ||| Підсилює слабкі ефекти, лишаючи тишу тишею, а повні удари такими, як є. Типово вимкнено.
light ||| легке
medium ||| середнє
high ||| сильне
Short grip pulses ||| Короткі імпульси рукояток
on: short pulses in the grips. Off by default. ||| увімк: короткі імпульси в рукоятках. Типово вимкнено.
Grip routing ||| Розподіл між рукоятками
combined (the default) or split: low and high tones in separate grips when both are available. ||| разом (типово) або окремо: низькі й високі тони в різних рукоятках, коли доступні обидві.
combined ||| разом
split ||| окремо
Trigger vibration ||| Вібрація тригерів
Strength of the triggers' vibration, 0 to 10 (10 by default). Resistance takes priority during a vehicle stop. ||| Сила вібрації тригерів, від 0 до 10 (типово 10). Під час упору в машині пріоритет має опір.
Adaptive triggers for driving ||| Адаптивні тригери для водіння
on: R2 gets a stop at 70 % of its travel. Off by default. The other driving rows need it. ||| увімк: R2 отримує упор на 70 % ходу. Типово вимкнено. Інші рядки водіння потребують цього.
Brake resistance ||| Опір гальма
on: an L2 stop for the braking effects WinMac recognizes. ||| увімк: упор L2 для ефектів гальмування, які розпізнає WinMac.
Game effects ||| Ефекти гри
on: the game's own light bar colors, adaptive triggers and more brake detection. ||| увімк: власні кольори світлової панелі гри, адаптивні тригери й краще розпізнавання гальмування.
Early braking ||| Раннє гальмування
on: readies L2 after acceleration and between quick brake taps, and retries short L2 pulls. Needs Brake resistance and Game effects. ||| увімк: готує L2 після прискорення й між швидкими натисканнями гальма та повторює короткі натискання L2. Потрібні Опір гальма й Ефекти гри.
Adaptive speed limiter ||| Адаптивний обмежувач швидкості
allow: changes driving input. Brake or squeeze R2 to 88 % to override; F10 can pause it. Off by default. ||| дозволити: змінює ввід під час водіння. Щоб перебити, гальмуйте або втисніть R2 на 88 %; F10 може його призупинити. Типово вимкнено.
allow ||| дозволити
Vehicle resistance ||| Опір у машині
How hard R2 pushes back in a vehicle (20 % by default). ||| Наскільки сильно R2 опирається в машині (типово 20 %).
Adaptive resistance ||| Адаптивний опір
The game's trigger effects outside vehicles, 0 to 10 (5 with Game effects, else 0). Needs Game effects. ||| Ефекти тригерів гри поза машинами, від 0 до 10 (5 з Ефектами гри, інакше 0). Потрібні Ефекти гри.
Touchpad ||| Тачпад
click (the default): a click sends View. map: drag and pinch the map (needs Map gestures). swipes: swipes tap the D-pad. both: map and swipes. ||| клік (типово): клік надсилає View. мапа: перетягування й масштабування мапи (потрібні Жести мапи). свайпи: свайпи натискають хрестовину. обидва: мапа й свайпи.
click ||| клік
map ||| мапа
swipes ||| свайпи
both ||| обидва
Map gestures ||| Жести мапи
on: map drag and pinch on the touchpad. A touchpad click always sends View. ||| увімк: перетягування й масштабування мапи на тачпаді. Клік тачпада завжди надсилає View.
Light bar ||| Світлова панель
system: macOS's color (the default; game with Game effects on). game: the game's colors, needs Game effects. Or a fixed color, or off. ||| система: колір macOS (типово; гра, коли ввімкнено Ефекти гри). гра: кольори гри, потрібні Ефекти гри. Або сталий колір, або вимк.
system ||| система
game ||| гра
blue ||| синій
red ||| червоний
amber ||| бурштиновий
white ||| білий
USB audio observer ||| USB-аудіо спостерігач
on: USB playback of the game's haptics by default. A muted or missing controller output falls back to ordinary vibration. The USB rows below need it. ||| увімк: типово відтворення тактильних ефектів гри через USB. Якщо вихід геймпада вимкнено чи його немає, працює звичайна вібрація. Рядки USB нижче потребують цього.
USB haptics ||| USB-тактильність
off, trace only or USB playback (the default with the USB audio observer on). One compatible wired DualSense; F10 shows what is available. ||| вимк, лише журнал або відтворення через USB (типово з увімкненим USB-аудіо спостерігачем). Один сумісний дротовий DualSense; F10 показує, що доступно.
trace only ||| лише журнал
USB playback ||| відтворення через USB
USB strength ||| Сила USB
Strength of USB vibration, 0 to 10 (10 by default). 0 also mutes the controller speaker. ||| Сила вібрації через USB, від 0 до 10 (типово 10). 0 також вимикає динамік геймпада.
USB detail enhancement ||| Підсилення деталей USB
Boosts quiet wired effects: standard up to 2.5×, strong (the default) up to 6×. Both keep full-scale impacts. ||| Підсилює тихі дротові ефекти: стандартне до 2,5×, сильне (типово) до 6×. Обидва зберігають повні удари.
strong ||| сильне
Temporary USB volume ||| Тимчасова гучність USB
on: raises a silent controller to −12 dB for USB playback and restores the old level after. Keep headphones unplugged. ||| увімк: піднімає гучність беззвучного геймпада до −12 дБ для відтворення через USB і потім повертає старий рівень. Не підключайте навушники.
Controller speaker ||| Динамік геймпада
USB only. on: GPS and phone ringing play from the controller (turns on the USB audio observer and the speaker trial with it). Bluetooth keeps sound on the Mac. Off by default. ||| Лише USB. увімк: GPS і дзвінки телефона звучать із геймпада (разом вмикає USB-аудіо спостерігач і пробний динамік). Через Bluetooth звук лишається на Mac. Типово вимкнено.
USB speaker trial ||| Пробний USB-динамік
on: the wired speaker controls in F10, through WinMac's speaker bridge (setup builds it). Needs the USB audio observer and USB playback. ||| увімк: керування дротовим динаміком у F10 через окремий міст WinMac для динаміка (його збирає setup). Потрібні USB-аудіо спостерігач і відтворення через USB.
Police scanner ||| Поліцейський сканер
dispatch plays when the game sends it; automatic adds nearby radio when it is quiet; off mutes only the scanner. Needs the controller speaker. ||| диспетчер звучить, коли гра його надсилає; автоматично додає ближнє радіо, коли тихо; вимк глушить лише сканер. Потрібен динамік геймпада.
dispatch ||| диспетчер
environmental radio ||| радіо довкола
Speaker volume ||| Гучність динаміка
Controller speaker volume, 0 to 10 (3 by default). 0 mutes only the controller speaker. ||| Гучність динаміка геймпада, від 0 до 10 (типово 3). 0 глушить лише динамік геймпада.
""";
}
