# 🎓 Projet MachineLearning - Architecture & Organisation

> Un projet multi-langage pour démos de Machine Learning, Graphiques et Mathématiques en C#, Java et Python

## 🎯 Objectifs

- ✅ **Démonstration ML** : Implémentations de classification, régression, clustering
- ✅ **Visualisations** : Graphiques PNG, HTML interactifs, dashboards
- ✅ **Utilitaires** : Fonctions mathématiques, opérations matricielles
- ✅ **Architecture Propre** : Séparation des responsabilités, interfaces, patterns
- ✅ **Multi-langage** : C# .NET, Java, Python avec même logique

## 🚀 Démarrage Rapide

### Prerequisites

- .NET 10.0 SDK
- Java 11+
- Python 3.8+

### Installation & Exécution

#### C#

```bash
cd d:\MachinLearning
dotnet build
dotnet run
```

#### Java

```bash
javac src/Java/*.java
java -cp src/Java MachineLearning
```

#### Python

```bash
python src/Python/MachineLearning.py
```

## 📁 Structure du Projet

```
src/
├── CSharp/                 # .NET, C# 12+
│   ├── Utilities/          # Classes utilitaires
│   ├── MachineLearning/    # Modèles ML
│   ├── Graphics/           # Visualisations
│   ├── Programs/           # Points d'entrée
│   └── Services/           # Registry & Services
├── Java/                   # Classes Java
└── Python/                 # Modules Python

outputs/                   # Fichiers générés
docs/                      # Documentation
```

Voir [docs/PROJECT_STRUCTURE.md](docs/PROJECT_STRUCTURE.md) pour la structure détaillée.

## 🏗️ Architecture

### Interfaces Principales

```csharp
// C#
public interface IGraphique { string Generer(string? outputPath = null); }
public interface IModeleML { void Executer(); }
```

```python
# Python
class BaseGraphique(ABC): ...
class BaseMachineLearningModel(ABC): ...
```

### Configuration Centralisée

```csharp
AppConfig.RootPath          // Racine du projet
AppConfig.OutputPath        // dossier outputs/
AppConfig.ResolvePath(...)  // Résout un fichier
```

### Registry des Composants

```csharp
ComponentRegistry.RegisterGraphique("clé", () => new Graphique());
ComponentRegistry.RegisterModele("clé", () => new Modele());
ComponentRegistry.ExecuterTousLesGraphiques();
ComponentRegistry.ExecuterTousLesModeles();
```

## ✨ Fonctionnalités

### 📊 Graphiques

- Graphiques ML (courbes, scatter plots)
- Graphiques Pro (log-log, réseaux)
- Graphiques probabilités
- Dashboards interactifs (Plotly)
- Graphiques 3D

### 🤖 Modèles ML

