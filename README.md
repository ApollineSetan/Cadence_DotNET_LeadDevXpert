Cadence permet à un musicien de :

- Créer un compte et gérer son propre répertoire (morceaux, gammes, improvisations), par instrument
- Logger ses séances de pratique (durée, tempo atteint, difficulté ressentie)
- Visualiser sa régularité sur une année complète via une heatmap, avec calcul de séries (streak actuel / record) et filtres par type de pratique, instrument ou morceau

## Stack technique vue en cours et réutilisée

- ASP.NET Core MVC (.NET 10)
- ASP.NET Core Identity pour l'authentification, avec `ApplicationUser`
- Entity Framework Core + SQLite (base embarquée)
- Bootstrap 5 pour la structure, avec identité visuelle légèrement personnalisée

## Fonctionnalités

- Inscription / connexion
- CRUD complet des pratiques, avec filtres par type et instrument
- Formulaire de session de pratique, adapté dynamiquement selon le type de pratique
- Dashboard avec heatmap annuelle, navigation entre années, filtres combinables (type / instrument / morceau)
- Sur la heatmap, des tooltips détaillés au survol (morceaux pratiqués, durée, difficulté ressentie)

## Usage de l'IA

J'ai utilisé Claude (Anthropic) comme assistant tout au long du développement, avec des niveaux d'implication différents selon les parties :

- **Structure générale du projet, modèles, CRUD, authentification** : en autonomie
- **Les Razor Pages** : avec quelques suggestions de code et de structure, mais principalement en autonomie
- **Débogage** : autonomie la plupart du temps, mais usage de l'IA pour interpréter des messages d'erreur que je ne connaissais pas encore
- **`ProgressService` et la logique de heatmap/streak** : c'est la partie où je me suis le plus appuyée sur l'IA. La logique de calcul des séries consécutives (streak) et la génération de la grille façon GitHub représentaient un niveau de complexité LINQ/algorithme au-delà de ce que j'avais vu en cours