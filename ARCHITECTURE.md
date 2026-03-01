# Architecture du Projet MachineLearning

## Structure des Dossiers

```
MachineLearning/
├── src/
│   ├── CSharp/
│   │   ├── Utilities/          # Classes utilitaires réutilisables
│   │   │   ├── ArrayUtils.cs
│   │   │   ├── Math.cs
│   │   │   ├── Matrix.cs
│   │   │   ├── Dictionnaire.cs
│   │   │   ├── Fonction.cs
│   │   │   └── Fichier.cs
│   │   ├── MachineLearning/    # Modèles et démos IA
│   │   │   ├── IAExemple.cs
│   │   │   └── IModeleML.cs (interface)
│   │   ├── Graphics/           # Classes graphiques et visualisations
│   │   │   ├── GraphiqueMachineLearning.cs
│   │   │   ├── GraphiquePro.cs
│   │   │   ├── GraphiqueProbabilites.cs
│   │   │   ├── DashboardML.cs
│   │   │   ├── Image.cs
│   │   │   ├── TestGraphique3D.cs
│   │   │   └── IGraphique.cs (interface)
│   │   └── Programs/
│   │       ├── Program.cs      # Point d'entrée principal
│   │       └── CliProgram.cs   # CLI avancée
│   ├── Java/
│   │   ├── MachineLearning.java
│   │   ├── GraphiqueMachineLearningJava.java
│   │   └── DashboardML.java
│   └── Python/
│       ├── MachineLearning.py
│       └── __init__.py
├── outputs/                     # Fichiers générés (PNG, HTML, etc.)
├── docs/                        # Documentation du projet
├── tests/                       # Tests unitaires (à implémer)
├── MachineLearning.sln
├── MachineLearning.csproj
└── README.md
```

## Principes Architecturaux

### 1. **Séparation des responsabilités**

- **Utilities** : Fonctions mathématiques et utilitaires pures
- **MachineLearning** : Modèles et algorithmes IA/ML
- **Graphics** : Visualisations et dashboards

### 2. **Interfaces et Abstraction**

- `IGraphique` : Interface commune pour tous les générateurs graphiques
- `IModeleML` : Interface commune pour les modèles ML

### 3. **Réutilisabilité**

- Classes utilitaires indépendantes des spécificités métier
- Services statiques pour les opérations communes

### 4. **Maintenabilité**

- Chaque classe responsable d'une seule tâche
- Dépendances explicites via interfaces

## Mappage des Fichiers Actuels

| Fichier Actuel              | Nouveau Chemin              | Catégorie |
| --------------------------- | --------------------------- | --------- |
| ArrayUtils.cs               | src/CSharp/Utilities/       | Utilities |
| Math.cs                     | src/CSharp/Utilities/       | Utilities |
| Matrix.cs                   | src/CSharp/Utilities/       | Utilities |
| Dictionnaire.cs             | src/CSharp/Utilities/       | Utilities |
| Fonction.cs                 | src/CSharp/Utilities/       | Utilities |
| Fichier.cs                  | src/CSharp/Utilities/       | Utilities |
| IAExemple.cs                | src/CSharp/MachineLearning/ | ML        |
| GraphiqueMachineLearning.cs | src/CSharp/Graphics/        | Graphics  |
| GraphiquePro.cs             | src/CSharp/Graphics/        | Graphics  |
| GraphiqueProbabilites.cs    | src/CSharp/Graphics/        | Graphics  |
| DashboardML.cs              | src/CSharp/Graphics/        | Graphics  |
| Image.cs                    | src/CSharp/Graphics/        | Graphics  |
| TestGraphique3D.cs          | src/CSharp/Graphics/        | Graphics  |
| Program.cs                  | src/CSharp/Programs/        | Programs  |
| CliProgram.cs               | src/CSharp/Programs/        | Programs  |
| MachineLearning.java        | src/Java/                   | Java      |
| MachineLearning.py          | src/Python/                 | Python    |

## Améliorations Prévues

- [ ] Créer les interfaces `IGraphique` et `IModeleML`
- [ ] Mettre en place les tests unitaires
- [ ] Centraliser la configuration (chemins, paramètres)
- [ ] Ajouter logging et gestion d'erreurs
- [ ] Configurer le build pour respecter la nouvelle structure