- **Classification Binaire** (Sentiment Analysis)
  - ML.NET (C#) : SdcaLogisticRegression with Platt calibration
  - scikit-learn (Python) : LogisticRegression
  - Implémentation keystroke (Java)

### 🧮 Utilitaires

- ArrayUtils : Opérations sur tableaux
- Math : Fonctions mathématiques
- Matrix : Opérations matricielles
- Dictionnaire : Structures de données

## 📚 Documentation

- [ARCHITECTURE.md](ARCHITECTURE.md) - Vue d'ensemble de l'architecture
- [MIGRATION_GUIDE.md](MIGRATION_GUIDE.md) - Guide de migration vers la nouvelle structure
- [docs/PROJECT_STRUCTURE.md](docs/PROJECT_STRUCTURE.md) - Structure détaillée
- [docs/BEST_PRACTICES.md](docs/BEST_PRACTICES.md) - Conventions et bonnes pratiques

## 🔧 Configuration

### Chemins de Sortie

Les fichiers générés vont dans le dossier `outputs/`:

```
outputs/
├── graphique_*.png
├── graphique_*.html
├── dashboard_*.html
└── ...
```

### Ajouter un Composant

#### Nouveau Graphique (C#)

```csharp
public class MonGraphique : IGraphique
{
    public string Nom => "Mon Graphique";
    public string Generer(string? outputPath = null)
    {
        // Implémentation
        return path;
    }
}

// Dans Program.cs:
ComponentRegistry.RegisterGraphique("monGraphique", () => new MonGraphique());
```

#### Nouveau Modèle ML (Python)

```python
class MonModele(BaseMachineLearningModel):
    def executer(self):
        # Implémentation
        pass

# Dans registry:
ComponentRegistry.register_modele("monModele", lambda: MonModele())
```

## 🧪 Tests

```bash
# C#
dotnet test
```

## 🔄 Workflow de Contribution

1. **Créer une branche** : `git checkout -b feature/mon-feature`
2. **Implémenter** : Respecter l'architecture et les interfaces
3. **Tester** : Ajouter des tests unitaires
4. **Documenter** : Ajouter des commentaires XML et README
5. **Build** : `dotnet build` doit passer
6. **Push** : Créer une pull request

## 📊 Métriques et Rapports

### Exécution Complète

```
dotnet run
```

Génère:

- ✅ Tous les graphiques (`outputs/graphique_*.png`, `.html`)
- ✅ Tous les dashboards (`outputs/dashboard_*.html`)
- ✅ Rapports du modèle ML avec métriques
- ✅ Prédictions sur des exemples

### Rapport des Composants

```csharp
ComponentRegistry.AfficherRapport();
```

## 🎓 Exemples d'Utilisation

### C# - Classification Binaire

```csharp
var ia = new IAExemple();
// Accuracy: ~83%, AUC: ~85%, F1: ~82%
```

Résultat:

```
=== Démo IA C# (Classification binaire) ===
Accuracy : 83.33%
AUC      : 85.50%
F1 Score : 82.14%

Texte: 'Le produit est fantastique'
=> Prédiction: Positif (proba: 97.64%)
```

### Python - Analyse Sentiments

```python
from src.Python.MachineLearning import demo_classification_binaire
demo_classification_binaire()
```

### Java - Prédictions Simples

```java
MachineLearning.demoClassificationBinaire();
```

## 🛠️ Technologies Utilisées

### C# .NET

- **Microsoft.ML** 5.0.0 - ML.NET framework
- **OxyPlot** 2.2.0 - Graphiques scientifiques
- **MathNet.Numerics** 5.0.0 - Opérations mathématiques
- **Emgu.CV** 4.12.0 - Vision par ordinateur
- **System.Drawing.Common** - Graphiques GDI+

### Python

- **scikit-learn** - ML algorithms
- **NumPy** - Opérations numériques
- **Matplotlib** - Visualisations
- **Plotly** - Graphiques interactifs

### Java

- Standard Library + custom implementations

## 📈 Performance

| Composant                | Temps    | Sortie                  |
| ------------------------ | -------- | ----------------------- |
| GraphiqueMachineLearning | ~2s      | PNG                     |
| GraphiquePro             | ~3s      | PNG + HTML              |
| DashboardML              | ~1s      | HTML                    |
| IAExemple                | ~5s      | Métriques + prédictions |
| **Total**                | **~11s** | -                       |

## 🐛 Dépannage

### Build échoue

```
dotnet clean
dotnet build
```

### Fichiers ne se génèrent pas

```
AppConfig.InitializePaths();  // Vérifier le dossier outputs/
```

### Erreurs de chemins

- Utilisez `AppConfig.ResolvePath()` plutôt que des chemins codés en dur
- Vérifiez que `outputs/` existe et est accessible

## 📝 Conventions

Voir [docs/BEST_PRACTICES.md](docs/BEST_PRACTICES.md) pour:

- Conventions de nommage
- Patterns de développement
- Checklist de contribution
- Pièges à éviter

## 🚀 Améliorations Futures

- [ ] Tests unitaires complets
- [ ] CI/CD Pipeline (GitHub Actions)
- [ ] REST API pour les graphiques
- [ ] Web UI interactive
- [ ] Support bases de données (PostgreSQL, MongoDB)
- [ ] Logging centralisé (Serilog)
- [ ] Monitoring et métriques (Prometheus)
- [ ] Containers (Docker, Kubernetes)

## 📞 Support

Pour les questions ou corrections:

1. Vérifier la documentation dans `docs/`
2. Consulter `BEST_PRACTICES.md`
3. Créer une issue sur le repo

## 📄 Licence

MIT License - Libre d'utilisation à titre éducatif

---

**Créé avec ❤️ pour la science des données et le Machine Learning**
