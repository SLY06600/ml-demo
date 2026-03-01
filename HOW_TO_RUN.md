# Comment exécuter chaque langage

## C# (.NET 10.0)

### Via VS Code

1. Ouvre le fichier `src/CSharp/Programs/Program.cs`
2. Clique sur **"Run"** (en haut à droite)
   OU
3. Appuie sur **Ctrl+F5**

### Via Terminal

```bash
dotnet run --project MachineLearning.csproj
```

### Via Script

```bash
./run.ps1      # PowerShell
./run.bat      # Command Prompt
./run.sh       # Linux/Mac
```

---

## Java

### Via Terminal (Recommandé pour VS Code)

```bash
javac -d bin\classes src\Java\*.java
java -cp bin\classes MachineLearning
```

### Via Script

```bash
run_java.bat       # Command Prompt (Windows)
.\run_java.ps1     # PowerShell (Windows)
./run_java.sh      # Linux/Mac
```

### Via VS Code Java Extension

1. Ouvre le fichier `src/Java/MachineLearning.java`
2. Clique sur **"Run"** au-dessus de la classe
3. Si ça ne fonctionne pas, utilise plutôt le terminal (voir ci-dessus)

**Note:** VS Code utilise son propre compilateur interne. Si tu as des problèmes, utilise toujours le terminal.

---

## Python

### Via Terminal

```bash
# Assure-toi que l'environnement virtuel est activé
python src/Python/MachineLearning.py
```

### Via VS Code

1. Ouvre le fichier `src/Python/MachineLearning.py`
2. Clique sur **"Run"** (en haut à droite)
   OU
3. Appuie sur **F5**

---

## Tous les fichiers générés

Tous les fichiers générés (PNG, HTML, TXT) se trouvent dans :
📁 `outputs/`

- 11 fichiers PNG (graphiques)
- 6 fichiers HTML (dashboards interactifs)
- 1 fichier TXT (données de test)

---

## Troubleshooting Java

**Si tu vois `ClassNotFoundException: MachineLearning`:**

1. Utilise le terminal au lieu de l'interface VS Code de Java
2. Assure-toi que `bin/classes` a été créé
3. Exécute : `javac -d bin\classes src\Java\*.java`
4. Puis : `java -cp bin\classes MachineLearning`
