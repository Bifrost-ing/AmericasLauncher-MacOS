// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Mac;

// English text ||| French text. {0}, {1}: any text; {n0}: a number; \n: a line break. Lines starting with # are comments.
public static partial class MacLocalizer
{
    private const string FrData = """
# ---- sidebar and window
Github Page ||| Page GitHub
Home ||| Accueil
Launch ||| Lancer
Save ||| Sauvegardes
Mods ||| Mods
Soon ||| Bientôt
Coming soon: no Apple Silicon runner loads mods yet ||| Bientôt : aucun runner Apple Silicon ne charge encore de mods
Port Status ||| État du portage
Runners ||| Runners
Settings ||| Paramètres
Language ||| Langue
A new launcher update is available ||| Une mise à jour du launcher est disponible
Questions & Requests?\nClick here ||| Questions et demandes ?\nCliquez ici
# ---- home
Welcome to Americas Launcher ||| Bienvenue dans Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Installez un runner, choisissez vos paramètres et lancez votre propre copie du jeu. Le launcher est gratuit et le restera toujours.
Quick Play ||| Jeu rapide
Change Settings, New Setup, Delete Setup ||| Modifier les paramètres, nouvelle configuration, supprimer la configuration
Change Settings ||| Modifier les paramètres
New Setup ||| Nouvelle configuration
Delete Setup ||| Supprimer la configuration
Set Up ||| Configurer
Check Update ||| Vérifier la mise à jour
Build ||| Compiler
▶  Play ||| ▶  Jouer
Planned / Future Updates ||| Mises à jour prévues
•  More Apple Silicon runners as they become playable on a Mac. ||| •  D'autres runners Apple Silicon dès qu'ils seront jouables sur Mac.
•  Mods, once an Apple Silicon runner loads them. ||| •  Les mods, dès qu'un runner Apple Silicon pourra les charger.
Release Notes ||| Notes de version
Setup saved. Press Check Update. ||| Configuration enregistrée. Appuyez sur Vérifier la mise à jour.
Checking... ||| Vérification...
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Ce runner personnalisé n'a pas encore d'URL GitHub. Utilisez l'engrenage > Modifier les paramètres.
Up to date. ||| À jour.
A new version is available. Press Update. ||| Une nouvelle version est disponible. Appuyez sur Mettre à jour.
Not installed yet. Press Update to download it, then Build. ||| Pas encore installé. Appuyez sur Mettre à jour pour le télécharger, puis sur Compiler.
Could not check (offline or git missing). ||| Vérification impossible (hors ligne ou git absent).
Could not check: {0} ||| Vérification impossible : {0}
Runner: {0}. Check Update, Build, then Play. ||| Runner : {0}. Vérifier la mise à jour, Compiler, puis Jouer.
Set up once: pick a runner (MacBox GDK is recommended) and its settings. After that it is just Check Update, Build and Play. ||| Configurez une seule fois : choisissez un runner (MacBox GDK est recommandé) et ses paramètres. Ensuite, il suffit de Vérifier la mise à jour, Compiler et Jouer.
This runner was removed: its GitHub repository was taken down. Set up Quick Play with another runner. ||| Ce runner a été retiré : son dépôt GitHub a été supprimé. Configurez Jeu rapide avec un autre runner.
Update ||| Mettre à jour
Save and finish setup ||| Enregistrer et terminer la configuration
Save and close ||| Enregistrer et fermer
# ---- launch
Before you launch ||| Avant de lancer
Before the game starts: ||| Avant le démarrage du jeu :
• Warning: BareMetalVI on a Mac with 16 GB does not fit the open world in memory yet. The GPU runs out of memory as the world loads, and macOS can restart the whole Mac (kernel panic). Save your work in other apps first. ||| • Attention : sur un Mac de 16 Go, BareMetalVI ne fait pas encore tenir le monde ouvert en mémoire. Le GPU manque de mémoire pendant le chargement du monde, et macOS peut redémarrer tout le Mac (kernel panic). Enregistrez d'abord votre travail dans les autres apps.
• The first start compiles the game's shaders and can take several minutes. Later starts are faster. ||| • Le premier démarrage compile les shaders du jeu et peut prendre plusieurs minutes. Les suivants sont plus rapides.
• Warning: this runner is made for an Apple M3 or newer with 24 GB or more. On this Mac it starts anyway, untested: it may crash, show a black screen or run very slowly. ||| • Attention : ce runner est conçu pour un Apple M3 ou plus récent avec 24 Go ou plus. Sur ce Mac, il démarre quand même, sans avoir été testé : il peut planter, afficher un écran noir ou être très lent.
• Using each runner's recommended settings is advised. You can see them and what they do in Settings. ||| • Les réglages recommandés de chaque runner sont conseillés. Vous les voyez, avec leur effet, dans Réglages.
Start the game now? ||| Lancer le jeu maintenant ?
Launch options for this runner ||| Options de lancement de ce runner
Rename this Custom Runner ||| Renommer ce runner personnalisé
Runner Status ||| État du runner
Please select a runner ||| Veuillez choisir un runner
Runner Settings ||| Paramètres du runner
Upscaler: Game ||| Upscaler : jeu
↻  Update Source ||| ↻  Mettre à jour la source
Download or update the runner's source with git. Nothing is built or run. ||| Télécharger ou mettre à jour la source du runner avec git. Rien n'est compilé ni lancé.
Install / Update ||| Installer / Mettre à jour
▶  Launch Game ||| ▶  Lancer le jeu
■  Stop Game ||| ■  Arrêter le jeu
⏱  Benchmark ||| ⏱  Benchmark
⚙  Build ||| ⚙  Compiler
Runs the runner's own benchmark: the game passes its menus by itself, stands still, measures 120 world frames after 60 warm-up frames and closes. About 7 minutes on a 16 GB M1 Pro. Results are saved in Application Support/AmericasLauncher/bench. ||| Lance le benchmark du runner : le jeu passe ses menus tout seul, reste immobile, mesure 120 images du monde après 60 images de préchauffage puis se ferme. Environ 7 minutes sur un M1 Pro de 16 Go. Les résultats sont enregistrés dans Application Support/AmericasLauncher/bench.
Emulator version: - ||| Version de l'émulateur : -
Emulator version: not installed ||| Version de l'émulateur : non installé
Emulator version: {0} ||| Version de l'émulateur : {0}
Source: {0} · not built yet ||| Source : {0} · pas encore compilée
Source: {0} · built: {1} ||| Source : {0} · compilée : {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| Le dossier du jeu et l'exe du jeu ne sont pas choisis. Choisissez-les dans les Paramètres.
Click 'Update Source', then 'Build' first. ||| Cliquez d'abord sur « Mettre à jour la source », puis sur « Compiler ».
Click 'Install / Update' first. ||| Cliquez d'abord sur « Installer / Mettre à jour ».
Send ||| Envoyer
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Cliquez pour passer entre Xbox Series X, Xbox Series S et OFF pour ce runner.
This runner has no console selection. ||| Ce runner n'a pas de choix de console.
Click to cycle the upscaler this runner offers: the game's own, AMD FSR, or Off. MetalFX is not offered by any Mac runner yet. ||| Cliquez pour passer entre les upscalers de ce runner : celui du jeu, AMD FSR ou Off. Aucun runner Mac ne propose encore MetalFX.
This runner has no upscaler choice. ||| Ce runner n'a pas de choix d'upscaler.
Memory: auto ({0}) ||| Mémoire : auto ({0})
Memory: {0} ||| Mémoire : {0}
Aspect ratio: {0} ||| Format d'image : {0}
Resolution: {0} ||| Résolution : {0}
Fit my screen: ON ||| Adapter à mon écran : ON
Fit my screen: OFF ||| Adapter à mon écran : OFF
{0} (screen) ||| {0} (écran)
auto ({0}) ||| auto ({0})
On: at each start the launcher sizes the game to the display it is on, in that display's shape (32:9 on a super-ultrawide, 16:10 on a MacBook below the notch), so the picture fills it with no black bars and nothing stretched. Resolution then picks how tall (1080 by default). Off: the runner's own size. ||| On : à chaque lancement, le launcher adapte le jeu à l'écran où il se trouve, dans la forme de cet écran (32:9 sur un super-ultralarge, 16:10 sur un MacBook sous l'encoche), pour que l'image le remplisse sans bandes noires et sans rien étirer. Résolution choisit ensuite la hauteur (1080 par défaut). Off : la taille propre du runner.
Click to cycle the picture's shape: default (the runner's own), then each shape this runner draws, such as 16:9, 21:9 or 32:9. Pick your screen's shape: the game draws its picture and HUD in it, with no black bars and nothing stretched. It applies at the next start. ||| Cliquez pour faire défiler la forme de l'image : par défaut (celle du runner), puis chaque forme que ce runner dessine, comme 16:9, 21:9 ou 32:9. Choisissez la forme de votre écran : le jeu y dessine l'image et le HUD, sans bandes noires et sans rien étirer. S'applique au prochain lancement.
Click to cycle the output sizes of the chosen aspect ratio. A larger size is sharper and costs more GPU time. It is the same setting as Resolution in Game settings, and applies at the next start. ||| Cliquez pour faire défiler les tailles de sortie du format d'image choisi. Une taille plus grande est plus nette et coûte plus de temps GPU. C'est le même réglage que Résolution dans Paramètres du jeu ; il s'applique au prochain lancement.
Ray tracing: ON ||| Ray tracing : ON
Ray tracing: OFF ||| Ray tracing : OFF
Click to turn the game's ray tracing on or off for this runner. Off stops building the ray-tracing structures: faster and lighter on memory, without ray-traced shadows and reflections. It applies at the next start. ||| Cliquez pour activer ou désactiver le ray tracing du jeu pour ce runner. Désactivé, les structures de ray tracing ne sont plus construites : plus rapide et plus léger en mémoire, sans ombres ni reflets en ray tracing. Effectif au prochain lancement.
Click to cycle the memory profile of this runner's recommended settings: auto (by this Mac's memory) or a Mac size. Smaller profiles cap textures and the window and keep the game's memory tighter. Picking a size also sets the Xbox profile its project pairs with it. ||| Cliquez pour passer entre les profils mémoire des réglages recommandés de ce runner : auto (selon la mémoire de ce Mac) ou une taille de Mac. Les petits profils limitent les textures et la fenêtre et serrent la mémoire du jeu. Choisir une taille règle aussi le profil Xbox que son projet lui associe.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Jaune : nouvelle source disponible (Mettre à jour la source), ou téléchargée mais pas encore compilée (Compiler).
Yellow: Runner is installed, but an update is available. ||| Jaune : le runner est installé, mais une mise à jour est disponible.
Black: Runner is not built yet. ||| Noir : le runner n'est pas encore compilé.
Black: Runner is not installed yet. ||| Noir : le runner n'est pas encore installé.
{0} — Apple Silicon ||| {0} — Apple Silicon
# ---- save page
Only VIctory based runners support this page (Custom Runners built from VIctory). ||| Seuls les runners basés sur VIctory prennent en charge cette page (les runners personnalisés construits à partir de VIctory).
Save folder ||| Dossier des sauvegardes
Found automatically in the runner's Wine prefix: drive_c/users/<user>/AppData/Local/victory/data/<TITLE_ID>/saves. Each runner keeps its own saves. The folder cannot be changed here. ||| Trouvé automatiquement dans le préfixe Wine du runner : drive_c/users/<user>/AppData/Local/victory/data/<TITLE_ID>/saves. Chaque runner garde ses propres sauvegardes. Le dossier ne peut pas être changé ici.
Open save folder ||| Ouvrir le dossier des sauvegardes
Refresh ||| Actualiser
Runner: none installed yet. ||| Runner : aucun installé pour l'instant.
Runner: {0} ||| Runner : {0}
Could not open the folder: {0} ||| Impossible d'ouvrir le dossier : {0}
No save folder yet. Install a VIctory based runner and run the game once; the folder is created automatically. ||| Pas encore de dossier de sauvegardes. Installez un runner basé sur VIctory et lancez le jeu une fois ; le dossier est créé automatiquement.
No save folder yet. Play with this runner and save once (run the game once); the folder is created automatically. ||| Pas encore de dossier de sauvegardes. Jouez avec ce runner et sauvegardez une fois ; le dossier est créé automatiquement.
# ---- port status
Data:  ||| Données : 
, else  |||, sinon 
Loading... ||| Chargement...
Overall progress · closest effort to playable ||| Progression globale · le projet le plus proche d'être jouable
Top 3 avg: --% ||| Moy. top 3 : --%
Top 3 avg: {0}% · Reached: {1} ||| Moy. top 3 : {0}% · Atteint : {1}
✓ Reached ||| ✓ Atteint
Pending ||| En attente
Story progress ||| Progression de l'histoire
Rendering ||| Rendu
Performance ||| Performances
Stability ||| Stabilité
Mac runners ||| Runners Mac
What changed ||| Ce qui a changé
Click any runner to open its GitHub repository in your browser. ||| Cliquez sur un runner pour ouvrir son dépôt GitHub dans votre navigateur.
Repository blocked (DMCA): installed copies still launch, updates fail ||| Dépôt bloqué (DMCA) : une copie installée se lance, les mises à jour échouent
Runners can be taken down from GitHub at any moment (for example by DMCA requests), and many already have been. A runner listed here may stop downloading or updating without warning; keep a copy of the one that works for you. ||| Les runners peuvent être retirés de GitHub à tout moment (par exemple par des demandes DMCA), et beaucoup l'ont déjà été. Un runner de cette liste peut cesser de se télécharger ou de se mettre à jour sans prévenir ; gardez une copie de celui qui fonctionne pour vous.
Open GitHub ↗ ||| Ouvrir GitHub ↗
Failed to load: {0} ||| Échec du chargement : {0}
Updated ||| Mis à jour
Updated: {0} ||| Mis à jour : {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Configurez le dossier du jeu, le chemin de l'exécutable, le stockage et les mises à jour du launcher.
Check for Updates ||| Rechercher des mises à jour
Auto Update: OFF ||| Mise à jour auto : OFF
Auto Update: ON ||| Mise à jour auto : ON
On: a new version is installed as soon as the launcher opens. ||| Activé : une nouvelle version est installée dès l'ouverture du launcher.
Current version ||| Version actuelle
Current version: v{0} ||| Version actuelle : v{0}
Update Now ||| Mettre à jour maintenant
Open Release ||| Ouvrir la version
Checking for updates... ||| Recherche de mises à jour...
You are up to date (v{0}). ||| Vous êtes à jour (v{0}).
Update available: {0} (current: v{1}). ||| Mise à jour disponible : {0} (actuelle : v{1}).
Could not check for updates: {0} ||| Impossible de rechercher les mises à jour : {0}
Update {0} found, but the launcher is not running from its app, so it cannot replace itself. ||| Mise à jour {0} trouvée, mais le launcher ne tourne pas depuis son application, il ne peut donc pas se remplacer.
Update {0} found, but its download is not ready yet. ||| Mise à jour {0} trouvée, mais son téléchargement n'est pas encore prêt.
Updating to {0}... the launcher restarts by itself. ||| Mise à jour vers {0}... le launcher redémarre tout seul.
Updating to {0}: {1} ||| Mise à jour vers {0} : {1}
Update failed: {0} ||| Échec de la mise à jour : {0}
Game Folder ||| Dossier du jeu
Select Game Folder ||| Choisir le dossier du jeu
Game Executable ||| Exécutable du jeu
Select Game Exe ||| Choisir l'exe du jeu
Custom Runners ||| Runners personnalisés
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Trois emplacements pour vos propres runners. Saisissez l'URL du dépôt GitHub sans .git à la fin. Exemple : https://github.com/Marvisak/VIctory
1. Custom Runner 1 ||| 1. Runner personnalisé 1
2. Custom Runner 2 ||| 2. Runner personnalisé 2
3. Custom Runner 3 ||| 3. Runner personnalisé 3
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Effacé. Les boutons de ce runner personnalisé sont désactivés tant qu'aucune URL GitHub n'est définie.
Saved: {0} ||| Enregistré : {0}
Recommended Settings ||| Paramètres recommandés
Each runner's own project recommends settings for how to run the game. They are applied every time you launch. Your own Launch Options below win over them. On Apple Silicon a runner's general recommendations are used. ||| Le projet de chaque runner recommande des paramètres pour lancer le jeu. Ils sont appliqués à chaque lancement. Vos propres options de lancement ci-dessous l'emportent sur eux. Sur Apple Silicon, les recommandations générales du runner sont utilisées.
Recommended settings: ON ||| Paramètres recommandés : ON
Recommended settings: OFF ||| Paramètres recommandés : OFF
Game Settings (F10 menu) ||| Réglages du jeu (menu F10)
The options of the runner's settings menu over the game (F10, or fn+F10 on a Mac keyboard). They are saved to the same settings.ini the menu writes, so what you pick here is what the game starts with, and a change made in the menu shows here next time. "default" leaves the runner's own choice. Hover over an option for what it does. ||| Les options du menu de réglages du runner par-dessus le jeu (F10, ou fn+F10 sur un clavier Mac). Elles sont enregistrées dans le même settings.ini que le menu : ce que vous choisissez ici est ce avec quoi le jeu démarre, et un changement fait dans le menu apparaît ici la fois suivante. « default » laisse le choix du runner. Survolez une option pour voir ce qu'elle fait.
This runner has no settings menu. ||| Ce runner n'a pas de menu de réglages.
Resolution ||| Résolution
Frame-rate cap ||| Limite d'images
Upscaler mode ||| Mode de mise à l'échelle
Upscaler (MetalFX) ||| Mise à l'échelle (MetalFX)
Frame generation ||| Génération d'images
FG motion clean-up ||| Nettoyage du mouvement (FG)
Window scaling ||| Mise à l'échelle de la fenêtre
Frame-rate counter ||| Compteur d'images
What it does: ||| Ce qu'il fait :
When to turn it on: ||| Quand l'activer :
Variables passed while it is on: ||| Variables passées tant qu'il est activé :
Render targets are made over the game's own memory, as on the console, instead of memory of their own. ||| Les render targets sont créés sur la mémoire du jeu lui-même, comme sur la console, au lieu d'une mémoire à eux.
Leaves the 3 finest levels of large sampled textures out of GPU memory (up to 4). Each level left out saves about 3/4 of such a texture; close-up textures look blurrier. ||| Laisse hors de la mémoire GPU les 3 niveaux les plus fins des grandes textures échantillonnées (jusqu'à 4). Chaque niveau laissé de côté économise environ 3/4 d'une telle texture ; les textures vues de près sont plus floues.
The smallest texture side (in pixels) MACBOX_TEXTURE_DROP_TOP_MIP applies to; without it 1024. ||| Le plus petit côté de texture (en pixels) auquel MACBOX_TEXTURE_DROP_TOP_MIP s'applique ; sans elle, 1024.
Private textures get memory of their exact size instead of shared heaps, and staging heaps are 64 MB: nothing held by half-empty heaps. ||| Les textures privées reçoivent une mémoire de leur taille exacte au lieu de tas partagés, et les tas intermédiaires font 64 Mo : aucun tas à moitié vide ne retient de mémoire.
Render targets the game builds from scattered 64 KB pieces go over its memory too, laid out linearly. ||| Les render targets que le jeu assemble à partir de morceaux de 64 Ko dispersés vont aussi sur sa mémoire, disposés linéairement.
Joins neighbouring 64 KB pieces of the game's memory so more render targets fit over it (about 220 MB). If the game keeps crashing at the same place, set it to 0. ||| Réunit les morceaux voisins de 64 Ko de la mémoire du jeu pour que plus de render targets y tiennent (environ 220 Mo). Si le jeu plante toujours au même endroit, mettez 0.
The compute copies of depth buffers go over the game's memory too (about 77 MB). ||| Les copies de calcul des tampons de profondeur vont aussi sur la mémoire du jeu (environ 77 Mo).
The game's budget for streamed textures and geometry, in MB (the console's is 3977). Less saves memory, but walls and detail can load late or not at all; the world does not load below about 1600. ||| Le budget du jeu pour les textures et la géométrie en streaming, en Mo (3977 sur la console). Moins économise de la mémoire, mais murs et détails peuvent arriver tard ou pas du tout ; en dessous d'environ 1600 le monde ne se charge pas.
The size the game renders its frame at. ||| La taille à laquelle le jeu rend son image.
Keeps at most 32 MB of textures nothing uses for reuse, and lets them go after 30 frames. ||| Garde au plus 32 Mo de textures que rien n'utilise pour les réutiliser, et les libère après 30 images.
Keeps the game's shader containers on disk until they are needed, so the runner's own memory stays flat instead of growing. ||| Garde les conteneurs de shaders du jeu sur le disque jusqu'à ce qu'ils servent, pour que la mémoire du runner reste stable au lieu de grossir.
Shaders mark the textures they read, so textures left empty until first use are made. Without it the screen can turn white and cutscenes stop. ||| Les shaders marquent les textures qu'ils lisent, pour que les textures vides jusqu'à leur première utilisation soient créées. Sans cela, l'écran peut devenir blanc et les cinématiques s'arrêter.
Shaders mark the memory pages they write, so their results go back to the game. ||| Les shaders marquent les pages de mémoire où ils écrivent, pour que leurs résultats reviennent au jeu.
This runner has no recommended settings. ||| Ce runner n'a pas de paramètres recommandés.
Launch Options ||| Options de lancement
Extra settings for each runner. Used every time it starts. Saved automatically. ||| Paramètres supplémentaires pour chaque runner. Utilisés à chaque démarrage. Enregistrés automatiquement.
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| ARGUMENTS SUPPLÉMENTAIRES
Added after the runner's own arguments, e.g. --console series-s ||| Ajoutés après les arguments du runner, p. ex. --console series-s
ENVIRONMENT VARIABLES ||| VARIABLES D'ENVIRONNEMENT
Name ||| Nom
Value ||| Valeur
Remove ||| Retirer
None yet. Add one, or paste a list of NAME=value lines. ||| Aucune pour l'instant. Ajoutez-en une, ou collez une liste de lignes NOM=valeur.
+ Add ||| + Ajouter
Add a variable ||| Ajouter une variable
Paste list ||| Coller la liste
Add NAME=value lines from the clipboard ||| Ajouter des lignes NOM=valeur depuis le presse-papiers
Copy list ||| Copier la liste
Copy these variables as NAME=value lines ||| Copier ces variables en lignes NOM=valeur
Remove all ||| Tout retirer
Remove every variable for this runner ||| Retirer toutes les variables de ce runner
Storage & Cache ||| Stockage et cache
Cool Start (Reset) ||| Cool Start (réinitialiser)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Supprimer tous les runners, le cache et les fichiers locaux d'Americas Launcher pour repartir de zéro
Clear All Caches ||| Vider tous les caches
Delete every runner's shader and pipeline cache. Runners, the lifted title and saves are kept ||| Supprimer le cache de shaders et de pipelines de tous les runners. Les runners, le titre traduit et les sauvegardes sont conservés
There are no caches to clear. ||| Il n'y a aucun cache à vider.
{0} folders, see Clear All Caches ||| {0} dossiers, voir Vider tous les caches
Cache ||| Cache
Clear cache ||| Vider le cache
Delete {0} of caches?\n\n{1}\n\nClose the game first. Runners, the lifted title and saves are kept. The next start compiles the shaders again, so it will be slow for a while. ||| Supprimer {0} de caches ?\n\n{1}\n\nFermez d'abord le jeu. Les runners, le titre traduit et les sauvegardes sont conservés. Au prochain lancement, les shaders seront recompilés : le jeu sera lent pendant un moment.
Cleared {0} of caches. Could not delete:\n{1} ||| {0} de caches supprimés. Impossible de supprimer :\n{1}
Cleared {0} of caches. ||| {0} de caches supprimés.
Refresh Sizes ||| Actualiser les tailles
Custom Directories ||| Dossiers personnalisés
Runners Folder ||| Dossier des runners
Browse... ||| Parcourir...
Reset ||| Réinitialiser
Pipeline Cache ||| Cache de pipelines
The folder with amd_fidelityfx_upscaler_dx12.dll (AMD FidelityFX SDK, Kits/FidelityFX/signedbin) ||| Le dossier contenant amd_fidelityfx_upscaler_dx12.dll (AMD FidelityFX SDK, Kits/FidelityFX/signedbin)
Apple's Game Porting Toolkit .dmg, needed for the first setup of a Mac runner ||| Le .dmg Game Porting Toolkit d'Apple, nécessaire à la première installation d'un runner Mac
Pipeline / Shader Cache ||| Cache de pipelines / shaders
Delete Cache ||| Supprimer le cache
Installed Runners ||| Runners installés
Delete ||| Supprimer
Review Before Build: OFF ||| Vérifier avant de compiler : OFF
Review Before Build: ON ||| Vérifier avant de compiler : ON
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Sépare Installer / Mettre à jour en Mettre à jour la source (télécharge le runner avec git, ne compile et ne lance rien) et Compiler (compile la source téléchargée sans la mettre à jour), pour vérifier le nouveau code d'un runner avant de le compiler.
# ---- dialogs
No ||| Non
OK ||| OK
Yes ||| Oui
# ---- v2.1: sidebar, Folders page, Settings right column
Update Available ||| Mise à jour disponible
Folders ||| Dossiers
New ||| Nouveau
Buy me a coffee ||| Offrez-moi un café
Quit ||| Quitter
The folder each runner is downloaded and built in. Add local folder uses a copy you already have (git checkout); Move folder moves the runner somewhere else, such as another disk. Paths cannot have spaces: Wine's build breaks on them. ||| Le dossier où chaque runner est téléchargé et compilé. Ajouter un dossier local utilise une copie que vous avez déjà (git checkout) ; Déplacer le dossier déplace le runner ailleurs, par exemple sur un autre disque. Les chemins ne peuvent pas contenir d'espaces : la compilation de Wine échoue avec eux.
Folder: {0} ||| Dossier : {0}
Folder not found ||| Dossier introuvable
Local folder (linked from the runners folder) ||| Dossier local (lié depuis le dossier des runners)
Not installed ||| Non installé
Downloaded, not built ||| Téléchargé, non compilé
Build: {0} ||| Build : {0}
Add local folder ||| Ajouter un dossier local
Move folder ||| Déplacer le dossier
Open folder ||| Ouvrir le dossier
A folder is being moved. ||| Un dossier est en cours de déplacement.
Wait until the install or update ends. ||| Attendez la fin de l'installation ou de la mise à jour.
Stop the game first. ||| Arrêtez d'abord le jeu.
Choose the folder with {0} ||| Choisissez le dossier de {0}
Choose where to move {0} ||| Choisissez où déplacer {0}
The path has a space. Wine's build breaks on paths with spaces: pick or rename a folder without them. ||| Le chemin contient un espace. La compilation de Wine échoue avec des espaces : choisissez ou renommez un dossier sans espace.
This folder is not a git checkout, so Update cannot check it. Use it anyway? ||| Ce dossier n'est pas un git checkout, la mise à jour ne pourra donc pas le vérifier. L'utiliser quand même ?
The runner's current folder is kept, renamed to {0}. Continue? ||| Le dossier actuel du runner est conservé, renommé en {0}. Continuer ?
Could not use the folder: {0} ||| Impossible d'utiliser le dossier : {0}
{0} already exists. Remove it or pick another folder. ||| {0} existe déjà. Supprimez-le ou choisissez un autre dossier.
Could not move the folder: {0} ||| Impossible de déplacer le dossier : {0}
Launcher Language ||| Langue du lanceur
Show Pre-launch Tips: ON ||| Conseils avant lancement : ACTIVÉ
Show Pre-launch Tips: OFF ||| Conseils avant lancement : DÉSACTIVÉ
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| Affiche les conseils avant le lancement du jeu. Désactivez-le pour passer cette fenêtre ; vous pouvez le réactiver ici à tout moment.
Render targets get memory of their own instead of going over the game's memory (about 1 GB more memory). ||| Les render targets ont leur propre mémoire au lieu de celle du jeu (environ 1 Go de mémoire en plus).
Render targets are not laid over scattered pieces of the game's memory: in tests that overwrote the game's own data. ||| Les render targets ne sont pas posés sur des morceaux épars de la mémoire du jeu : lors des tests, cela écrasait les données du jeu.
Pieces of the game's memory are not joined for render targets: in tests the game then read garbage and crashed. ||| Les morceaux de mémoire du jeu ne sont pas joints pour les render targets : lors des tests, le jeu lisait alors des données invalides et plantait.
The compute copies of depth buffers get memory of their own. ||| Les copies de calcul des tampons de profondeur ont leur propre mémoire.
GPU memory the game has not touched for a while stays in place, as in the tested run. ||| La mémoire GPU que le jeu n'a pas touchée depuis un moment reste en place, comme lors du test réussi.
Picture ||| Image
Ray tracing and shadows ||| Ray tracing et ombres
Lighting and effects ||| Éclairage et effets
Textures and detail ||| Textures et détails
Water and volumetrics ||| Eau et effets volumétriques
Controls ||| Commandes
Output ||| Sortie
Upscaling ||| Mise à l'échelle
Frames ||| Images
Keyboard, mouse and trackpad ||| Clavier, souris et trackpad
Untested: the title reads these, their effect on a Mac is not known yet ||| Non testés : le jeu les lit, leur effet sur Mac n'est pas encore connu
Takes effect at once ||| Effet immédiat
Takes effect at the next start ||| Effet au prochain lancement
Size and frame rate: launch variables, saved in this runner's launch options (over its recommended settings) ||| Taille et fréquence d'images : variables de lancement, enregistrées dans les options de lancement de ce runner (prioritaires sur ses réglages recommandés)
Graphics preset ||| Préréglage graphique
Skip probe resolve ||| Sauter le resolve des sondes
How often the layer hands the title a frame. A graphics preset of cap or lower also holds the title itself to 30. ||| La fréquence à laquelle la couche donne une image au jeu. Un préréglage graphique cap ou inférieur limite aussi le jeu lui-même à 30.
The size the title draws before MetalFX scales it up: quality is the title's own (two thirds a side), balanced 58 %. ||| La taille que le jeu dessine avant la mise à l'échelle MetalFX : quality est sa propre taille (deux tiers de chaque côté), balanced 58 %.
The 3D picture's size as a part of the output size, which MetalFX scales up: quality 0.67, balanced 0.58, performance 0.5, ultra performance 0.33 a side. ||| La taille de l'image 3D en part de la taille de sortie, que MetalFX agrandit : quality 0,67, balanced 0,58, performance 0,5, ultra performance 0,33 de chaque côté.
cap: 30 FPS and no motion blur. shadows: cap plus smaller shadows. low: shadows plus lower lighting, reflections, water and detail. ultralow: low plus shorter grass and detail distance. inspect: only logs the title's defaults. ||| cap : 30 FPS et pas de flou de mouvement. shadows : cap plus des ombres réduites. low : shadows plus éclairage, reflets, eau et détails réduits. ultralow : low plus une distance d'herbe et de détails plus courte. inspect : écrit seulement les réglages par défaut du jeu dans le journal.
1 skips one ambient lighting pass (the screen probes' temporal resolve) for speed. ||| 1 saute une passe d'éclairage ambiant (le resolve temporel des sondes d'écran) pour gagner en vitesse.
File: {0} ||| Fichier : {0}
Not saved: {0} ||| Non enregistré : {0}
Start the game once with this runner: it writes the file with every option. It will be at: {0} ||| Lancez le jeu une fois avec ce runner : il écrit le fichier avec toutes les options. Il sera ici : {0}
Render scale (title's) ||| Échelle de rendu (du jeu)
Temporal anti-aliasing ||| Anticrénelage temporel
Motion blur ||| Flou de mouvement
Motion blur limit ||| Limite du flou de mouvement
Motion blur scale ||| Intensité du flou de mouvement
Gamma ||| Gamma
Sync interval ||| Intervalle de synchronisation
Desired frame rate ||| Fréquence d'images souhaitée
Sun shadow quality ||| Qualité des ombres du soleil
Global illumination quality ||| Qualité de l'illumination globale
Graphics quality preset ||| Préréglage de qualité graphique
Lighting quality ||| Qualité de l'éclairage
Local shadow quality ||| Qualité des ombres locales
Mirror quality ||| Qualité des miroirs
Particle quality ||| Qualité des particules
Reflection quality ||| Qualité des reflets
Subsurface scattering ||| Diffusion sous la surface
Tessellation ||| Tessellation
Texture quality ||| Qualité des textures
Volumetrics quality ||| Qualité des effets volumétriques
Water quality ||| Qualité de l'eau
Light through thin surfaces ||| Lumière à travers les surfaces fines
Ray-tracing structure quality ||| Qualité de la structure de ray tracing
Damage models ||| Modèles de dégâts
Decal quality ||| Qualité des décalcomanies
Decoration texture shift ||| Décalage des textures de décor
Deep surface quality ||| Qualité des surfaces profondes
Sun screen-space shadows ||| Ombres du soleil en espace écran
Fur display quality ||| Qualité de la fourrure
Grass detail distance ||| Distance de détail de l'herbe
Hair memory budget ||| Mémoire des cheveux
Hair simulation quality ||| Qualité de simulation des cheveux
Object detail distance ||| Distance de détail des objets
Texture distance, all ||| Distance des textures, toutes
Texture distance, high mat ||| Distance des textures, matériaux hauts
Texture distance, medium mat ||| Distance des textures, matériaux moyens
Texture distance, low mat ||| Distance des textures, matériaux bas
Texture distance, buildings ||| Distance des textures, bâtiments
Texture distance, objects ||| Distance des textures, objets
Texture distance, HD models ||| Distance des textures, modèles HD
Texture distance, lone HD ||| Distance des textures, HD isolés
Texture distance, distant ||| Distance des textures, lointaines
Texture distance, far 1 ||| Distance des textures, loin 1
Texture distance, far 2 ||| Distance des textures, loin 2
Texture distance, far 3 ||| Distance des textures, loin 3
Texture distance, far 4 ||| Distance des textures, loin 4
Small object cull size ||| Taille d'élimination des petits objets
Texture upgrades a frame ||| Améliorations de textures par image
Texture streaming quality ||| Qualité du streaming des textures
Lens flare resolution shift ||| Décalage de résolution des reflets d'objectif
People texture limit ||| Limite des textures des personnages
People props texture limit ||| Limite des textures des accessoires
Parallax occlusion quality ||| Qualité de l'occlusion parallaxe
Ray-traced sun shadows ||| Ombres du soleil en ray tracing
Ray-traced local shadows ||| Ombres locales en ray tracing
Ray-traced distant lights ||| Lumières lointaines en ray tracing
Ray-traced moving shadows ||| Ombres mobiles en ray tracing
See-through shadow quality ||| Qualité des ombres transparentes
Tinted see-through shadows ||| Ombres transparentes teintées
Grass shadows ||| Ombres de l'herbe
Long shadows ||| Ombres longues
Particle shadows ||| Ombres des particules
Soft shadows ||| Ombres douces
Sharpening strength (adv.) ||| Intensité de netteté (avancé)
Screen-space samples ||| Échantillons en espace écran
Transfer queues ||| Files de transfert
Tree quality ||| Qualité des arbres
Tree tessellation ||| Tessellation des arbres
Imposter quality ||| Qualité des imposteurs
Vehicle detail bias ||| Biais de détail des véhicules
Vehicle texture limit ||| Limite des textures des véhicules
High-detail vehicles ||| Véhicules très détaillés
Volumetric lighting quality ||| Qualité de l'éclairage volumétrique
Volumetric full resolution ||| Effets volumétriques en pleine résolution
Water lighting quality ||| Qualité de l'éclairage de l'eau
Water reflection width ||| Largeur du reflet de l'eau
Water reflection height ||| Hauteur du reflet de l'eau
Water screen-space reflection ||| Reflets de l'eau en espace écran
Water simulation quality ||| Qualité de simulation de l'eau
Water wave simulation ||| Simulation des vagues
Water tessellation ||| Tessellation de l'eau
Weapon texture limit ||| Limite des textures des armes
Height-map shadow quality ||| Qualité des ombres de la carte des hauteurs
Map multisampling ||| Multiéchantillonnage de la carte
Variable-rate shading ||| Ombrage à taux variable
Time-of-day quality ||| Qualité du cycle jour-nuit
Texture level bias ||| Biais des niveaux de texture
1. Get the runner ||| 1. Obtenir le runner
2. Play ||| 2. Jouer
3. Game settings ||| 3. Réglages du jeu
Show in Finder ||| Afficher dans le Finder
Launch options ||| Options de lancement
F10 (fn+F10 on a Mac keyboard) shows the settings menu over the game: resolution, upscaler, frame generation and more, kept for the next launch. ||| F10 (fn+F10 sur un clavier Mac) affiche le menu des réglages par-dessus le jeu : résolution, mise à l'échelle, génération d'images et plus, conservés pour le prochain lancement.
First launch only: the runner translates the game's shaders, which can take several minutes, and the first minutes in the world are slower. ||| Premier lancement seulement : le runner traduit les shaders du jeu, ce qui peut prendre plusieurs minutes, et les premières minutes dans le monde sont plus lentes.
# ---- v3.0.0 interface
General ||| Général
Play ||| Jouer
Library ||| Bibliothèque
More ||| Plus
Collapse menu ||| Réduire le menu
Expand menu ||| Développer le menu
Hide runner pages ||| Masquer les pages des runners
Show runner pages ||| Afficher les pages des runners
Current ||| Actuelle
What changed in each version of the launcher for macOS, newest first. ||| Ce qui a changé dans chaque version du launcher pour macOS, de la plus récente à la plus ancienne.
The save folder of each runner, found in its Wine prefix. Each runner keeps its own saves. ||| Le dossier de sauvegarde de chaque runner, trouvé dans son préfixe Wine. Chaque runner garde ses propres sauvegardes.
Found automatically in the runner's Wine prefix: drive_c/users/<user>/AppData/Local/<runner>/data/<TITLE_ID>/saves (victory, macbox or winmac, by runner). Each runner keeps its own saves. The folder cannot be changed here. ||| Trouvé automatiquement dans le préfixe Wine du runner : drive_c/users/<user>/AppData/Local/<runner>/data/<TITLE_ID>/saves (victory, macbox ou winmac, selon le runner). Chaque runner garde ses propres sauvegardes. Le dossier ne peut pas être changé ici.
Game settings ||| Paramètres du jeu
Recommended Runners for now ||| Runners recommandés pour l'instant
16 or 18 GB ||| 16 ou 18 Go
24 GB or more ||| 24 Go ou plus
Palmera (experimental) ||| Palmera (expérimental)
More Apple Silicon runners as they become playable on a Mac. ||| Plus de runners Apple Silicon dès qu'ils deviennent jouables sur Mac.
Mods, once an Apple Silicon runner loads them. ||| Les mods, dès qu'un runner Apple Silicon les charge.
A notarized app, so macOS opens it without asking. ||| Une app notarisée, que macOS ouvre sans rien demander.
Leaderboard ||| Classement
Milestone ||| Étape
Best FPS ||| Meilleur FPS
Score ||| Score
Launcher ||| Launcher
Game ||| Jeu
Launcher updates ||| Mises à jour du launcher
Logs and release notes stay in English. ||| Les journaux et les notes de version restent en anglais.
Review Before Build ||| Vérifier avant de compiler
Pre-launch Tips ||| Conseils avant lancement
Questions & Requests? ||| Questions et demandes ?
Quit Americas Launcher? ||| Quitter Americas Launcher ?
Choose the Game Folder in Settings and the game's own picture shows here. ||| Choisissez le dossier du jeu dans les Paramètres et l'image du jeu s'affichera ici.
xbs_splash.png was not found in the Game Folder. ||| xbs_splash.png est introuvable dans le dossier du jeu.
Open GitHub ||| Ouvrir GitHub
# ---- uninstall
Uninstall ||| Désinstaller
Removes this runner's source and build from the launcher's folder. Your saves, data and settings stay. A copy you added yourself is never touched. ||| Supprime la source et la compilation de ce runner du dossier du lanceur. Vos sauvegardes, données et réglages restent. Une copie que vous avez ajoutée vous-même n'est jamais touchée.
Remove {0} from the launcher's folder?\nYour saves, data and settings stay. ||| Supprimer {0} du dossier du lanceur ?\nVos sauvegardes, données et réglages restent.
{0} was uninstalled. Your saves and settings were kept. ||| {0} a été désinstallé. Vos sauvegardes et réglages ont été conservés.
The console the game sees. Series S runs fastest; Series X is more demanding (more CPU and memory). Takes effect at the next start. ||| La console que voit le jeu. La Series S est la plus rapide ; la Series X est plus exigeante (plus de processeur et de mémoire). Pris en compte au prochain démarrage.
# ---- welcome
Choose the game folder ||| Choisir le dossier du jeu
Recommended ||| Recommandé
Set up this runner ||| Configurer ce runner
Skip ||| Passer
Three quick steps. Every one can be skipped, and everything can be changed later in Settings. ||| Trois étapes rapides. Chacune peut être passée, et tout se change plus tard dans les Réglages.
Your language ||| Votre langue
Where the game is ||| Où est le jeu
The runner for Quick Play (MacBox GDK is recommended) ||| Le runner pour Quick Play (MacBox GDK est recommandé)
No game folder chosen yet. ||| Aucun dossier de jeu choisi.
Game folder: {0} ||| Dossier du jeu : {0}
# ---- game settings pop-up and larp tabs
Game Settings ||| Paramètres du jeu
Close ||| Fermer
Display ||| Affichage
HUD and stats ||| ATH et statistiques
Memory ||| Mémoire
Quality ||| Qualité
Shadows ||| Ombres
Textures ||| Textures
Upscaler ||| Upscaler
Detail ||| Détail
Latency ||| Latence
HDR10 ||| HDR10
Menu ||| Menu
Other ||| Autre
Mouse ||| Souris
Camera ||| Caméra
Vehicle ||| Véhicule
Controller ||| Manette
On-screen indicators ||| Indicateurs à l'écran
Performance panels ||| Panneaux de performance
Small panel ||| Petit panneau
Memory budgets ||| Budgets mémoire
Pipeline cache ||| Cache des pipelines
# ---- 3.4.0: game screen, play time, Save backups and library, Settings categories
Now playing ||| En jeu
Back to launcher ||| Retour au lanceur
Stop game ||| Arrêter le jeu
Stopping… ||| Arrêt…
This session ||| Cette session
Total play time ||| Temps de jeu total
Started ||| Lancé à
Last save backup ||| Dernière sauvegarde de secours
Shortcuts ||| Raccourcis
Back up saves ||| Sauvegarder les parties
Saves folder ||| Dossier des sauvegardes
Runner folder ||| Dossier du runner
Game folder ||| Dossier du jeu
Copy or save log ||| Copier ou enregistrer le journal
Session details ||| Détails de la session
Live log ||| Journal en direct
Type here to answer a question from the runner, then press Return. ||| Tapez ici la réponse à une question du runner, puis appuyez sur Retour.
Open game screen ||| Ouvrir l'écran de jeu
Play is locked until this game is closed. ||| Play est verrouillé jusqu'à la fermeture de ce jeu.
Tip: WinMac has its own menu inside the game (F10). Settings changed here apply the next time the game starts. ||| Astuce : WinMac a son propre menu en jeu (F10). Les réglages modifiés ici s'appliquent au prochain lancement du jeu.
Version ||| Version
Console ||| Console
None yet ||| Pas encore
The game is not waiting for any input. ||| Le jeu n'attend aucune saisie.
That folder does not exist yet. ||| Ce dossier n'existe pas encore.
Stop the running game before starting another one. ||| Arrêtez le jeu en cours avant d'en lancer un autre.
Log copied and saved to {0} ||| Journal copié et enregistré dans {0}
Could not save the log: {0} ||| Impossible d'enregistrer le journal : {0}
Play time ||| Temps de jeu
Nothing played yet. The time each runner runs shows here. ||| Rien joué pour l'instant. Le temps de chaque runner s'affichera ici.
In all: {0} ||| Au total : {0}
Running now ||| En cours
Last played {0} ||| Dernière partie {0}
{n0} h {n1} min ||| {n0} h {n1} min
{n0} h ||| {n0} h
{n0} min ||| {n0} min
less than a minute ||| moins d'une minute
Back up your progress, install saves and open the save folders. ||| Sauvegardez votre progression, installez des parties et ouvrez les dossiers de sauvegarde.
Backups ||| Copies
Search saves ||| Rechercher des parties
Selected save ||| Partie choisie
Pick a save from the list ||| Choisissez une partie dans la liste
Install ||| Installer
Export ||| Exporter
Import ||| Importer
Keep a runner's saves on this Mac as a save in this list ||| Garder les parties d'un runner sur ce Mac comme une partie de cette liste
Add a saves folder from anywhere (a backup, another Mac or PC) to this list ||| Ajouter à cette liste un dossier saves venant d'ailleurs (une copie, un autre Mac ou PC)
Only saves made on this Mac can be deleted ||| Seules les parties créées sur ce Mac peuvent être supprimées
Saves from the saves folder of the launcher's GitHub repository, and the ones made on this Mac. Install puts the chosen save into a runner's saves folder; every VIctory based runner supports it. ||| Les parties du dossier saves du dépôt GitHub du lanceur, et celles créées sur ce Mac. Installer place la partie choisie dans le dossier de sauvegarde d'un runner ; tous les runners basés sur VIctory le prennent en charge.
On this Mac ||| Sur ce Mac
Automatic backup: ON ||| Copie automatique : ACTIVÉE
Automatic backup: OFF ||| Copie automatique : DÉSACTIVÉE
Keeps your best save in {n0} backup slots. ||| Garde votre meilleure partie dans {n0} emplacements de copie.
Open backups folder ||| Ouvrir le dossier des copies
Back up best save now ||| Copier la meilleure partie maintenant
Best save now ||| Meilleure partie actuelle
No saves found yet. Start a runner and save the game once, or add a folder below. ||| Aucune partie trouvée. Lancez un runner et sauvegardez une fois, ou ajoutez un dossier ci-dessous.
Most progress, then newest ||| Plus de progression, puis la plus récente
Newest, then most progress ||| La plus récente, puis plus de progression
Only on start and after a game ||| Seulement au lancement et après une partie
Every {n0} minutes ||| Toutes les {n0} minutes
Best save ||| Meilleure partie
Check ||| Vérification
Last check: {0} ||| Dernière vérification : {0}
Saves found ||| Parties trouvées
Add folder ||| Ajouter un dossier
Add a saves folder the launcher does not know, e.g. a copy on another disk ||| Ajouter un dossier de sauvegarde que le lanceur ne connaît pas, par ex. une copie sur un autre disque
No runner is installed yet. ||| Aucun runner n'est encore installé.
No saves folder yet: {0}. ||| Pas encore de dossier de sauvegarde : {0}.
A runner makes its saves folder (data/TITLE_ID/saves in its Wine prefix) the first time the game saves. ||| Un runner crée son dossier de sauvegarde (data/TITLE_ID/saves dans son préfixe Wine) la première fois que le jeu sauvegarde.
Best ||| Meilleure
Added folder ||| Dossier ajouté
Could not read: {0} ||| Lecture impossible : {0}
No saves folder found in {0} ||| Aucun dossier de sauvegarde trouvé dans {0}
No save slots in this folder yet. ||| Pas encore d'emplacement de sauvegarde dans ce dossier.
Last: {0} · {n0} save slot ||| Dernière : {0} · {n0} emplacement
Last: {0} · {n0} save slots ||| Dernière : {0} · {n0} emplacements
Back up ||| Copier
Take this folder off the list. Nothing is deleted. ||| Retirer ce dossier de la liste. Rien n'est supprimé.
{n0} of {n1} ||| {n0} sur {n1}
Backup history ||| Historique des copies
No backups yet ||| Pas encore de copie
The first one appears here after a runner has saved the game. ||| La première apparaîtra ici dès qu'un runner aura sauvegardé le jeu.
Untitled save ||| Partie sans nom
Manual ||| Manuelle
Auto ||| Auto
Locked ||| Verrouillée
Saved in game {0} · backed up {1} · {2} ||| Sauvegardée en jeu {0} · copiée {1} · {2}
Saved in game {0} · backed up {1} · {2} · {3} ||| Sauvegardée en jeu {0} · copiée {1} · {2} · {3}
backed up {0} · {1} ||| copiée {0} · {1}
Restore ||| Restaurer
Unlock ||| Déverrouiller
Lock ||| Verrouiller
Put this save back into a runner's saves folder ||| Remettre cette partie dans le dossier de sauvegarde d'un runner
Let the rotation delete this backup when the slots are full ||| Laisser la rotation supprimer cette copie quand les emplacements sont pleins
Keep this backup: the rotation never deletes a locked backup ||| Garder cette copie : la rotation ne supprime jamais une copie verrouillée
Choose a saves folder, a runner's data folder, or the runner folder ||| Choisissez un dossier saves, le dossier de données d'un runner ou le dossier du runner
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID/saves, or the runner folder. ||| Aucune partie trouvée dans ce dossier. Choisissez un dossier saves, le dossier data qui contient TITLE_ID/saves, ou le dossier du runner.
Delete the backup "{0}" from {1}? This cannot be undone. ||| Supprimer la copie « {0} » du {1} ? C'est irréversible.
This backup is locked. ||| Cette copie est verrouillée.
Close the running game and wait for an install to finish before changing saves. ||| Fermez le jeu en cours et attendez la fin d'une installation avant de modifier les parties.
No runner has a saves folder yet. Start a runner and save once, so its saves folder (data/TITLE_ID/saves) is made. ||| Aucun runner n'a encore de dossier de sauvegarde. Lancez un runner et sauvegardez une fois pour créer son dossier (data/TITLE_ID/saves).
Restore "{0}" into: ||| Restaurer « {0} » dans :
Restore this save into {0}? ||| Restaurer cette partie dans {0} ?
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| La partie actuelle y est d'abord copiée, puis remplacée. Le dossier remplacé est aussi gardé sous saves.replaced jusqu'à la prochaine restauration ou installation.
Cancel ||| Annuler
Install "{0}" into: ||| Installer « {0} » dans :
Install this save into {0}? ||| Installer cette partie dans {0} ?
No installed runner has a saves folder yet. ||| Aucun runner installé n'a encore de dossier de sauvegarde.
Export the saves of: ||| Exporter les parties de :
Choose the saves folder ||| Choisissez le dossier saves
The folder must be named "saves". Choose the saves folder itself. ||| Le dossier doit s'appeler « saves ». Choisissez le dossier saves lui-même.
A name for this save: ||| Un nom pour cette partie :
Delete the save "{0}" from this Mac? This cannot be undone. ||| Supprimer la partie « {0} » de ce Mac ? C'est irréversible.
Loading the saves list... ||| Chargement de la liste des parties...
Could not load the saves list: {0} The last loaded list is still shown. ||| Impossible de charger la liste des parties : {0} La dernière liste chargée reste affichée.
Downloading {0}... ||| Téléchargement de {0}...
Backing up {0}... ||| Copie de {0}...
Installed "{0}" into {1}. {2} ||| « {0} » installée dans {1}. {2}
Install failed: {0} ||| Échec de l'installation : {0}
Saved "{0}" on this Mac. ||| « {0} » enregistrée sur ce Mac.
Could not save it: {0} ||| Impossible de l'enregistrer : {0}
Deleted "{0}". ||| « {0} » supprimée.
Could not delete it: {0} ||| Impossible de la supprimer : {0}
Copied ||| Copié
Copy path ||| Copier le chemin
The version you have, and when the launcher looks for a new one. ||| Votre version, et quand le lanceur en cherche une nouvelle.
This launcher is two or more releases behind. Update it: runners and fixes change quickly, and old versions stop working with them. ||| Ce lanceur a deux versions de retard ou plus. Mettez-le à jour : les runners et les correctifs changent vite, et les anciennes versions cessent de fonctionner avec eux.
# ---- WinMac launch tiles (v0.1.7) and the runner add-on
The title's output size (its display modes on the Series S profile); the 3D picture is drawn smaller and scaled up to it. A new size translates shaders again on its first starts. ||| La taille de sortie du jeu (ses modes d'affichage du profil Series S) ; l'image 3D est dessinée plus petite puis agrandie à cette taille. Une nouvelle taille retraduit les shaders lors des premiers lancements.
The title's output size (its display modes on the Series S profile); the 3D picture is drawn smaller and scaled up to it. A new size translates shaders again on its first starts. Also sets the smaller UI memory pool that goes with it. Needs a graphics preset. ||| La taille de sortie du jeu (ses modes d'affichage du profil Series S) ; l'image 3D est dessinée plus petite puis agrandie à cette taille. Une nouvelle taille retraduit les shaders lors des premiers lancements. Règle aussi le plus petit pool mémoire de l'interface qui va avec. Nécessite un préréglage graphique.
World ||| Monde
Start-up ||| Démarrage
FSR 4 upscaler: launch variables ||| Upscaler FSR 4 : variables de lancement
Window and display: launch variables ||| Fenêtre et affichage : variables de lancement
Crowds, traffic and draw distance: launch variables ||| Foule, trafic et distance d'affichage : variables de lancement
Shader preparation and intro: launch variables ||| Préparation des shaders et intro : variables de lancement
Keyboard and controller: launch variables ||| Clavier et manette : variables de lancement
Render quality ||| Qualité du rendu
Aspect ratio ||| Format d'image
Retina drawing ||| Rendu Retina
M1 and M2 profile ||| Profil M1 et M2
FSR 4 ||| FSR 4
FSR 4 model ||| Modèle FSR 4
Crowd density ||| Densité de la foule
Traffic density ||| Densité du trafic
Draw distance ||| Distance d'affichage
Shader preparation ||| Préparation des shaders
Preparation workers ||| Tâches de préparation
Intro movies ||| Vidéos d'intro
Control layout ||| Disposition des commandes
on ||| activé
off ||| désactivé
fit 16:9 ||| ajuster en 16:9
stretch to fill ||| étirer sur toute la fenêtre
automatic ||| automatique
rescan before launch ||| revérifier avant le lancement
prepare only ||| préparer seulement
skip ||| passer
Install FSR 4 ||| Installer FSR 4
Reinstall FSR 4 ||| Réinstaller FSR 4
■  Cancel ||| ■  Annuler
The size the title draws before the upscaler scales it up. balanced (58 %) is WinMac's default: 1120x624 for 1080p. quality is the title's own size (1280x720 for 1080p), sharper and slower; the percentages lie between. ||| La taille à laquelle le jeu dessine avant que l'upscaler l'agrandisse. balanced (58 %) est le réglage par défaut de WinMac : 1120x624 pour du 1080p. quality est la taille propre du jeu (1280x720 pour du 1080p), plus net et plus lent ; les pourcentages sont entre les deux.
fit 16:9 (WinMac's default) keeps the picture 16:9 with black bars where the window or screen is wider or taller. stretch to fill uses the whole window and can distort the picture. With an ultrawide Resolution, default is stretch to fill: the game then draws its picture in that shape. ||| « ajuster en 16:9 » (par défaut dans WinMac) garde l'image en 16:9 avec des bandes noires quand la fenêtre ou l'écran est plus large ou plus haut. « étirer sur toute la fenêtre » remplit toute la fenêtre et peut déformer l'image. Avec une résolution ultralarge, le réglage par défaut est « étirer sur toute la fenêtre » : le jeu dessine alors l'image dans cette forme.
on (the default) draws at the display's own pixels. Turn it off if the game window stays black. ||| « activé » (par défaut) dessine aux pixels natifs de l'écran. Désactivez-le si la fenêtre du jeu reste noire.
Experimental, for M1 and M2 Macs: 720p output and no Retina drawing (on M2 also a fence that keeps indirect compute in order). A Resolution or Retina drawing set here wins over it. Other Macs ignore it. ||| Expérimental, pour les Mac M1 et M2 : sortie 720p et pas de rendu Retina (sur M2, aussi une barrière qui garde le calcul indirect dans l'ordre). Une résolution ou un rendu Retina réglé ici l'emporte. Les autres Mac l'ignorent.
AMD's FSR 4 upscales in MetalFX temporal's place: thin things such as overhead wires stay whole while the camera moves. Install it first (the Install FSR 4 button on this runner's page). Fast on M5; on M1 to M4 it is experimental and slower. Needs 1920x1080 output. Without it installed, MetalFX upscales. ||| FSR 4 d'AMD agrandit l'image à la place de MetalFX temporal : les éléments fins comme les câbles aériens restent entiers quand la caméra bouge. Installez-le d'abord (le bouton Installer FSR 4 sur la page de ce runner). Rapide sur M5 ; sur M1 à M4 il est expérimental et plus lent. Nécessite une sortie 1920x1080. S'il n'est pas installé, MetalFX agrandit l'image.
lite (the default) is FSR 4.1.2 INT8 Lite, the fastest. lite-pixfix adds the port's pixelization fix. full is the 4.1.1 model, full-exact the same with exact math, full-lossy the 4.1.1 model on fewer frames. The full models cost more GPU time. ||| lite (par défaut) est FSR 4.1.2 INT8 Lite, le plus rapide. lite-pixfix ajoute la correction de pixellisation du portage. full est le modèle 4.1.1, full-exact le même avec des calculs exacts, full-lossy le modèle 4.1.1 sur moins d'images. Les modèles complets coûtent plus de temps GPU.
How many people are about, as a part of the title's own crowd. WinMac's default is 50 %; 100 % is the title's own. Lower is lighter on the CPU. ||| Le nombre de passants, en part de la foule propre au jeu. Par défaut 50 % dans WinMac ; 100 % est celle du jeu. Plus bas allège le processeur.
The same for vehicles, on the road and parked. WinMac's default is 50 %; 100 % is the title's own. ||| La même chose pour les véhicules, sur la route et garés. Par défaut 50 % dans WinMac ; 100 % est celle du jeu.
How far the world's detail is drawn, as a part of the title's own. WinMac's default is 70 %; 100 % leaves it alone. Lower is lighter, and far things appear later. ||| Jusqu'où les détails du monde sont dessinés, en part de la distance propre au jeu. Par défaut 70 % dans WinMac ; 100 % la laisse telle quelle. Plus bas est plus léger, et les objets lointains apparaissent plus tard.
automatic (the default) translates the shader pack before the game starts when it changed, and skips it after a finished pass. rescan before launch checks the pack again. prepare only prepares the shaders and exits without starting the game. off skips preparation and uses what is already in the cache. ||| « automatique » (par défaut) traduit le pack de shaders avant le démarrage quand il a changé, et le passe après une passe terminée. « revérifier avant le lancement » revérifie le pack. « préparer seulement » prépare les shaders et quitte sans lancer le jeu. « désactivé » saute la préparation et utilise ce qui est déjà en cache.
How many shaders are prepared at once (WinMac's default is 4). More is faster on Macs with more cores and memory. ||| Combien de shaders sont préparés à la fois (4 par défaut dans WinMac). Plus est plus rapide sur les Mac avec plus de cœurs et de mémoire.
skip tells the game its intro movies are not there, so it goes straight on. If a start hangs at a black screen with it on, set it back to default. ||| « passer » dit au jeu que ses vidéos d'intro sont absentes, il continue donc directement. Si un démarrage reste bloqué sur un écran noir avec cette option, remettez default.
pc (the default): the PC layout with mouse look. legacy: the older keyboard table. xbox: the layout from before WinMac's PR #21, with Xbox prompts, stick-based mouse look and F8 to release the mouse. ||| pc (par défaut) : la disposition PC avec la visée à la souris. legacy : l'ancienne table du clavier. xbox : la disposition d'avant la PR #21 de WinMac, avec les icônes Xbox, la visée au stick et F8 pour libérer la souris.
Play with ||| Jouer avec
Combine keyboard and controllers ||| Combiner clavier et manettes
Mouse speed ||| Vitesse de la souris
keyboard and mouse ||| clavier et souris
Xbox controller ||| manette Xbox
DualSense / PlayStation controller ||| manette DualSense / PlayStation
Nintendo controller ||| manette Nintendo
on (the default): the keyboard, mouse and every controller act as one player. off: each controller is a player of its own. ||| « activé » (par défaut) : le clavier, la souris et toutes les manettes agissent comme un seul joueur. « désactivé » : chaque manette est un joueur distinct.
Camera speed for the mouse and trackpad (1 is the default). ||| Vitesse de la caméra pour la souris et le trackpad (1 par défaut).
# ---- WinMac.app options, quick sets, button mappings
The title's output size (its display modes on the Series S profile); the 3D picture is drawn smaller and scaled up to it. A new size translates shaders again on its first starts. 2560x1440 and 3840x2160 need the Series X console. The ultrawide sizes (21:9: 2560x1080 and 3440x1440; 32:9: 3840x1080 and 5120x1440) need WinMac 0.1.10 or newer: the game draws its picture and HUD in that shape, for a screen of the same shape. A larger size costs more GPU time: 5120x1440 is close to 3840x2160. fit my screen: the launcher picks the size at each start from the display it is on, in that display's shape. ||| La taille de sortie du jeu (ses modes d'affichage du profil Series S) ; l'image 3D est dessinée plus petite puis agrandie à cette taille. Une nouvelle taille retraduit les shaders lors des premiers lancements. 2560x1440 et 3840x2160 nécessitent la console Series X. Les tailles ultralarges (21:9 : 2560x1080 et 3440x1440 ; 32:9 : 3840x1080 et 5120x1440) nécessitent WinMac 0.1.10 ou plus récent : le jeu dessine l'image et le HUD dans cette forme, pour un écran de la même forme. Une taille plus grande coûte plus de temps GPU : 5120x1440 est proche de 3840x2160. « fit my screen » (adapter à mon écran) : le launcher choisit la taille à chaque lancement d'après l'écran où il se trouve, dans la forme de cet écran.
Upscaler: launch variables ||| Upscaler : variables de lancement
Frame-rate counter and F10 menu: launch variables ||| Compteur d'images et menu F10 : variables de lancement
Mouse, sticks and steering: launch variables ||| Souris, sticks et direction : variables de lancement
Memory: launch variables ||| Mémoire : variables de lancement
Compute and hybrid rays: launch variables ||| Rayons en calcul et hybrides : variables de lancement
Ray tracing ||| Lancer de rayons
Counter size ||| Taille du compteur
In-game settings menu (F10) ||| Menu des réglages en jeu (F10)
Press Enter on start-up ||| Appuyer sur Entrée au démarrage
Mouse look ||| Visée à la souris
Mouse dead zone ||| Zone morte de la souris
Stick dead zone ||| Zone morte du stick
Gradual steering ||| Direction progressive
Memory preset ||| Préréglage mémoire
Texture levels to skip ||| Niveaux de texture à ignorer
Metal budget (GB) ||| Budget Metal (Go)
Release unused textures ||| Libérer les textures inutilisées
Prevent App Nap ||| Empêcher App Nap
Bypass shader cache ||| Ignorer le cache des shaders
Bundled compute helpers ||| Assistants de calcul inclus
Traversal mode ||| Mode de parcours
Load all replacements ||| Charger tous les remplacements
FSR 4 Lite ||| FSR 4 Lite
FSR 4 Lite + pixel fix ||| FSR 4 Lite + correction des pixels
FSR 4.1.1 full model ||| FSR 4.1.1, modèle complet
FSR 4.1.1 full, exact math ||| FSR 4.1.1 complet, calcul exact
FSR 4.1.1 full, lossy ||| FSR 4.1.1 complet, avec pertes
MetalFX temporal ||| MetalFX temporel
MetalFX spatial ||| MetalFX spatial
bilinear ||| bilinéaire
the game's own ||| celui du jeu
16 GB Mac ||| Mac 16 Go
previous ||| précédent
standard ||| standard
experimental ||| expérimental
How big the frame-rate counter at the top is drawn, 1 to 6. ||| La taille du compteur d'images en haut, de 1 à 6.
on (the default): F10, fn+F10 or View + Menu on a pad opens WinMac's settings over the game. off hides it. ||| « activé » (par défaut) : F10, fn+F10 ou View + Menu sur une manette ouvrent les réglages de WinMac par-dessus le jeu. « désactivé » les masque.
on (the default): the launcher presses Enter 20, 30 and 40 seconds in, so the game passes its first screens by itself. off leaves them to you. ||| « activé » (par défaut) : Entrée est pressée à 20, 30 et 40 secondes, le jeu passe donc seul ses premiers écrans. « désactivé » vous les laisse.
on (the default): moving the mouse turns the camera. Click the game window to capture the mouse; F6 or Option+Esc releases it. ||| « activé » (par défaut) : bouger la souris tourne la caméra. Cliquez dans la fenêtre du jeu pour capturer la souris ; F6 ou Option+Échap la libère.
Small mouse movements below this are ignored. ||| Les petits mouvements de souris en dessous sont ignorés.
A controller stick's movement below this is ignored (0.15 by default). Raise it if the camera or character drifts. ||| Le mouvement du stick en dessous est ignoré (0.15 par défaut). Augmentez-le si la caméra ou le personnage dérive.
on (the default): A and D steer to full lock in about a tenth of a second, so cars do not jerk. off steers at once. ||| « activé » (par défaut) : A et D braquent à fond en un dixième de seconde environ, les voitures ne sursautent pas. « désactivé » braque d'un coup.
16 GB Mac: WinMac's set for Macs with 16 GB of memory (textures given up earlier, shader containers kept on disk). The launcher's recommended settings already pick it on 16 and 18 GB Macs. ||| « Mac 16 Go » : le préréglage de WinMac pour les Mac à 16 Go (textures libérées plus tôt, conteneurs de shaders gardés sur disque). Les réglages recommandés du lanceur le choisissent déjà sur les Mac à 16 et 18 Go.
Leaves out the finest levels of large textures: saves memory, textures look softer. 0 is the default. ||| Omet les niveaux les plus fins des grandes textures : économise la mémoire, les textures sont plus douces. 0 par défaut.
Above this much GPU memory, WinMac gives empty heaps back at once. Lower helps a small Mac keep room for macOS. ||| Au-delà de cette mémoire GPU, WinMac rend aussitôt les tas vides. Plus bas aide un petit Mac à garder de la place pour macOS.
on: frees textures the game is not using when the GPU nears its memory limit. ||| « activé » : libère les textures inutilisées quand le GPU approche de sa limite de mémoire.
on (the default): macOS does not slow the game down when its window is in the background. ||| « activé » (par défaut) : macOS ne ralentit pas le jeu quand sa fenêtre est en arrière-plan.
on: builds every Metal pipeline again instead of reading the saved ones. Only for troubleshooting: starts get much slower. ||| « activé » : reconstruit chaque pipeline Metal au lieu de lire ceux enregistrés. Seulement pour le dépannage : les démarrages deviennent bien plus lents.
With Compute rays: on (the default) uses WinMac's eight faster compute shaders for indirect lighting, clouds and more. off uses the game's own, translated. ||| Avec les rayons en calcul : « activé » (par défaut) utilise les huit shaders de calcul plus rapides de WinMac pour l'éclairage indirect, les nuages, etc. « désactivé » utilise ceux du jeu, traduits.
With Compute rays: how rays walk the scene. standard (3) is the default, previous (2) the older box test, experimental (4) builds on 3. ||| Avec les rayons en calcul : comment les rayons parcourent la scène. standard (3) par défaut, précédent (2) l'ancien test, expérimental (4) part du 3.
With Hybrid rays: on loads every bundled tracing replacement as well. Hardware rays always loads them. ||| Avec les rayons hybrides : « activé » charge aussi tous les remplacements de traçage inclus. Les rayons matériels les chargent toujours.
Fastest ||| Le plus rapide
Balanced ||| Équilibré
Best picture ||| Meilleure image
Reset all ||| Tout réinitialiser
720p output, balanced render quality, MetalFX, fewer people and cars, shorter draw distance. For any Mac, and the first choice on 16 GB. ||| Sortie 720p, qualité de rendu balanced, MetalFX, moins de passants et de voitures, distance d'affichage réduite. Pour tout Mac, et le premier choix à 16 Go.
1080p at the game's own render size (quality), FSR 4 Lite where it is installed, the game's own crowds, traffic and draw distance. Needs a fast Mac (M3 Pro or newer, 24 GB or more). ||| 1080p à la taille de rendu propre au jeu (quality), FSR 4 Lite s'il est installé, foule, trafic et distance d'affichage du jeu. Nécessite un Mac rapide (M3 Pro ou plus récent, 24 Go ou plus).
Every option on this page back to default: WinMac's own choices and the launcher's recommended settings. ||| Toutes les options de cette page reviennent par défaut : les choix de WinMac et les réglages recommandés du lanceur.
Quick set-up: one click picks the main options for you. You can change any of them below. ||| Réglage rapide : un clic choisit les options principales pour vous. Vous pouvez les modifier ci-dessous.
Set every option on this page back to default? ||| Remettre toutes les options de cette page par défaut ?
Prepare recent pipelines ||| Préparer les pipelines récents
Builds the Metal pipelines you used in earlier play again, with your current settings, then quits. Useful after a cache reset or an update: the first minutes of play get smoother. Takes several minutes. ||| Reconstruit les pipelines Metal de vos parties précédentes avec vos réglages actuels, puis quitte. Utile après une réinitialisation du cache ou une mise à jour : les premières minutes sont plus fluides. Prend plusieurs minutes.
Preparing the Metal pipelines of your earlier play. This takes several minutes; the game quits by itself. ||| Préparation des pipelines Metal de vos parties précédentes. Cela prend plusieurs minutes ; le jeu se ferme tout seul.
Button mappings ||| Affectation des touches
Which keys, mouse buttons and controller buttons do what in the game. ||| Quelles touches, boutons de souris et de manette font quoi dans le jeu.
Filter actions or keys ||| Filtrer les actions ou les touches
Keyboard and mouse ||| Clavier et souris
Choose what each physical button sends to the game. All connected controllers share this layout; the prompts show the game button. ||| Choisissez ce que chaque bouton physique envoie au jeu. Toutes les manettes connectées partagent cette disposition ; les indications montrent le bouton du jeu.
Type the keys for each action, separated by commas, or NONE to unbind. MOUSE1, MOUSE2 and MOUSE3 are the left, right and middle buttons. ||| Tapez les touches de chaque action, séparées par des virgules, ou NONE pour retirer. MOUSE1, MOUSE2 et MOUSE3 sont les boutons gauche, droit et du milieu.
Changes apply on the next launch. ||| Les changements s'appliquent au prochain lancement.
Check the binding for {0} ||| Vérifiez l'affectation de {0}
Button mappings saved: {0} ||| Affectation des touches enregistrée : {0}
Unbound ||| Non affecté
The button mappings come with WinMac's source: press Install / Update first. ||| L'affectation des touches vient avec la source de WinMac : appuyez d'abord sur Installer / Mettre à jour.
Auto Update ||| Mise à jour auto
Show Pre-launch Tips ||| Conseils avant lancement
Recommended settings ||| Paramètres recommandés
Automatic backup ||| Copie automatique
Choose… ||| Choisir…
The runner's settings for the game, the same as its F10 menu. Changes apply at the next start; "default" keeps the runner's own choice. ||| Les réglages du runner pour le jeu, les mêmes que son menu F10. Les changements s'appliquent au prochain lancement ; « default » garde le choix du runner.
Tools ||| Outils
Activity log ||| Journal d'activité
What the runner prints while it downloads, builds and runs ||| Ce que le runner affiche pendant le téléchargement, la compilation et le jeu
Automatic ||| Automatique
Xbox ||| Xbox
DualSense ||| DualSense
Nintendo ||| Nintendo
Keyboard, mouse and any paired controller all work; the prompts show your keys. ||| Clavier, souris et toute manette appairée fonctionnent ; les indications montrent vos touches.
The game sees no controller and shows your keys in its prompts. ||| Le jeu ne voit aucune manette et montre vos touches dans ses indications.
Pair the controller with macOS first (System Settings, Bluetooth). The prompts show Xbox buttons. ||| Appairez d'abord la manette avec macOS (Réglages Système, Bluetooth). Les indications montrent les boutons Xbox.
Pair the controller with macOS first (System Settings, Bluetooth). The prompts show PlayStation buttons. ||| Appairez d'abord la manette avec macOS (Réglages Système, Bluetooth). Les indications montrent les boutons PlayStation.
Pair the controller with macOS first (System Settings, Bluetooth). The prompts show Nintendo buttons. ||| Appairez d'abord la manette avec macOS (Réglages Système, Bluetooth). Les indications montrent les boutons Nintendo.
Button mappings… ||| Affectation des touches…
Open on GitHub ||| Ouvrir sur GitHub
Uninstall… ||| Désinstaller…
Advanced ||| Avancé
Launch options for experienced users: extra arguments and environment variables ||| Options de lancement pour utilisateurs avancés : arguments supplémentaires et variables d'environnement
What the runner's project recommends; the launcher uses it at every start unless Recommended settings is off in Settings. ||| Ce que recommande le projet du runner ; le lanceur l'applique à chaque lancement, sauf si Paramètres recommandés est désactivé dans Settings.
Each runner's project recommends settings for running the game on a Mac, and the launcher uses them at every start. What a runner recommends is on its page, under Advanced; your own launch options win over it. ||| Le projet de chaque runner recommande des réglages pour jouer sur Mac, et le lanceur les applique à chaque lancement. Ce qu'un runner recommande est sur sa page, dans Avancé ; vos propres options de lancement l'emportent.
working… ||| en cours…
Downloading update ||| Téléchargement de la mise à jour
Removing ||| Suppression de
Deleting the pipeline cache ||| Suppression du cache des pipelines
Clearing caches ||| Nettoyage des caches
Install updates automatically ||| Installer les mises à jour automatiquement
A new version is installed as soon as the launcher opens. ||| Une nouvelle version s'installe dès l'ouverture du lanceur.
Your own runners ||| Vos propres runners
Up to three runners from GitHub that are not in the list. Paste the repository's address, for example https://github.com/Marvisak/VIctory; each one gets a page under Launch. ||| Jusqu'à trois runners GitHub absents de la liste. Collez l'adresse du dépôt, par exemple https://github.com/Marvisak/VIctory ; chacun obtient une page sous Launch.
Slot 1 ||| Emplacement 1
Slot 2 ||| Emplacement 2
Slot 3 ||| Emplacement 3
Calculating sizes… ||| Calcul des tailles…
No runners installed yet. ||| Aucun runner installé pour l'instant.
Clear All Caches… ||| Vider tous les caches…
Deletes every runner's shader and pipeline cache. Runners, the game and saves are kept; the next starts translate shaders again. ||| Supprime le cache de shaders et de pipelines de chaque runner. Runners, jeu et sauvegardes sont conservés ; les prochains lancements retraduisent les shaders.
Start Over ||| Tout recommencer
Start Over… ||| Tout recommencer…
Deletes all runners with their game data and saves, the caches, the save backups and the launcher's settings, as on a first start. The game files you chose are not touched. Copy any save you want to keep first. ||| Supprime tous les runners avec leurs données de jeu et sauvegardes, les caches, les copies de sauvegarde et les réglages du lanceur, comme au premier lancement. Les fichiers du jeu choisis ne sont pas touchés. Copiez d'abord les sauvegardes à garder.
This deletes all runners with their game data and saves, the caches, the save backups and the launcher's settings. It cannot be undone.\n\nStart over? ||| Cela supprime tous les runners avec leurs données de jeu et sauvegardes, les caches, les copies de sauvegarde et les réglages du lanceur. C'est irréversible.\n\nTout recommencer ?
Done. The launcher is as on a first start. ||| Terminé. Le lanceur est comme au premier lancement.
Starting over ||| Réinitialisation
Saved in the runner's settings.ini. ||| Enregistré dans le settings.ini du runner.
Start the game once with this runner: it writes the file with every option. ||| Lancez le jeu une fois avec ce runner : il écrit le fichier avec toutes les options.
# ---- WinMac 0.1.8: reduced-grid FSR 4, screen effects, native DualSense
Sets up AMD's FSR 4 upscaler for WinMac through a community Metal port (its v4.7 release): a 31 MB download and about a minute of building. Needs macOS 26 or newer and Xcode's Metal toolchain. Once installed, FSR 4 Lite upscales by default; Game Settings, Picture, Upscaler picks another model. ||| Installe l'upscaler FSR 4 d'AMD pour WinMac via un portage Metal de la communauté (sa version v4.7) : 31 Mo à télécharger et environ une minute de compilation. Nécessite macOS 26 ou plus récent et la chaîne d'outils Metal de Xcode. Une fois installé, FSR 4 Lite est l'upscaler par défaut ; Réglages du jeu, Image, Upscaler permet de choisir un autre modèle.
What scales the picture up to the output size. FSR 4 Lite is WinMac's default on every Mac once FSR 4 is installed (the Install FSR 4 button), else MetalFX temporal, sharp and fast. FSR 4 keeps thin things such as overhead wires steady in motion and needs 1920x1080 output; on M1 to M4 it costs more GPU time than on M5, so choose MetalFX temporal there if the frame rate matters more. The full models cost more than Lite; the reduced-grid ones cost less and lose some detail, and need FSR 4 installed again (Reinstall FSR 4) if it was installed before WinMac 0.1.8. Picking here clears the upscaler chosen in the F10 menu, which would win over it. ||| Ce qui agrandit l'image à la taille de sortie. FSR 4 Lite est le choix par défaut de WinMac sur tous les Mac une fois FSR 4 installé (bouton Install FSR 4), sinon MetalFX temporel, net et rapide. FSR 4 garde stables en mouvement les éléments fins comme les câbles aériens et nécessite une sortie 1920x1080 ; sur M1 à M4 il coûte plus de temps GPU que sur M5, choisissez donc MetalFX temporel si la fréquence d'images compte davantage. Les modèles complets coûtent plus que Lite ; ceux à grille réduite coûtent moins et perdent un peu de détail, et demandent de réinstaller FSR 4 (Reinstall FSR 4) s'il a été installé avant WinMac 0.1.8. Choisir ici efface l'upscaler choisi dans le menu F10, qui sinon l'emporterait.
WinMac's own defaults: the game's 1080p output at balanced render quality (58 %) with FSR 4 Lite where it is installed, else MetalFX. ||| Les réglages par défaut de WinMac : sortie 1080p du jeu en qualité de rendu équilibrée (58 %) avec FSR 4 Lite là où il est installé, sinon MetalFX.
What you play with. keyboard and mouse: the game sees no controller and shows your keys in its prompts. A controller: pair it with macOS first; the game shows its buttons (Xbox, DualSense / PlayStation or Nintendo) and the keyboard and mouse keep working. whatever I used last: the prompts follow the last device used (with a DualSense on native input, the DualSense tab). The xbox control layout always shows Xbox buttons. ||| Ce avec quoi vous jouez. clavier et souris : le jeu ne voit aucune manette et affiche vos touches dans ses invites. Une manette : jumelez-la d'abord avec macOS ; le jeu affiche ses boutons (Xbox, DualSense / PlayStation ou Nintendo) et le clavier et la souris fonctionnent toujours. le dernier utilisé : les invites suivent le dernier appareil utilisé (avec une DualSense en entrée native, onglet DualSense). La disposition xbox affiche toujours les boutons Xbox.
Controller rumble (Wine) ||| Vibration de la manette (Wine)
Vibration of Xbox and other controllers through Wine; off by default. A DualSense on native input vibrates through its own settings (the DualSense tab). ||| Vibration des manettes Xbox et autres via Wine ; désactivée par défaut. Une DualSense en entrée native vibre selon ses propres réglages (onglet DualSense).
Flicker and flash fixes: launch variables ||| Corrections du scintillement et des éclairs : variables de lancement
Screen effects: launch variables ||| Effets d'écran : variables de lancement
Input and prompts: launch variables ||| Entrée et invites : variables de lancement
Vibration: launch variables ||| Vibration : variables de lancement
Driving and game effects: launch variables ||| Conduite et effets du jeu : variables de lancement
Touchpad, light and USB: launch variables ||| Pavé tactile, lumière et USB : variables de lancement
Controller speaker and radio: launch variables ||| Haut-parleur de la manette et radio : variables de lancement
FSR 4 Lite, reduced grid ||| FSR 4 Lite, grille réduite
FSR 4.1.1 full, reduced grid ||| FSR 4.1.1 complet, grille réduite
whatever I used last ||| le dernier utilisé
Reflection speckle fix ||| Correction des points dans les reflets
on: clears stale ray directions, so reflections show no colored flashes with stand-in lighting. Off by default. ||| activé : efface les directions de rayons périmées, pour que les reflets n'aient pas d'éclairs colorés avec l'éclairage de remplacement. Désactivé par défaut.
Scenery flicker fix ||| Correction du scintillement du décor
on: waits for the GPU before culling distant scenery. Can stop trees and buildings blinking out for a frame, but may lower the frame rate. Off by default. ||| activé : attend le GPU avant d'éliminer le décor lointain. Peut empêcher arbres et bâtiments de disparaître une image, mais peut réduire la fréquence d'images. Désactivé par défaut.
Depth of field ||| Profondeur de champ
off keeps the whole picture in focus, backgrounds in cutscenes and when aiming included. A change translates those shaders again on the next start. ||| désactivé garde toute l'image nette, y compris l'arrière-plan des cinématiques et pendant la visée. Un changement retraduit ces shaders au prochain démarrage.
Dark screen edges ||| Bords d'écran sombres
off removes the dark gradient at the top and bottom of the screen. It is strongest at night. ||| désactivé supprime le dégradé sombre en haut et en bas de l'écran. Il est plus fort la nuit.
Vignette ||| Vignettage
off removes the darker corners. ||| désactivé supprime les coins plus sombres.
Heat haze ||| Brume de chaleur
off removes heat shimmer. The sky and haze stay. ||| désactivé supprime le miroitement de chaleur. Le ciel et la brume restent.
Native DualSense input ||| Entrée DualSense native
To play with a DualSense: connect it to the Mac (USB cable, or pair it in System Settings → Bluetooth) and set this to on. That is all: on also sets Play with to whatever I used last, so the game sees the controller. You get the DualSense's own vibration, adaptive triggers, light bar and touchpad. The other rows on this tab only work with this on. Off by default; applies on the next game start. ||| Pour jouer avec une DualSense : branchez-la au Mac (câble USB, ou jumelez-la dans Réglages Système → Bluetooth) et réglez ceci sur activé. C'est tout : activé règle aussi Jouer avec sur le dernier utilisé, pour que le jeu voie la manette. Vous avez les vibrations propres à la DualSense, les gâchettes adaptatives, la barre lumineuse et le pavé tactile. Les autres lignes de cet onglet ne fonctionnent qu'avec ceci activé. Désactivé par défaut ; s'applique au prochain lancement du jeu.
Native feedback ||| Retour natif
on (the default): vibration, triggers and light. input only: buttons and sticks alone. The DualSense page of the F10 menu needs it. ||| activé (par défaut) : vibrations, gâchettes et lumière. entrée seule : boutons et sticks uniquement. La page DualSense du menu F10 en a besoin.
input only ||| entrée seule
Diagnostic trace ||| Trace de diagnostic
on: writes controller activity summaries to the game log. ||| activé : écrit des résumés de l'activité de la manette dans le journal du jeu.
Grip vibration ||| Vibration des poignées
Strength of the grips' vibration, 0 to 10 (10 by default). ||| Force de la vibration des poignées, de 0 à 10 (10 par défaut).
Soft vibration boost ||| Renfort des vibrations faibles
Lifts faint effects while keeping silence silent and full impacts as they are. Off by default. ||| Renforce les effets faibles tout en laissant le silence silencieux et les chocs complets tels quels. Désactivé par défaut.
light ||| léger
medium ||| moyen
high ||| fort
Short grip pulses ||| Impulsions courtes des poignées
on: short pulses in the grips. Off by default. ||| activé : impulsions courtes dans les poignées. Désactivé par défaut.
Grip routing ||| Répartition entre poignées
combined (the default) or split: low and high tones in separate grips when both are available. ||| combiné (par défaut) ou séparé : tons graves et aigus dans des poignées distinctes quand les deux sont disponibles.
combined ||| combiné
split ||| séparé
Trigger vibration ||| Vibration des gâchettes
Strength of the triggers' vibration, 0 to 10 (10 by default). Resistance takes priority during a vehicle stop. ||| Force de la vibration des gâchettes, de 0 à 10 (10 par défaut). La résistance a la priorité pendant un cran en véhicule.
Adaptive triggers for driving ||| Gâchettes adaptatives pour la conduite
on: R2 gets a stop at 70 % of its travel. Off by default. The other driving rows need it. ||| activé : R2 a un cran à 70 % de sa course. Désactivé par défaut. Les autres lignes de conduite en ont besoin.
Brake resistance ||| Résistance du frein
on: an L2 stop for the braking effects WinMac recognizes. ||| activé : un cran sur L2 pour les effets de freinage que WinMac reconnaît.
Game effects ||| Effets du jeu
on: the game's own light bar colors, adaptive triggers and more brake detection. ||| activé : les couleurs de barre lumineuse du jeu, des gâchettes adaptatives et une meilleure détection du freinage.
Early braking ||| Freinage anticipé
on: readies L2 after acceleration and between quick brake taps, and retries short L2 pulls. Needs Brake resistance and Game effects. ||| activé : prépare L2 après une accélération et entre des freinages rapides, et réessaie les courtes pressions sur L2. Nécessite Résistance du frein et Effets du jeu.
Adaptive speed limiter ||| Limiteur de vitesse adaptatif
allow: changes driving input. Brake or squeeze R2 to 88 % to override; F10 can pause it. Off by default. ||| autoriser : modifie l'entrée de conduite. Freinez ou pressez R2 à 88 % pour passer outre ; F10 peut le mettre en pause. Désactivé par défaut.
allow ||| autoriser
Vehicle resistance ||| Résistance en véhicule
How hard R2 pushes back in a vehicle (20 % by default). ||| La force avec laquelle R2 résiste en véhicule (20 % par défaut).
Adaptive resistance ||| Résistance adaptative
The game's trigger effects outside vehicles, 0 to 10 (5 with Game effects, else 0). Needs Game effects. ||| Les effets de gâchettes du jeu hors véhicule, de 0 à 10 (5 avec Effets du jeu, sinon 0). Nécessite Effets du jeu.
Touchpad ||| Pavé tactile
click (the default): a click sends View. map: drag and pinch the map (needs Map gestures). swipes: swipes tap the D-pad. both: map and swipes. ||| clic (par défaut) : un clic envoie View. carte : glisser et pincer la carte (nécessite Gestes de carte). balayages : les balayages appuient sur la croix. les deux : carte et balayages.
click ||| clic
map ||| carte
swipes ||| balayages
both ||| les deux
Map gestures ||| Gestes de carte
on: map drag and pinch on the touchpad. A touchpad click always sends View. ||| activé : glisser et pincer la carte sur le pavé tactile. Un clic du pavé envoie toujours View.
Light bar ||| Barre lumineuse
system: macOS's color (the default; game with Game effects on). game: the game's colors, needs Game effects. Or a fixed color, or off. ||| système : la couleur de macOS (par défaut ; jeu avec Effets du jeu activé). jeu : les couleurs du jeu, nécessite Effets du jeu. Ou une couleur fixe, ou désactivé.
system ||| système
game ||| jeu
blue ||| bleu
red ||| rouge
amber ||| ambre
white ||| blanc
USB audio observer ||| Observateur audio USB
on: USB playback of the game's haptics by default. A muted or missing controller output falls back to ordinary vibration. The USB rows below need it. ||| activé : lecture USB des retours haptiques du jeu par défaut. Une sortie de manette coupée ou absente revient à la vibration ordinaire. Les lignes USB ci-dessous en ont besoin.
USB haptics ||| Haptique USB
off, trace only or USB playback (the default with the USB audio observer on). One compatible wired DualSense; F10 shows what is available. ||| désactivé, trace seule ou lecture USB (par défaut avec l'observateur audio USB activé). Une DualSense filaire compatible ; F10 montre ce qui est disponible.
trace only ||| trace seule
USB playback ||| lecture USB
USB strength ||| Force USB
Strength of USB vibration, 0 to 10 (10 by default). 0 also mutes the controller speaker. ||| Force de la vibration USB, de 0 à 10 (10 par défaut). 0 coupe aussi le haut-parleur de la manette.
USB detail enhancement ||| Renfort des détails USB
Boosts quiet wired effects: standard up to 2.5×, strong (the default) up to 6×. Both keep full-scale impacts. ||| Renforce les effets filaires faibles : standard jusqu'à 2,5×, fort (par défaut) jusqu'à 6×. Les deux gardent les chocs complets.
strong ||| fort
Temporary USB volume ||| Volume USB temporaire
on: raises a silent controller to −12 dB for USB playback and restores the old level after. Keep headphones unplugged. ||| activé : monte une manette muette à −12 dB pour la lecture USB et rétablit l'ancien niveau ensuite. Laissez les écouteurs débranchés.
Controller speaker ||| Haut-parleur de la manette
USB only. on: GPS and phone ringing play from the controller (turns on the USB audio observer and the speaker trial with it). Bluetooth keeps sound on the Mac. Off by default. ||| USB uniquement. activé : le GPS et la sonnerie du téléphone sortent de la manette (active aussi l'observateur audio USB et l'essai du haut-parleur). En Bluetooth le son reste sur le Mac. Désactivé par défaut.
USB speaker trial ||| Essai du haut-parleur USB
on: the wired speaker controls in F10, through WinMac's speaker bridge (setup builds it). Needs the USB audio observer and USB playback. ||| activé : les commandes du haut-parleur filaire dans F10, via le pont haut-parleur de WinMac (setup le compile). Nécessite l'observateur audio USB et la lecture USB.
Police scanner ||| Scanner de police
dispatch plays when the game sends it; automatic adds nearby radio when it is quiet; off mutes only the scanner. Needs the controller speaker. ||| le dispatch joue quand le jeu l'envoie ; automatique ajoute la radio proche quand c'est calme ; désactivé coupe seulement le scanner. Nécessite le haut-parleur de la manette.
dispatch ||| dispatch
environmental radio ||| radio d'ambiance
Speaker volume ||| Volume du haut-parleur
Controller speaker volume, 0 to 10 (3 by default). 0 mutes only the controller speaker. ||| Volume du haut-parleur de la manette, de 0 à 10 (3 par défaut). 0 coupe seulement ce haut-parleur.
""";
}
