# Bonnes Pratiques de Développement

## 🎯 Principes Généraux

### 1. **Single Responsibility Principle (SRP)**

Chaque classe doit avoir une seule raison de changer.

❌ Mauvais:

```csharp
public class GestionnaireTout
{
    public void GenererGraphique() { }
    public void EntraînerModele() { }
    public void SauvegarderFichier() { }
    public void EnvoyerEmail() { }
}
```

✅ Bon:

```csharp
public class GenerateurGraphique { }
public class EntraîneModele { }
public class GestionnaireFichier { }
public class ServiceEmail { }
```

### 2. **Dependency Injection**

Injecter les dépendances plutôt que les créer localement.

❌ Mauvais:

```csharp
public class Graphique
{
    private Config config = new Config(); // Dépendance dur-codée
}
```

✅ Bon:

```csharp
public class Graphique
{
    private readonly IConfig _config;
    public Graphique(IConfig config) => _config = config;
}
```

### 3. **Interface Segregation**

Utiliser des interfaces spécifiques plutôt que générales.

❌ Mauvais:

```csharp
public interface IGestionnaire
{
    void Generer();
    void Entraîner();
    void Evaluer();
    void Visualiser();
}
```

✅ Bon:

```csharp
public interface IGraphique { void Generer(); }
public interface IModeleML { void Entraîner(); }
public interface IEvaluation { void Evaluer(); }
```

## 📋 Checklist pour Ajouter une Fonctionnalité

### Avant de commencer:

- [ ] Créer une branche dédiée
- [ ] Vérifier l'interface appropriée
- [ ] Documenter les dépendances

### Pendant le développement:

- [ ] Respecter la structure des dossiers
- [ ] Implémenter l'interface appropriée
- [ ] Ajouter les en-têtes XML de documentation
- [ ] Gérer les exceptions correctement
- [ ] Logger les actions importantes

### Après le développement:

- [ ] Écrire des tests unitaires
- [ ] Enregistrer le composant dans ComponentRegistry
- [ ] Documenter dans les commentaires
- [ ] Vérifier que le build passe
- [ ] Faire une pull request

## 📝 Conventions de Nommage

### C#

```csharp
// Classes: PascalCase
public class GenerateurGraphique { }

// Méthodes: PascalCase
public string Generer() { }

// Variables privées: _camelCase
private string _cheminSortie;

// Constantes: UPPER_CASE
private const string DOSSIER_SORTIE = "outputs";

// Interfaces: INouvelle
public interface IGraphique { }
```

### Python

```python
# Classes: PascalCase
class GenerateurGraphique:
    pass

# Méthodes: snake_case
def generer(self):
    pass

# Variables privées: _snake_case
self._chemin_sortie = ""

# Constantes: UPPER_CASE
DOSSIER_SORTIE = "outputs"

# Modules: snake_case
générateur_graphique.py
```

### Java

```java
// Classes: PascalCase
public class GenerateurGraphique { }

// Méthodes: camelCase
public String generer() { }

// Variables: camelCase
private String cheminSortie;

// Constantes: UPPER_CASE
private static final String DOSSIER_SORTIE = "outputs";

// Interfaces: Interface
public interface Graphique { }
```

## 🧪 Tester votre Code

### C# - Tests Unitaires

```csharp
[TestClass]
public class GraphiqueTests
{
    [TestMethod]
    public void Generer_CreeFichierValide()
    {
        var graphique = new MonGraphique();
        var path = graphique.Generer();

        Assert.IsTrue(File.Exists(path));
        Assert.IsTrue(path.EndsWith(".png"));
    }
}
```

### Python - Tests Unitaires

```python
import unittest

class TestGraphique(unittest.TestCase):
    def test_generer_creates_valid_file(self):
        graphique = MonGraphique()
        path = graphique.generer()

        self.assertTrue(Path(path).exists())
        self.assertTrue(path.endswith(".png"))
```

## ⚠️ Pièges à Éviter

### 1. Export de Fichiers

❌ Mauvais: Chemins codés en dur

```csharp
string path = "C:\\Users\\MyUser\\Documents\\graph.png";
```

✅ Bon: Utiliser AppConfig

```csharp
string path = AppConfig.ResolvePath("graph.png");
```

### 2. Duplication de Code

❌ Mauvais: Code répété

```csharp
var graphique1 = new GraphiqueMachineLearning();
graphique1.Generer();

var graphique2 = new GraphiquePro();
graphique2.Generer();

// ... par 10 foix
```

✅ Bon: Utiliser le registry

```csharp
ComponentRegistry.ExecuterTousLesGraphiques();
```

### 3. Gestion d'Erreurs

❌ Mauvais: Ignorer les erreurs

```csharp
try { File.WriteAllText(path, content); }
catch { }
```

✅ Bon: Logger et relancer

```csharp
try
{
    File.WriteAllText(path, content);
}
catch (IOException ex)
{
    Console.WriteLine($"Erreur d'écriture: {ex.Message}");
    throw;
}
```

### 4. Configuration

❌ Mauvais: Paramètres en dur

```csharp
public string Generer()
{
    string outputPath = "outputs";  // Codé en dur
    int width = 800;                // Codé en dur
}
```

✅ Bon: Utiliser Configuration

```csharp
public string Generer()
{
    string outputPath = AppConfig.OutputPath;
    int width = Config.DefaultGraphiqueWidth;
}
```

## 📚 Ressources & Références

- [SOLID Principles](https://en.wikipedia.org/wiki/SOLID)
- [Design Patterns](https://refactoring.guru/design-patterns)
- [Clean Code](https://www.oreilly.com/library/view/clean-code-a/9780136083238/)
- [Microsoft .NET Guidelines](https://docs.microsoft.com/en-us/dotnet/standard/design-guidelines/)

## 🤝 Collaboration

### Avant de pusher du code:

1. Vérifier que votre code ne casse rien: `dotnet build`
2. Vérifier que les tests passent: `dotnet test`
3. Respecter les conventions de nommage
4. Documenter ce qui n'est pas évident
5. Faire une pull request descriptive

### Message de commit:

```
[FEATURE] Ajouter support des graphiques 3D
- Implémentation de Graphique3D : IGraphique
- Tests unitaires inclus
- Documentation mise à jour
```

Vs:

```
Fix typo
```

## 🚀 Prochaines Étapes

- [ ] Mettre en place l'intégration continue
- [ ] Ajouter des tests systématiques
- [ ] Créer une documentation interactive
- [ ] Implémenter le logging centralisé
