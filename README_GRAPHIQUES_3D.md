# Générateurs de Graphiques 3D de Fonction Coût

Ce projet contient des générateurs de graphiques 3D pour visualiser les fonctions coût en machine learning, disponibles en **Python**, **C#** et **Java**.

## 📊 Types de Graphiques Disponibles

### 1. Graphique 3D de Fonction Coût

Visualisation 3D interactive d'une fonction coût avec :

- Surface colorée avec gradient (colormap Jet)
- Maillage visible sur la surface
- Minima et maxima locaux
- Rotation et zoom interactifs

### 2. Graphique 2D de Contours

Comparaison côte à côte de :

- Fonction coût non normalisée (forme elliptique)
- Fonction coût normalisée (forme circulaire)

---

## 🐍 Python

### Fichier

`graphique_ml.py`

### Utilisation

```python
from graphique_ml import creer_graphique_fonction_cout_3d, creer_graphique_fonction_cout

# Générer le graphique 3D
creer_graphique_fonction_cout_3d("mon_graphique_3d.png")

# Générer le graphique 2D (contours)
creer_graphique_fonction_cout("mon_graphique_2d.png")
```

### Exécution directe

```bash
python graphique_ml.py
```

Cela génère :

- `graphique_ml.png` - Courbe d'apprentissage
- `graphique_fonction_cout.png` - Contours 2D
- `graphique_fonction_cout_3d.png` - Surface 3D

### Dépendances

```bash
pip install numpy matplotlib scikit-learn
```

---

## 💻 C#

### Fichier

`GraphiqueMachineLearning.cs` - Classe avec la méthode `CreerGraphiqueFonctionCout3D()`

### Utilisation

```csharp
using MachineLearningApp;

// Générer le graphique 3D (format HTML interactif)
GraphiqueMachineLearning.CreerGraphiqueFonctionCout3D("graphique_3d.html");
```

### Compilation et exécution

```bash
# Compiler
csc /out:TestGraphique.exe TestGraphique3D.cs GraphiqueMachineLearning.cs

# Exécuter
TestGraphique.exe
```

Ou avec .NET :

```bash
dotnet build
dotnet run
```

### Sortie

Le fichier généré est un **fichier HTML** utilisant **Plotly.js** pour une visualisation 3D interactive dans le navigateur.

---

## ☕ Java

### Fichier

`GraphiqueMachineLearningJava.java`

### Utilisation

```java
// Générer le graphique 3D
GraphiqueMachineLearningJava.creerGraphiqueFonctionCout3D("graphique_3d.html");

// Générer le graphique 2D
GraphiqueMachineLearningJava.creerGraphiqueFonctionCout2D("graphique_2d.html");
```

### Compilation et exécution

```bash
# Compiler
javac GraphiqueMachineLearningJava.java

# Exécuter
java GraphiqueMachineLearningJava
```

### Sortie

- `graphique_fonction_cout_3d_java.html` - Graphique 3D interactif
- `graphique_fonction_cout_2d_java.html` - Contours 2D comparatifs

---

## 📝 Détails Techniques

### Fonction Coût Utilisée

La fonction mathématique implémentée est :

```
J(x, y) = sin(5x)·cos(5y)·2
        + (x - 0.3)²·8
        + (y - 0.5)²·8
        + sin(3x + 2y)·1.5
        - exp(-((x-0.7)² + (y-0.3)²)/0.05)·4
```

Cette fonction présente :

- Plusieurs minima locaux
- Un minimum global
- Des variations complexes utiles pour illustrer l'optimisation

### Technologies

| Langage | Bibliothèques 3D                  | Format de Sortie |
| ------- | --------------------------------- | ---------------- |
| Python  | Matplotlib + mpl_toolkits.mplot3d | PNG              |
| C#      | Plotly.js (via HTML)              | HTML interactif  |
| Java    | Plotly.js (via HTML)              | HTML interactif  |

---

## 🎨 Personnalisation

### Modifier la résolution

**Python:**

```python
x = np.linspace(0, 1, 200)  # Augmenter de 150 à 200
```

**C# / Java:**

```csharp
int resolution = 150;  // Augmenter pour plus de détails
```

### Changer le colormap

**Python:**

```python
surf = ax.plot_surface(X, Y, Z, cmap='rainbow')  # ou 'viridis', 'plasma'
```

**C# / Java (dans le code JavaScript):**

```javascript
colorscale: 'Rainbow',  // ou 'Viridis', 'Portland', etc.
```

---

## 📦 Fichiers Générés

| Fichier                                  | Langage | Type  | Description             |
| ---------------------------------------- | ------- | ----- | ----------------------- |
| `graphique_fonction_cout_3d.png`         | Python  | Image | Surface 3D statique     |
| `graphique_fonction_cout.png`            | Python  | Image | Contours 2D             |
| `graphique_fonction_cout_3d_csharp.html` | C#      | HTML  | Surface 3D interactive  |
| `graphique_fonction_cout_3d_java.html`   | Java    | HTML  | Surface 3D interactive  |
| `graphique_fonction_cout_2d_java.html`   | Java    | HTML  | Contours 2D interactifs |

---

## 🚀 Démarrage Rapide

### Tout générer d'un coup

**Python:**

```bash
python graphique_ml.py
```

**C#:**

```bash
dotnet run --project MachinLearning.csproj
# Puis ouvrir graphique_fonction_cout_3d_csharp.html dans le navigateur
```

**Java:**

```bash
javac GraphiqueMachineLearningJava.java && java GraphiqueMachineLearningJava
# Puis ouvrir graphique_fonction_cout_3d_java.html dans le navigateur
```

---

## 📖 Applications

Ces graphiques sont utiles pour :

- **Illustrer l'optimisation** en machine learning
- **Comprendre les minima locaux** vs minimum global
- **Visualiser l'impact de la normalisation** des features
- **Enseigner les algorithmes** de gradient descent
- **Déboguer les fonctions de coût** personnalisées

---

## 🔧 Dépannage

### Python - "Module not found"

```bash
pip install numpy matplotlib scikit-learn
```

### C# - Fichier HTML ne s'affiche pas

Vérifiez que votre navigateur autorise les scripts locaux, ou utilisez un serveur web local.

### Java - Erreur de compilation

Assurez-vous d'utiliser Java 8 ou supérieur.

---

## 📄 Licence

Code libre d'utilisation pour l'apprentissage et la recherche en machine learning.

---

**Auteur:** Projet MachineLearning  
**Date:** 2026
